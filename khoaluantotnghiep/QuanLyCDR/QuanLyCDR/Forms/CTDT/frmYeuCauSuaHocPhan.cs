using System.Net.Http;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.CTDT
{
    /// <summary>
    /// Form BCN KHOA / ADMIN xem + duyệt / từ chối yêu cầu sửa học phần do TBM gửi.
    /// (TBM mở form này chỉ để THEO DÕI trạng thái yêu cầu của mình.)
    /// </summary>
    public partial class frmYeuCauSuaHocPhan : Form
    {
        private bool LaNguoiDuyet =>
            AppSession.VaiTro == "BCNKhoa" || AppSession.VaiTro == "Admin";

        public frmYeuCauSuaHocPhan()
        {
            InitializeComponent();

            // Nội dung phụ thuộc vai trò
            if (LaNguoiDuyet)
            {
                this.Text = "Yêu cầu thay đổi học phần — BCN Khoa duyệt";
                lblTitle.Text = "Danh sách yêu cầu thay đổi học phần (TBM gửi lên)";
            }
            else
            {
                this.Text = "Yêu cầu thay đổi học phần — theo dõi trạng thái";
                lblTitle.Text = "Các yêu cầu thay đổi học phần bạn đã gửi";
            }

            // TBM chỉ theo dõi: ẩn nút Duyệt / Từ chối
            btnDuyet.Visible = LaNguoiDuyet;
            btnTuChoi.Visible = LaNguoiDuyet;

            // Nạp các mục lọc trạng thái (KeyValuePair không lưu được trong Designer)
            cboTrangThai.Items.AddRange(new object[]
            {
                new KeyValuePair<string, string>("",         "-- Tất cả --"),
                new KeyValuePair<string, string>("ChoDuyet", "Chờ duyệt"),
                new KeyValuePair<string, string>("DaDuyet",  "Đã duyệt"),
                new KeyValuePair<string, string>("TuChoi",   "Từ chối")
            });
            cboTrangThai.DisplayMember = "Value";
            cboTrangThai.ValueMember = "Key";
            cboTrangThai.SelectedIndex = 1;                    // mặc định: chỉ xem Chờ duyệt
            cboTrangThai.SelectedIndexChanged += (s, e) => LoadData();   // gắn sau khi chọn mặc định để khỏi tải 2 lần

            LoadData();
        }

        private void btnDuyet_Click(object sender, EventArgs e) => XuLy(true);
        private void btnTuChoi_Click(object sender, EventArgs e) => XuLy(false);
        private void btnLamMoi_Click(object sender, EventArgs e) => LoadData();

        private void LoadData()
        {
            try
            {
                object trangThai = DBNull.Value;
                if (cboTrangThai.SelectedValue != null)
                {
                    string v = cboTrangThai.SelectedValue.ToString();
                    if (!string.IsNullOrWhiteSpace(v)) trangThai = v;   // "ChoDuyet" / null = tất cả
                }

                DataTable dt = ApiClient.LayBang("api/dexuat/danhsach" + ApiClient.Q(new { TrangThai = (object)(trangThai) }));

                dgvMain.DataSource = dt;

                // Ẩn cột ID
                if (dgvMain.Columns.Contains("DeXuatId")) dgvMain.Columns["DeXuatId"].Visible = false;
                if (dgvMain.Columns.Contains("HocPhanId")) dgvMain.Columns["HocPhanId"].Visible = false;

                // Format header
                if (dgvMain.Columns.Contains("MaHocPhan")) dgvMain.Columns["MaHocPhan"].HeaderText = "Mã học phần";
                if (dgvMain.Columns.Contains("TenMonHoc")) dgvMain.Columns["TenMonHoc"].HeaderText = "Học phần";
                if (dgvMain.Columns.Contains("LoaiDeXuat")) dgvMain.Columns["LoaiDeXuat"].HeaderText = "Loại yêu cầu";
                if (dgvMain.Columns.Contains("NoiDungDeXuat")) dgvMain.Columns["NoiDungDeXuat"].HeaderText = "Nội dung đề xuất";
                if (dgvMain.Columns.Contains("TenNguoiGui")) dgvMain.Columns["TenNguoiGui"].HeaderText = "Người gửi";
                if (dgvMain.Columns.Contains("NgayGui")) dgvMain.Columns["NgayGui"].HeaderText = "Ngày gửi";
                if (dgvMain.Columns.Contains("TrangThai")) dgvMain.Columns["TrangThai"].HeaderText = "Trạng thái";
                if (dgvMain.Columns.Contains("TenNguoiXuLy")) dgvMain.Columns["TenNguoiXuLy"].HeaderText = "Người xử lý";
                if (dgvMain.Columns.Contains("LyDoTuChoi")) dgvMain.Columns["LyDoTuChoi"].HeaderText = "Lý do từ chối";
                if (dgvMain.Columns.Contains("HanhDong")) dgvMain.Columns["HanhDong"].HeaderText = "Hành động";
                // Format ngày
                if (dgvMain.Columns.Contains("NgayGui"))
                    dgvMain.Columns["NgayGui"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                if (dgvMain.Columns.Contains("NgayXuLy"))
                    dgvMain.Columns["NgayXuLy"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            catch (Exception ex)
            {
                UIHelper.BaoLoi(ex);
            }
        }

        // Tô màu theo trạng thái cho dễ nhìn
        private void DgvMain_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || dgvMain.Columns[e.ColumnIndex].Name != "TrangThai" || e.Value == null) return;
            switch (e.Value.ToString())
            {
                case "ChoDuyet": e.CellStyle.BackColor = Color.LightYellow; break;
                case "DaDuyet": e.CellStyle.BackColor = Color.LightGreen; break;
                case "TuChoi": e.CellStyle.BackColor = Color.MistyRose; break;
            }
        }

        // DUYỆT / TỪ CHỐI  (gọi sp_BCN_XuLyDeXuatThayDoi đã có sẵn trong DB)
        private void XuLy(bool duyet)
        {
            if (!LaNguoiDuyet) return;

            if (dgvMain.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn yêu cầu cần xử lý.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = dgvMain.SelectedRows[0];
            if (r.Cells["TrangThai"].Value == null ||
                r.Cells["TrangThai"].Value.ToString() != "ChoDuyet")
            {
                MessageBox.Show("Yêu cầu này đã được xử lý trước đó.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int deXuatId = Convert.ToInt32(r.Cells["DeXuatId"].Value);
            string tenMon = r.Cells["TenMonHoc"].Value?.ToString() ?? "";

            string lyDo = null;
            if (!duyet)
            {
                lyDo = NhapLyDoTuChoi();
                if (string.IsNullOrWhiteSpace(lyDo)) return;
            }
            else
            {
                if (MessageBox.Show(
                        $"DUYỆT yêu cầu thay đổi môn:\n{tenMon}?\n\n(Sau khi duyệt, BCN thực hiện chỉnh sửa môn ở form Danh Sách Học Phần.)",
                        "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
            }

            try
            {
                ApiClient.GuiBang(HttpMethod.Post, "api/dexuat/xuly", new { DeXuatId = (object)(deXuatId), Duyet = (object)(duyet), LyDoTuChoi = (object)((object)lyDo ?? null) });

                LoadData();
                MessageBox.Show(duyet
                    ? "Đã DUYỆT — thay đổi áp dụng ngay, form bên TBM sẽ tự cập nhật khi mở lại."
                    : "Đã TỪ CHỐI yêu cầu (TBM nhận thông báo kèm lý do).",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi xử lý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private string NhapLyDoTuChoi()
        {
            using (var f = new Form
            {
                Text = "Lý do từ chối",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(460, 180)
            })
            {
                var lbl = new Label { Text = "Nhập lý do từ chối (bắt buộc):", Left = 12, Top = 12, Width = 430 };
                var tb = new TextBox { Left = 12, Top = 40, Width = 430, Height = 70, Multiline = true };
                var ok = new Button { Text = "Từ chối", Left = 268, Top = 118, Width = 90, DialogResult = DialogResult.OK };
                var cancel = new Button { Text = "Hủy", Left = 362, Top = 118, Width = 82, DialogResult = DialogResult.Cancel };
                f.Controls.AddRange(new Control[] { lbl, tb, ok, cancel });
                f.AcceptButton = ok;
                f.CancelButton = cancel;
                return f.ShowDialog() == DialogResult.OK ? tb.Text : null;
            }
        }
    }
}