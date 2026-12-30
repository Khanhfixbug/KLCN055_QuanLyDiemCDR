
using System;
using System.Net.Http;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;
namespace QuanLyCDR.Forms.CTDT
{
    public partial class frmKhoa : Form
    {
        public frmKhoa() { InitializeComponent(); LoadData(); }
        private void LoadData()
        {
            var dt = ApiClient.LayBang("api/khoa");
            dt.DefaultView.Sort = "MaKhoa";
            dgvMain.DataSource = dt; dgvMain.Columns["KhoaId"].Visible = false;
        }
        private void XoaTrang() { txtMaKhoa.Text = ""; txtTenKhoa.Text = ""; txtMoTa.Text = ""; }
        private void btnThem_Click(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKhoa.Text) || string.IsNullOrWhiteSpace(txtTenKhoa.Text)) { MessageBox.Show("Nhập đủ mã và tên khoa."); return; }
            try
            {
                ApiClient.Gui<object>(HttpMethod.Post, "api/khoa",
                new { maKhoa = txtMaKhoa.Text.Trim(), tenKhoa = txtTenKhoa.Text.Trim(), moTa = txtMoTa.Text.Trim() });
                LoadData(); XoaTrang();
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }
        private void btnSua_Click(object s, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return;
            ApiClient.Gui<object>(HttpMethod.Put, "api/khoa/" + Convert.ToInt32(dgvMain.SelectedRows[0].Cells["KhoaId"].Value),
                new { maKhoa = txtMaKhoa.Text.Trim(), tenKhoa = txtTenKhoa.Text.Trim(), moTa = txtMoTa.Text.Trim() });
            LoadData();
        }
        private void btnXoa_Click(object s, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Xóa khoa?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { ApiClient.Gui<object>(HttpMethod.Delete, "api/khoa/" + Convert.ToInt32(dgvMain.SelectedRows[0].Cells["KhoaId"].Value), null); LoadData(); XoaTrang(); }
            catch { MessageBox.Show("Khoa đang quản lý CTĐT/môn học nên không xóa được."); }
        }
        private void btnLamMoi_Click(object s, EventArgs e) { XoaTrang(); dgvMain.ClearSelection(); }
        private void dgvMain_SelectionChanged(object s, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return; var r = dgvMain.SelectedRows[0];
            txtMaKhoa.Text = r.Cells["MaKhoa"].Value.ToString(); txtTenKhoa.Text = r.Cells["TenKhoa"].Value.ToString(); txtMoTa.Text = r.Cells["MoTa"].Value?.ToString();
        }
    }
}