using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCDR.Data;

namespace QuanLyCDR.Helpers
{
    public static class KhoaSelector
    {
        public static void ChonKhoa()
        {
            using (var f = new Form
            {
                Text = "Chọn khoa quản lý",
                Size = new Size(430, 180),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(245, 247, 250)
            })
            {
                var lbl = new Label
                {
                    Text = "Bạn sẽ quản lý / nhập CTĐT cho khoa:",
                    AutoSize = true,
                    Location = new Point(20, 15),
                    Font = new Font("Segoe UI", 10F)
                };

                var cbo = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Location = new Point(20, 45),
                    Size = new Size(370, 24),
                    Font = new Font("Segoe UI", 10F)
                };

                var btn = new Button
                {
                    Text = "Vào hệ thống",
                    DialogResult = DialogResult.OK,
                    Location = new Point(20, 85),
                    Size = new Size(370, 40),
                    BackColor = Color.FromArgb(0, 150, 214),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                };

                // Load danh sách khoa
                try
                {
                    var dt = ApiClient.LayBang("api/khoa");
                    cbo.DataSource = dt;
                    cbo.DisplayMember = "TenKhoa";
                    cbo.ValueMember = "KhoaId";

                    // Pre-select: khoa mặc định của tài khoản
                    if (AppSession.KhoaId.HasValue)
                    {
                        cbo.SelectedValue = AppSession.KhoaId.Value;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không tải được danh sách khoa:\n" + ex.Message, "Lỗi");
                }

                f.Controls.AddRange(new Control[] { lbl, cbo, btn });
                f.AcceptButton = btn;

                if (f.ShowDialog() == DialogResult.OK && cbo.SelectedValue != null)
                {
                    AppSession.KhoaId = Convert.ToInt32(cbo.SelectedValue);
                }
            }
        }
    }
}