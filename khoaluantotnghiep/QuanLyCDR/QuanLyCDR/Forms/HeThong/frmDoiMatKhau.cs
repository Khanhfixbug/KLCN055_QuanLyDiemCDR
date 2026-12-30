using System;
using System.Drawing;
using System.Net.Http;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.HeThong
{
    /// <summary>Đổi mật khẩu của người đang đăng nhập (giống trang Account/ThongTin trên web), gọi api/auth/doimatkhau.
    /// batBuoc = true: mở ngay sau đăng nhập khi tài khoản bị bắt đổi mật khẩu; đóng mà chưa đổi thì DialogResult = Cancel.</summary>
    public class frmDoiMatKhau : Form
    {
        private readonly TextBox txtCu = new TextBox { UseSystemPasswordChar = true, Width = 260 };
        private readonly TextBox txtMoi = new TextBox { UseSystemPasswordChar = true, Width = 260 };
        private readonly TextBox txtXacNhan = new TextBox { UseSystemPasswordChar = true, Width = 260 };

        public frmDoiMatKhau(bool batBuoc = false)
        {
            Text = "Đổi mật khẩu";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(16);
            Font = new Font("Segoe UI", 10F);

            var bang = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Dock = DockStyle.Fill };
            if (batBuoc)
            {
                var lbl = new Label { Text = "Bạn cần đổi mật khẩu trước khi sử dụng hệ thống.", AutoSize = true, ForeColor = Color.DarkOrange, Margin = new Padding(0, 0, 0, 10) };
                bang.Controls.Add(lbl, 0, 0); bang.SetColumnSpan(lbl, 2);
            }
            Them(bang, "Mật khẩu hiện tại", txtCu);
            Them(bang, "Mật khẩu mới (ít nhất 6 ký tự)", txtMoi);
            Them(bang, "Nhập lại mật khẩu mới", txtXacNhan);

            var btnLuu = new Button { Text = "Đổi mật khẩu", AutoSize = true };
            var btnHuy = new Button { Text = batBuoc ? "Thoát" : "Đóng", AutoSize = true, DialogResult = DialogResult.Cancel };
            var nut = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(0, 10, 0, 0) };
            nut.Controls.Add(btnHuy); nut.Controls.Add(btnLuu);
            bang.Controls.Add(nut); bang.SetColumnSpan(nut, 2);
            Controls.Add(bang);
            AcceptButton = btnLuu; CancelButton = btnHuy;
            btnLuu.Click += (s, e) => Luu();
        }

        private static void Them(TableLayoutPanel bang, string nhan, TextBox o)
        {
            bang.Controls.Add(new Label { Text = nhan, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 10, 6) });
            bang.Controls.Add(o);
        }

        private void Luu()
        {
            if (txtMoi.Text != txtXacNhan.Text) { MessageBox.Show("Mật khẩu nhập lại không khớp.", "Thông báo"); txtXacNhan.Focus(); return; }
            try
            {
                ApiClient.Gui<object>(HttpMethod.Post, "api/auth/doimatkhau", new { MatKhauHienTai = txtCu.Text, MatKhauMoi = txtMoi.Text });
                MessageBox.Show("Đổi mật khẩu thành công.", "Thông báo");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }
    }
}
