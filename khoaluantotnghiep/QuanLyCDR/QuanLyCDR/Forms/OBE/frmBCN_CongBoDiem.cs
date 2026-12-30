using System.Net.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;  
using System.Drawing;        
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCDR.Data;         
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.OBE
{
    public partial class frmBCN_CongBoDiem : Form
    {
        public frmBCN_CongBoDiem()
        {
            InitializeComponent();

            dgvLop.SelectionChanged += DgvLop_SelectionChanged;
            btnCongBo.Click += BtnCongBo_Click;
            btnLamMoi.Click += (s, e) => LoadDanhSachLop();

            dgvGPA.DataBindingComplete += (s, e) => ToMauDiemChu(dgvGPA, "DiemChu");
            dgvCLO.DataBindingComplete += (s, e) => ToMauKetLuan(dgvCLO, "KetLuan");
            dgvCDR.DataBindingComplete += (s, e) => ToMauKetLuan(dgvCDR, "KetQuaCDR");

            LoadDanhSachLop();
        }

        /* ========== LOAD DANH SÁCH LỚP CHỜ CÔNG BỐ ========== */
        private void LoadDanhSachLop()
        {
            try
            {
                var dt = ApiClient.LayBang("api/congbodiem/danhsach-cho-congbo");

                dgvLop.DataSource = dt;

                // Ẩn cột kỹ thuật
                foreach (string col in new[] { "LopHocPhanId", "TrangThaiDuyetDiem", "NgayTBMKy", "NgayCongBo", "NguoiTBMKy" })
                    if (dgvLop.Columns.Contains(col)) dgvLop.Columns[col].Visible = false;

                // Đổi tiêu đề cột
                if (dgvLop.Columns.Contains("MaLopHP")) dgvLop.Columns["MaLopHP"].HeaderText = "Mã lớp HP";
                if (dgvLop.Columns.Contains("TenMonHoc")) dgvLop.Columns["TenMonHoc"].HeaderText = "Môn học";
                if (dgvLop.Columns.Contains("MaHocPhan")) dgvLop.Columns["MaHocPhan"].HeaderText = "Mã HP";
                if (dgvLop.Columns.Contains("HocKy")) dgvLop.Columns["HocKy"].HeaderText = "HK";
                if (dgvLop.Columns.Contains("NamHoc")) dgvLop.Columns["NamHoc"].HeaderText = "Năm học";
                if (dgvLop.Columns.Contains("SiSoSV")) dgvLop.Columns["SiSoSV"].HeaderText = "Sĩ số";
                if (dgvLop.Columns.Contains("TrangThaiHienThi")) dgvLop.Columns["TrangThaiHienThi"].HeaderText = "Trạng thái";
            }
            catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show(ex.Message, "Lỗi tải danh sách lớp"); }
        }

        /* ========== CHỌN LỚP → LOAD 3 TAB CHI TIẾT ========== */
        private void DgvLop_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLop.CurrentRow == null) return;
            var row = dgvLop.CurrentRow;
            if (row.Cells["LopHocPhanId"].Value == null || row.Cells["LopHocPhanId"].Value == DBNull.Value) return;

            int lopId = Convert.ToInt32(row.Cells["LopHocPhanId"].Value);
            int buoc = row.Cells["TrangThaiDuyetDiem"].Value == DBNull.Value
                        ? 0 : Convert.ToInt32(row.Cells["TrangThaiDuyetDiem"].Value);

            // Header
            string tenMon = row.Cells["TenMonHoc"].Value?.ToString() ?? "";
            string maLop = row.Cells["MaLopHP"].Value?.ToString() ?? "";
            lblThongTinLop.Text = $"{tenMon} — Lớp {maLop}";

            // Nút Công bố: chỉ bật khi TBM đã duyệt (bước 3); bước 4 là đã công bố
            if (buoc == 3)
            {
                lblTrangThai.Text = "TBM đã ký — Đang chờ BCN công bố";
                lblTrangThai.ForeColor = Color.DarkOrange;
                btnCongBo.Enabled = true;
            }
            else if (buoc == 4)
            {
                string ngay = row.Cells["NgayCongBo"].Value == DBNull.Value
                              ? "" : Convert.ToDateTime(row.Cells["NgayCongBo"].Value).ToString("dd/MM/yyyy");
                lblTrangThai.Text = $"Đã công bố ngày {ngay} — SV đã xem được";
                lblTrangThai.ForeColor = Color.SeaGreen;
                btnCongBo.Enabled = false;
            }
            else
            {
                lblTrangThai.Text = "";
                btnCongBo.Enabled = false;
            }

            LoadChiTietLop(lopId);
        }

        private void LoadChiTietLop(int lopId)
        {
            try
            {
                // SP trả về 4 result set: [0] thong tin, [1] GPA, [2] CLO, [3] CDR
                {
                    var ds = ApiClient.GuiDataSet(HttpMethod.Get, "api/congbodiem/chitiet" + ApiClient.Q(new { lopHocPhanId = lopId }), null);

                    dgvGPA.DataSource = ds.Tables.Count > 1 ? ds.Tables[1] : new DataTable();
                    dgvCLO.DataSource = ds.Tables.Count > 2 ? ds.Tables[2] : new DataTable();
                    dgvCDR.DataSource = ds.Tables.Count > 3 ? ds.Tables[3] : new DataTable();

                    FormatGridGPA();
                    FormatGridCLO();
                    FormatGridCDR();
                }
            }
            catch (ApiException ex) { MessageBox.Show(ex.Message, "Lỗi tải chi tiết lớp"); }
        }

        /* ========== FORMAT GRID ========== */
        private void FormatGridGPA()
        {
            if (dgvGPA.Columns.Contains("SinhVienId")) dgvGPA.Columns["SinhVienId"].Visible = false;
            if (dgvGPA.Columns.Contains("MaSV")) dgvGPA.Columns["MaSV"].HeaderText = "Mã SV";
            if (dgvGPA.Columns.Contains("HoTenSV")) dgvGPA.Columns["HoTenSV"].HeaderText = "Họ tên";
            if (dgvGPA.Columns.Contains("Lop")) dgvGPA.Columns["Lop"].HeaderText = "Lớp";
            if (dgvGPA.Columns.Contains("DiemQuaTrinh")) dgvGPA.Columns["DiemQuaTrinh"].HeaderText = "Quá trình";
            if (dgvGPA.Columns.Contains("DiemCuoiKy")) dgvGPA.Columns["DiemCuoiKy"].HeaderText = "Cuối kỳ";
            if (dgvGPA.Columns.Contains("DiemTongKet")) dgvGPA.Columns["DiemTongKet"].HeaderText = "Tổng kết (10)";
            if (dgvGPA.Columns.Contains("DiemChu")) dgvGPA.Columns["DiemChu"].HeaderText = "Điểm chữ";
            if (dgvGPA.Columns.Contains("KetQuaMon")) dgvGPA.Columns["KetQuaMon"].HeaderText = "Kết quả";
        }

        private void FormatGridCLO()
        {
            if (dgvCLO.Columns.Contains("CLOId")) dgvCLO.Columns["CLOId"].Visible = false;
            if (dgvCLO.Columns.Contains("MaCLO")) dgvCLO.Columns["MaCLO"].HeaderText = "Mã CLO";
            if (dgvCLO.Columns.Contains("MoTa")) dgvCLO.Columns["MoTa"].HeaderText = "Mô tả";
            if (dgvCLO.Columns.Contains("NguongDatPhanTram")) dgvCLO.Columns["NguongDatPhanTram"].HeaderText = "Ngưỡng (%)";
            if (dgvCLO.Columns.Contains("TongSV")) dgvCLO.Columns["TongSV"].HeaderText = "Tổng SV";
            if (dgvCLO.Columns.Contains("SoSVDat")) dgvCLO.Columns["SoSVDat"].HeaderText = "SV đạt";
            if (dgvCLO.Columns.Contains("TyLeDat")) dgvCLO.Columns["TyLeDat"].HeaderText = "Tỉ lệ (%)";
            if (dgvCLO.Columns.Contains("KetLuan")) dgvCLO.Columns["KetLuan"].HeaderText = "Kết luận";
        }

        private void FormatGridCDR()
        {
            if (dgvCDR.Columns.Contains("SinhVienId")) dgvCDR.Columns["SinhVienId"].Visible = false;
            if (dgvCDR.Columns.Contains("MaSV")) dgvCDR.Columns["MaSV"].HeaderText = "Mã SV";
            if (dgvCDR.Columns.Contains("HoTenSV")) dgvCDR.Columns["HoTenSV"].HeaderText = "Họ tên";
            if (dgvCDR.Columns.Contains("DiemTongKet")) dgvCDR.Columns["DiemTongKet"].HeaderText = "Điểm tổng kết";
            if (dgvCDR.Columns.Contains("KetQuaCDR")) dgvCDR.Columns["KetQuaCDR"].HeaderText = "Chuẩn đầu ra";
        }

        private void ToMauDiemChu(DataGridView dgv, string colName)
        {
            if (!dgv.Columns.Contains(colName)) return;
            foreach (DataGridViewRow r in dgv.Rows)
            {
                string v = r.Cells[colName].Value?.ToString() ?? "";
                switch (v)
                {
                    case "A": r.Cells[colName].Style.BackColor = Color.LightGreen; break;
                    case "B": r.Cells[colName].Style.BackColor = Color.LightGreen; break;
                    case "C": r.Cells[colName].Style.BackColor = Color.LightYellow; break;
                    case "D": r.Cells[colName].Style.BackColor = Color.LightYellow; break;
                    case "F": r.DefaultCellStyle.BackColor = Color.MistyRose; break;
                }
            }
        }

        private void ToMauKetLuan(DataGridView dgv, string colName)
        {
            if (!dgv.Columns.Contains(colName)) return;
            foreach (DataGridViewRow r in dgv.Rows)
            {
                string v = r.Cells[colName].Value?.ToString() ?? "";
                // Xét "KHÔNG ĐẠT" trước vì chuỗi này cũng chứa "ĐẠT"
                if (v.Contains("KHÔNG") || v.Contains("Rớt"))
                {
                    r.Cells[colName].Style.ForeColor = Color.Crimson;
                    r.DefaultCellStyle.BackColor = Color.MistyRose;
                }
                else if (v.Contains("ĐẠT") || v.Contains("Đậu"))
                    r.Cells[colName].Style.ForeColor = Color.SeaGreen;
                else if (v == "Chưa đánh giá" || v == "Chưa có điểm")
                    r.Cells[colName].Style.ForeColor = Color.Gray;
            }
        }

        /* ========== NÚT CÔNG BỐ ĐIỂM ========== */
        private void BtnCongBo_Click(object sender, EventArgs e)
        {
            if (dgvLop.CurrentRow == null) return;
            int lopId = Convert.ToInt32(dgvLop.CurrentRow.Cells["LopHocPhanId"].Value);
            string tenMon = dgvLop.CurrentRow.Cells["TenMonHoc"].Value?.ToString() ?? "";
            string maLop = dgvLop.CurrentRow.Cells["MaLopHP"].Value?.ToString() ?? "";

            var hoi = MessageBox.Show(
                $"Xác nhận CÔNG BỐ điểm lớp:\n\n" +
                $"Môn: {tenMon}\n" +
                $"Lớp: {maLop}\n\n" +
                $"Sau khi công bố, sinh viên sẽ xem được điểm GPA, CLO và kết quả CDR.\n" +
                $"Hành động này sẽ ghi vào lịch sử kiểm toán.",
                "Xác nhận công bố điểm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi != DialogResult.Yes) return;

            try
            {
                ApiClient.GuiBang(HttpMethod.Post, "api/congbodiem/congbo", new { LopHocPhanId = (object)(lopId) });

                MessageBox.Show("Đã công bố điểm thành công!\nSinh viên và GV giảng dạy đã nhận được thông báo.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSachLop();

                // Giữ lại chọn lớp cũ nếu còn trong danh sách
                foreach (DataGridViewRow r in dgvLop.Rows)
                    if (r.Cells["LopHocPhanId"].Value != null && Convert.ToInt32(r.Cells["LopHocPhanId"].Value) == lopId)
                    {
                        dgvLop.ClearSelection();
                        r.Selected = true;
                        dgvLop.CurrentCell = r.Cells[0];
                        break;
                    }
            }
            catch (ApiException ex) when (ex.Ma != 0)
            {
                MessageBox.Show("" + ex.Message, "Lỗi công bố điểm",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
