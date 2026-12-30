using System.Net.Http;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;
namespace QuanLyCDR.Forms.GiangVien
{
    public partial class frmTraCuuBoMon : Form
    {
        public frmTraCuuBoMon()
        {
            InitializeComponent();
            var dtKhoa = ApiClient.LayBang("api/tracuu/combo-khoa");
            dtKhoa.Rows.Add(0, "-- Tất cả --"); // Thêm dòng tất cả
            UIHelper.FillCombo(cboKhoa, dtKhoa, "TenKhoa", "KhoaId");
            cboKhoa.SelectedValue = 0;
        }
        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e) { LoadData(); }
        private void LoadData()
        {
            var k = UIHelper.LayGiaTriCombo(cboKhoa);
            dgvMain.DataSource = ApiClient.LayBang("api/tracuu/hocphan-theokhoa" + ApiClient.Q(new { k = (object)(k ?? 0) }));
        }
    }
}