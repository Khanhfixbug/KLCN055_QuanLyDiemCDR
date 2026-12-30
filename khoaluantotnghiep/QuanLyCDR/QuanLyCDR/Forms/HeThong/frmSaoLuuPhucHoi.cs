using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.HeThong
{
    /// <summary>Sao lưu & phục hồi CSDL (chỉ Admin). Giao diện dựng bằng code, không có file Designer.</summary>
    public class frmSaoLuuPhucHoi : Form
    {
        private readonly ListView lv = new ListView();
        private readonly Button btnSaoLuu = new Button();
        private readonly Button btnKhoiPhuc = new Button();
        private readonly Button btnLamMoi = new Button();
        private readonly TextBox txtXacNhan = new TextBox();
        private readonly Label lblTrangThai = new Label();

        public frmSaoLuuPhucHoi()
        {
            Text = "Sao lưu & phục hồi cơ sở dữ liệu";
            Size = new Size(900, 520);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5f);

            var lblTieuDe = new Label
            {
                Text = "CSDL: " + SaoLuuHelper.TenCSDL + "  (file .bak nằm trên máy chủ SQL Server)",
                Dock = DockStyle.Top, Height = 34, Padding = new Padding(10, 8, 0, 0),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };

            var pnlNut = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(8, 6, 0, 0) };
            btnSaoLuu.Text = "Sao lưu ngay"; btnSaoLuu.Width = 130; btnSaoLuu.Height = 32;
            btnLamMoi.Text = "Làm mới"; btnLamMoi.Width = 90; btnLamMoi.Height = 32;
            btnSaoLuu.Click += async (s, e) => await ChayAsync("Đang sao lưu...", () =>
            {
                string file = SaoLuuHelper.SaoLuu();
                return "Đã sao lưu: " + file;
            });
            btnLamMoi.Click += (s, e) => NapDanhSach();
            pnlNut.Controls.AddRange(new Control[] { btnSaoLuu, btnLamMoi });

            lv.Dock = DockStyle.Fill; lv.View = View.Details; lv.FullRowSelect = true; lv.MultiSelect = false;
            lv.GridLines = true;
            lv.Columns.Add("Thời điểm", 160);
            lv.Columns.Add("File", 560);
            lv.Columns.Add("MB", 90, HorizontalAlignment.Right);
            lv.Columns.Add("Cấu trúc", 90);

            var pnlDuoi = new Panel { Dock = DockStyle.Bottom, Height = 92 };
            var lblXacNhan = new Label
            {
                Text = "Khôi phục GHI ĐÈ toàn bộ dữ liệu hiện tại (tự sao lưu bản an toàn trước). Gõ tên CSDL để xác nhận:",
                AutoSize = true, Left = 10, Top = 10, ForeColor = Color.Firebrick
            };
            txtXacNhan.Left = 10; txtXacNhan.Top = 38; txtXacNhan.Width = 260;
            btnKhoiPhuc.Text = "Khôi phục bản đã chọn"; btnKhoiPhuc.Left = 280; btnKhoiPhuc.Top = 35;
            btnKhoiPhuc.Width = 190; btnKhoiPhuc.Height = 30; btnKhoiPhuc.ForeColor = Color.White; btnKhoiPhuc.BackColor = Color.Firebrick;
            btnKhoiPhuc.FlatStyle = FlatStyle.Flat;
            btnKhoiPhuc.Click += (s, e) =>
            {
                if (lv.SelectedItems.Count == 0) { MessageBox.Show("Chọn một bản sao lưu trong danh sách.", "Thông báo"); return; }
                KhoiPhucTu((BanSaoLuu)lv.SelectedItems[0].Tag);
            };
            lblTrangThai.Left = 10; lblTrangThai.Top = 70; lblTrangThai.AutoSize = true;
            pnlDuoi.Controls.AddRange(new Control[] { lblXacNhan, txtXacNhan, btnKhoiPhuc, lblTrangThai });

            Controls.Add(lv);
            Controls.Add(pnlDuoi);
            Controls.Add(pnlNut);
            Controls.Add(lblTieuDe);

            Load += (s, e) =>
            {
                if (!AppSession.LaAdmin)
                {
                    MessageBox.Show("Chỉ Admin được sao lưu / phục hồi dữ liệu.", "Không đủ quyền",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }
                NapDanhSach();
            };
        }

        private void NapDanhSach()
        {
            try
            {
                lv.Items.Clear();
                foreach (var b in SaoLuuHelper.DanhSach())
                {
                    var it = new ListViewItem(b.Ngay.ToString("dd/MM/yyyy HH:mm:ss")) { Tag = b };
                    it.SubItems.Add(b.DuongDan);
                    it.SubItems.Add(b.DungLuongMB.ToString("0.0"));
                    it.SubItems.Add(b.CauTrucKhongRo ? "Không rõ" : b.CauTrucCu ? "Cũ" : "Hiện hành");
                    if (b.CauTrucCu) it.ForeColor = Color.DarkOrange;
                    lv.Items.Add(it);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đọc được lịch sử sao lưu:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void KhoiPhucTu(BanSaoLuu ban)
        {
            string duongDan = ban.DuongDan;
            if (!string.Equals(txtXacNhan.Text.Trim(), SaoLuuHelper.TenCSDL, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Chưa gõ đúng tên CSDL \"" + SaoLuuHelper.TenCSDL + "\" để xác nhận.",
                    "Chưa xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtXacNhan.Focus();
                return;
            }
            if (ban.CauTrucCu && MessageBox.Show("Bản sao lưu này có cấu trúc CSDL KHÁC (hoặc không rõ) so với phiên bản phần mềm hiện tại.\nSau khi khôi phục, phần mềm có thể báo lỗi cho tới khi chạy lại các script cập nhật CSDL.\n\nVẫn tiếp tục?",
                    "Cấu trúc CSDL cũ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            if (MessageBox.Show("Khôi phục từ:\n" + duongDan + "\n\nDữ liệu hiện tại sẽ bị ghi đè. Tiếp tục?",
                    "Xác nhận khôi phục", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            await ChayAsync("Đang khôi phục...", () =>
            {
                string banAnToan = SaoLuuHelper.KhoiPhuc(duongDan, txtXacNhan.Text.Trim());
                return "Đã khôi phục. Bản an toàn trước đó: " + banAnToan;
            });
            txtXacNhan.Clear();
        }

        private async System.Threading.Tasks.Task ChayAsync(string dangChay, Func<string> viec)
        {
            SetBan(true, dangChay);
            try
            {
                string kq = await System.Threading.Tasks.Task.Run(viec);
                lblTrangThai.Text = kq;
                lblTrangThai.ForeColor = Color.SeaGreen;
                NapDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Firebrick;
                MessageBox.Show(ex.Message, "Thao tác thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { SetBan(false, null); }
        }

        private void SetBan(bool ban, string thongBao)
        {
            btnSaoLuu.Enabled = btnKhoiPhuc.Enabled = btnLamMoi.Enabled = !ban;
            UseWaitCursor = ban;
            if (thongBao != null) { lblTrangThai.Text = thongBao; lblTrangThai.ForeColor = Color.DimGray; }
        }
    }
}
