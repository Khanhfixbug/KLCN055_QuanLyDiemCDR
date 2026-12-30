using System.Net.Http;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCDR.Data;

namespace QuanLyCDR.Forms.CTDT
{
    // BẮT BUỘC phải có chữ 'partial'
    public partial class frmXemChiTietHocPhan : Form
    {
        // Constructor chỉ nhận 1 tham số
        public frmXemChiTietHocPhan(int hocPhanId)
        {
            InitializeComponent(); // Gọi hàm của Designer

            this.Text = "Xem cấu trúc học phần [CHỈ XEM]";
            this.Size = new Size(1000, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 245);

            // Tự động tạo control
            var lblHP = new Label { Dock = DockStyle.Top, Height = 46, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.DarkBlue, Padding = new Padding(10, 8, 0, 0) };
            var lblTT = new Label { Dock = DockStyle.Top, Height = 24, ForeColor = Color.DarkRed, Padding = new Padding(10, 2, 0, 0) };
            var dgvTC = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            var dgvBai = new DataGridView { Dock = DockStyle.Top, Height = 150, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            var dgvNhom = new DataGridView { Dock = DockStyle.Top, Height = 110, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

            this.Controls.Add(dgvTC); this.Controls.Add(dgvBai); this.Controls.Add(dgvNhom);
            this.Controls.Add(lblTT); this.Controls.Add(lblHP);

            LoadAll(hocPhanId, lblHP, lblTT, dgvNhom, dgvBai, dgvTC);
        }

        private void LoadAll(int hpId, Label lblHP, Label lblTT, DataGridView dgvNhom, DataGridView dgvBai, DataGridView dgvTC)
        {
            try
            {
                var info = ApiClient.LayBang("api/hocphan/chitiet-thongtin" + ApiClient.Q(new { hp = (object)(hpId) }));

                if (info.Rows.Count > 0)
                {
                    var r = info.Rows[0];
                    lblHP.Text = $"{r["MaHocPhan"]} — {r["TenMonHoc"]}";
                    lblTT.Text = $"Tổng TC: {r["SoTinChi"]} (LT: {r["LT"]} / TH: {r["TH"]})   |   CNHP: {r["TenCNHP"]}   |   Chế độ: CHỈ XEM";
                }

                dgvNhom.DataSource = ApiClient.LayBang("api/hocphan/chitiet-nhom" + ApiClient.Q(new { hp = (object)(hpId) }));

                dgvBai.DataSource = ApiClient.LayBang("api/hocphan/chitiet-bai" + ApiClient.Q(new { hp = (object)(hpId) }));

                dgvTC.DataSource = ApiClient.LayBang("api/hocphan/chitiet-tieuchi" + ApiClient.Q(new { hp = (object)(hpId) }));
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu:\n" + ex.Message); }
        }
    }
}