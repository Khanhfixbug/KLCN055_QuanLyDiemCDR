using System.Net.Http;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.Diem
{
    public partial class frmNhapDiem : Form
    {
        public frmNhapDiem()
        {
            InitializeComponent();
            labelHP_Diem.Text = "Lớp học phần:";
            labelLop_Diem.Visible = false; cboLop_Diem.Visible = false;
            labelCLO_Diem.Visible = false; cboCLO_Diem.Visible = false;
            UIHelper.FillCombo(cboHocPhan_Diem, ApiClient.LayBang("api/nhapdiem/combo-lop"), "Ten", "LopHocPhanId");
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e) { LoadData(); }

        private void LoadData()
        {
            var lop = UIHelper.LayGiaTriCombo(cboHocPhan_Diem);
            if (lop == null) return;
            var dt = ApiClient.LayBang("api/nhapdiem/bangdiem" + ApiClient.Q(new { lhp = (object)(cboHocPhan_Diem.SelectedValue) }));
            dgvMain.DataSource = dt;
            foreach (DataGridViewColumn c in dgvMain.Columns) c.ReadOnly = c.Name != "DiemDat";
            dgvMain.Columns["SinhVienId"].Visible = false; dgvMain.Columns["TieuChiId"].Visible = false;
        }

        private void dgvMain_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvMain.Columns[e.ColumnIndex].Name != "DiemDat") return;
            var r = dgvMain.Rows[e.RowIndex];
            if (!decimal.TryParse(r.Cells["DiemDat"].Value?.ToString(), out decimal diem)) return;

            //Lấy ID lớp học phần đang chọn trên ComboBox
            var lopHocPhanId = UIHelper.LayGiaTriCombo(cboHocPhan_Diem);
            if (lopHocPhanId == null) return;

            try
            {
                ApiClient.GuiBang(HttpMethod.Post, "api/nhapdiem/luu", new { SinhVienId = (object)(Convert.ToInt32(r.Cells["SinhVienId"].Value)), LopHocPhanId = (object)(lopHocPhanId), TieuChiId = (object)(Convert.ToInt32(r.Cells["TieuChiId"].Value)), DiemDat = (object)(diem) });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không lưu được điểm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadData(); // Load lại để hoàn tác ô nhập sai
            }
        }

        private void btnLuuDiem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Điểm đã được lưu tự động từng ô qua sp_LuuDiemThanhPhan ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // File CSV định dạng: MaSV;TenTieuChi;Diem  (lưu từ Excel: Save As → CSV UTF-8)
        private void btnNhapExcel_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "CSV (*.csv)|*.csv" })
            {
                if (ofd.ShowDialog() != DialogResult.OK) return;
                int ok = 0, fail = 0;
                foreach (var line in File.ReadAllLines(ofd.FileName, System.Text.Encoding.UTF8))
                {
                    var p = line.Split(';', ',');
                    if (p.Length < 3) continue;
                    var rows = ((DataTable)dgvMain.DataSource).Select($"MaSV='{p[0].Trim()}' AND TenTieuChi=N'{p[1].Trim()}'");
                    if (rows.Length == 0 || !decimal.TryParse(p[2], out decimal diem)) { fail++; continue; }
                    try
                    {
                        ApiClient.GuiBang(HttpMethod.Post, "api/nhapdiem/luu", new { SinhVienId = (object)(Convert.ToInt32(rows[0]["SinhVienId"])), TieuChiId = (object)(Convert.ToInt32(rows[0]["TieuChiId"])), DiemDat = (object)(diem) });
                        ok++;
                    }
                    catch { fail++; }
                }
                LoadData();
                MessageBox.Show($"Đã nhập: {ok} ô | Lỗi/bỏ qua: {fail}", "Nhập Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}