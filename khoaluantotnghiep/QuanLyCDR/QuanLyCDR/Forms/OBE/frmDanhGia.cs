using System.Net.Http;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.OBE
{
    public partial class frmDanhGia : Form
    {
        public frmDanhGia()
        {
            InitializeComponent();
            labelHP_DG.Text = "Lớp học phần:";
            labelCLO_DG.Text = "Loại bài KT:";
            labelHinhThucDG.Text = "Tên bài kiểm tra:";
            // Nạp loại bài kiểm tra cố định
            cboCLO_DG.Items.AddRange(new object[] { "ChuyenCan", "Nhom", "CaNhan", "BaiTap", "CuoiKy" });
            cboCLO_DG.SelectedIndex = 0;
            LoadLopCombo(); LoadData();
        }

        private void LoadLopCombo()
        {
            UIHelper.FillCombo(cboHocPhan_DG, ApiClient.LayBang("api/danhgia/combo-lop"), "Ten", "LopHocPhanId");
        }

        private void LoadData()
        {
            var lop = UIHelper.LayGiaTriCombo(cboHocPhan_DG);
            if (lop == null) return;
            var dt = ApiClient.LayBang("api/danhgia/bai-cualop" + ApiClient.Q(new { lhp = (object)(lop) }));
            dgvMain.DataSource = dt;
            dgvMain.Columns["BaiKiemTraId"].Visible = false;
        }

        private void cboHocPhan_DG_SelectedIndexChanged(object sender, EventArgs e) { LoadData(); }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboHocPhan_DG.SelectedValue == null || string.IsNullOrWhiteSpace(txtHinhThucDG.Text)) { MessageBox.Show("Nhập tên bài kiểm tra.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            decimal tyLe = decimal.TryParse(txtTyLe.Text, out decimal t) ? t : 0;
            try
            {
                // Kiểm tra tổng tỷ lệ không vượt 100%
                object tong = ApiClient.LayGiaTri(HttpMethod.Get, "api/danhgia/tong-tyle", new { lhp = (object)(cboHocPhan_DG.SelectedValue) });
                if (Convert.ToDecimal(tong) + tyLe > 100) { MessageBox.Show("Tổng tỷ lệ vượt 100%!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                ApiClient.GuiVoid(HttpMethod.Post, "api/danhgia/them", new { lhp = (object)(cboHocPhan_DG.SelectedValue), ten = (object)(txtHinhThucDG.Text.Trim()), loai = (object)(cboCLO_DG.SelectedItem.ToString()), tile = (object)(tyLe) });
                LoadData();
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return;
            try
            {
                ApiClient.GuiVoid(HttpMethod.Put, "api/danhgia/sua", new { ten = (object)(txtHinhThucDG.Text.Trim()), loai = (object)(cboCLO_DG.SelectedItem.ToString()), tile = (object)(decimal.TryParse(txtTyLe.Text, out decimal t) ? t : 0), id = (object)(Convert.ToInt32(dgvMain.SelectedRows[0].Cells["BaiKiemTraId"].Value)) });
                LoadData();
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Xóa bài kiểm tra (kèm tiêu chí)?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                ApiClient.GuiVoid(HttpMethod.Delete, "api/danhgia/xoa", new { id = (object)(Convert.ToInt32(dgvMain.SelectedRows[0].Cells["BaiKiemTraId"].Value)) });
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Không thể xóa: bài KT đã có điểm.\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) { txtHinhThucDG.Text = ""; txtTyLe.Text = ""; dgvMain.ClearSelection(); }

        private void dgvMain_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return;
            var r = dgvMain.SelectedRows[0];
            txtHinhThucDG.Text = r.Cells["TenBaiKiemTra"].Value.ToString();
            txtTyLe.Text = r.Cells["TiLePhanTram"].Value.ToString();
            cboCLO_DG.SelectedItem = r.Cells["LoaiBaiKiemTra"].Value.ToString();
        }
    }
}