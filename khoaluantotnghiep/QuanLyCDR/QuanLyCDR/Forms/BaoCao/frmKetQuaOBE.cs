using System.Net.Http;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.BaoCao
{
    public partial class frmKetQuaOBE : Form
    {
        public frmKetQuaOBE()
        {
            InitializeComponent();
            LoadLopCombo();
        }

        private void LoadLopCombo()
        {
            UIHelper.FillCombo(cboLop, ApiClient.LayBang("api/baocao/combo-lop"),
                "Ten", "LopHocPhanId");
        }

        private void cboLop_SelectedIndexChanged(object sender, EventArgs e) { TaiLaiHaiLuoi(); }
        private void btnTaiLai_Click(object sender, EventArgs e) { TaiLaiHaiLuoi(); }

        private void TaiLaiHaiLuoi()
        {
            var lop = UIHelper.LayGiaTriCombo(cboLop);
            if (lop == null) { dgvChiTiet.DataSource = null; dgvThongKe.DataSource = null; return; }
            LoadChiTiet(lop);
            LoadThongKe(lop);
        }

        // ===== Chi tiết từng SV theo từng CLO + GPA + kết quả CDR =====
        private void LoadChiTiet(object lop)
        {
            try
            {
                dgvChiTiet.DataSource = ApiClient.LayBang("api/baocao/ketqua-lop" + ApiClient.Q(new { lop = (object)(lop) }));
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải chi tiết:\n" + ex.Message); }
        }

        // ===== Thống kê đạt chuẩn theo CLO (view Mẫu 5B) =====
        private void LoadThongKe(object lop)
        {
            try
            {
                dgvThongKe.DataSource = ApiClient.LayBang("api/baocao/thongke-clo" + ApiClient.Q(new { lop = (object)(lop) }));
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải thống kê:\n" + ex.Message); }
        }
    }
}