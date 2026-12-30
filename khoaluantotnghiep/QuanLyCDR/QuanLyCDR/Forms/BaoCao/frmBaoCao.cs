using System.Net.Http;
using System;
using System.Data;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.BaoCao
{
    public partial class frmBaoCao : Form
    {
        public frmBaoCao()
        {
            InitializeComponent();
            cboMauBC.Items.AddRange(new object[] {
                "1. Kết quả CLO theo lớp học phần",
                "2. Kết quả đạt CDR theo lớp học phần",
                "3. Ma trận CTĐT – PLO (toàn chương trình)" });
            cboMauBC.SelectedIndex = 0;
        }

        private DataTable dtHienTai = new DataTable();

        private void cboMauBC_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cboMauBC.SelectedIndex)
            {
                case 0:
                    dtHienTai = ApiClient.LayBang("api/baocao/diem-clo");
                    break;
                case 1:
                    dtHienTai = ApiClient.LayBang("api/baocao/gpa-cdr");
                    break;
                default:
                    dtHienTai = ApiClient.LayBang("api/baocao/matran-ctdt");
                    break;
            }
            dgvMain.DataSource = dtHienTai;
        }

        private void btnXuatBaoCao_Click(object sender, EventArgs e)
        {
            if (dtHienTai.Rows.Count == 0) { MessageBox.Show("Chưa có dữ liệu báo cáo.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ExcelHelper.XuatExcel(dtHienTai, cboMauBC.SelectedItem.ToString());
        }
    }
}