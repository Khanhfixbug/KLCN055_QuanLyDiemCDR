using System.Net.Http;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.OBE
{
    public partial class frmCLO_PLO : Form
    {
        public frmCLO_PLO()
        {
            InitializeComponent();
            if (!(AppSession.LaAdmin || AppSession.LaBCNKhoa))
            { gbxEditor.Enabled = false; Text += " (chỉ xem: thêm, sửa, xóa do Admin / BCN Khoa thực hiện)"; }
            LoadCLOCombo(); LoadData();
        }

        private void LoadCLOCombo()
        {
            UIHelper.FillCombo(cboCLO, ApiClient.LayBang("api/clo-plo/combo-clo"),
                "Ten", "CLOId");
        }

        private void cboCLO_SelectedIndexChanged(object sender, EventArgs e)
        {
            var clo = UIHelper.LayGiaTriCombo(cboCLO);
            if (clo == null) return;
            UIHelper.FillCombo(cboPLO, ApiClient.LayBang("api/clo-plo/plo-cuaclo" + ApiClient.Q(new { c = (object)(clo) })), "MaPLO", "PLOId");
        }

        private void LoadData()
        {
            try
            {
                dgvMain.DataSource = ApiClient.LayBang("api/clo-plo/danhsach");
                dgvMain.Columns["CLOId"].Visible = false;
                dgvMain.Columns["PLOId"].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải ma trận CLO–PLO:\n" + ex.Message); }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var clo = UIHelper.LayGiaTriCombo(cboCLO);
            var plo = UIHelper.LayGiaTriCombo(cboPLO);
            if (clo == null || plo == null) { MessageBox.Show("Chọn đủ CLO và PLO."); return; }
            try
            {
                ApiClient.GuiVoid(HttpMethod.Post, "api/clo-plo/them", new { c = (object)(clo), p = (object)(plo) });
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi thêm liên kết:\n" + ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Xóa liên kết CLO–PLO đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            ApiClient.GuiVoid(HttpMethod.Delete, "api/clo-plo/xoa", new { c = (object)(Convert.ToInt32(dgvMain.SelectedRows[0].Cells["CLOId"].Value)), p = (object)(Convert.ToInt32(dgvMain.SelectedRows[0].Cells["PLOId"].Value)) });
            LoadData();
        }

        private void btnLamMoi_Click(object sender, EventArgs e) { dgvMain.ClearSelection(); }
    }
}