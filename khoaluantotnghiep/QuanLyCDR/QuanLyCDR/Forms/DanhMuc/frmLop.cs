using System;
using System.Net.Http;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.CTDT
{
    public partial class frmLop : Form
    {
        public frmLop()
        {
            InitializeComponent();
            // Điều chỉnh nhãn cho khớp DB
            labelTenLop.Text = "Phòng:";
            labelCTDT_Lop.Text = "Học phần:";
            labelNienKhoa.Text = "Năm học:";
            LoadHPCombo(); LoadData();
        }

        private void LoadData()
        {
            var dt = ApiClient.LayBang("api/lophocphan");
            dgvMain.DataSource = dt;
            dgvMain.Columns["LopHocPhanId"].Visible = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text)) { MessageBox.Show("Nhập Mã lớp học phần.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                ApiClient.Gui<object>(HttpMethod.Post, "api/lophocphan",
                    new { hocPhanId = Convert.ToInt32(cboCTDT_Lop.SelectedValue), maLopHP = txtMaLop.Text.Trim(), phong = txtTenLop.Text.Trim() });
                LoadData();
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private void LoadHPCombo()
        {
            UIHelper.FillCombo(cboCTDT_Lop, ApiClient.LayBang("api/lophocphan/hocphan-combo"), "TenHP", "HocPhanId");
        }

        private void XoaTrang() { txtMaLop.Text = ""; txtTenLop.Text = ""; txtNienKhoa.Text = ""; }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return;
            try
            {
                ApiClient.Gui<object>(HttpMethod.Put, "api/lophocphan/" + Convert.ToInt32(dgvMain.SelectedRows[0].Cells["LopHocPhanId"].Value),
                    new { hocPhanId = Convert.ToInt32(cboCTDT_Lop.SelectedValue), maLopHP = txtMaLop.Text.Trim(), phong = txtTenLop.Text.Trim() });
                LoadData();
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Xóa lớp học phần đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                ApiClient.Gui<object>(HttpMethod.Delete, "api/lophocphan/" + Convert.ToInt32(dgvMain.SelectedRows[0].Cells["LopHocPhanId"].Value), null);
                LoadData(); XoaTrang();
            }
            catch (Exception ex) { MessageBox.Show("Không thể xóa: lớp đang có phân công/sinh viên đăng ký.\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) { XoaTrang(); dgvMain.ClearSelection(); }

        private void dgvMain_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return;
            var r = dgvMain.SelectedRows[0];
            txtMaLop.Text = r.Cells["MaLopHP"].Value.ToString();
            txtTenLop.Text = r.Cells["Phong"].Value.ToString();
            txtNienKhoa.Text = r.Cells["NamHoc"].Value.ToString();
        }
    }
}