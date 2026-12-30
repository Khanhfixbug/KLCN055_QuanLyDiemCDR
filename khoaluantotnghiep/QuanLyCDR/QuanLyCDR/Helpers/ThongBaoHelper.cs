using System.Data;
using System.Net.Http;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCDR.Data;

namespace QuanLyCDR.Helpers
{
    public static class ThongBaoHelper
    {
        // Gọi lúc form CNHP/TBM mở lên (OnActivated) hoặc khi bấm nút
        public static void HienThongBaoMoi(IWin32Window owner)
        {
            var dt = ApiClient.LayBang("api/thongbao?chiChuaDoc=true");
            if (dt == null || dt.Rows.Count == 0) return;

            using (var f = new Form
            {
                Text = "Thông báo mới (" + dt.Rows.Count + ")",
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(640, 330),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false
            })
            {
                var grid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    DataSource = dt
                };
                foreach (var an in new[] { "ThongBaoId", "DaDoc", "DeCuongId", "LopHocPhanId" })
                    if (grid.Columns.Contains(an)) grid.Columns[an].Visible = false;
                grid.Columns["LoaiThongBao"].HeaderText = "Loại";
                grid.Columns["NoiDung"].HeaderText = "Nội dung";
                grid.Columns["NgayGui"].HeaderText = "Ngày gửi";

                var btn = new Button { Text = "Đánh dấu đã đọc hết", Dock = DockStyle.Bottom, Height = 38 };
                btn.Click += (s, e) =>
                {
                    foreach (DataRow r in dt.Rows)
                        ApiClient.Gui<object>(HttpMethod.Post, "api/thongbao/" + r["ThongBaoId"] + "/dadoc", null);
                    f.DialogResult = DialogResult.OK;
                };
                f.Controls.Add(grid); f.Controls.Add(btn);
                f.ShowDialog(owner);
            }
        }
    }
}