using QuanLyCDR.Data;
using QuanLyCDR.Helpers;
using System;
using System.Net;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Linq;

namespace QuanLyCDR.Forms.Login
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
            TaiAnhNen();
            LamTronGoc(pnlCard, 24);
            LamTronGoc(btnDangNhap, 24);
            CanGiuaCard();
            this.Resize += (s, e) => CanGiuaCard();
        }

        private void TaiAnhNen()
        {
            try
            {
                string thuMuc = Path.Combine(Application.StartupPath, "Resources");
                if (!Directory.Exists(thuMuc)) return;
                var files = Directory.GetFiles(thuMuc);
                string fNen = files.FirstOrDefault(f => Path.GetFileName(f).ToLower().Contains("nen"));
                string fLogo = files.FirstOrDefault(f => Path.GetFileName(f).ToLower().Contains("logo"));

                if (fNen != null) this.BackgroundImage = Image.FromFile(fNen);
                if (fLogo != null) picLogo.Image = Image.FromFile(fLogo);
            }
            catch { }
        }

        private void CanGiuaCard()
        {
            pnlCard.Location = new Point((ClientSize.Width - pnlCard.Width) / 2, (ClientSize.Height - pnlCard.Height) / 2);
        }

        private void LamTronGoc(Control c, int r)
        {
            var path = new GraphicsPath();
            path.AddArc(0, 0, r, r, 180, 90);
            path.AddArc(c.Width - r, 0, r, r, 270, 90);
            path.AddArc(c.Width - r, c.Height - r, r, r, 0, 90);
            path.AddArc(0, c.Height - r, r, r, 90, 90);
            path.CloseFigure();
            c.Region = new Region(path);
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaiKhoan.Text))
            {
                MessageBox.Show("Vui lòng nhập tài khoản.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTaiKhoan.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            try
            {
                var phien = ApiClient.DangNhap(txtTaiKhoan.Text.Trim(), txtMatKhau.Text, null);
                string vaiTro = phien.VaiTro;

                // Chỉ 3 vai trò này được dùng WinForms
                string[] choPhep = { "Admin", "TBM", "BCNKhoa" };
                bool duocVao = choPhep.Contains(vaiTro);

                if (!duocVao)
                {
                    ApiClient.DangXuat();
                    MessageBox.Show(
                        "Tài khoản này không được dùng ứng dụng desktop.\n\n" +
                        "Giảng viên / Chủ nhiệm học phần / Giáo vụ / Sinh viên: vui lòng đăng nhập trên WEBSITE.\n" +
                        "WinForms chỉ dành cho: Admin, Trưởng bộ môn, BCN Khoa",
                        "Không được phép truy cập",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMatKhau.Clear();
                    txtTaiKhoan.SelectAll();
                    txtTaiKhoan.Focus();
                    return;
                }

                // 1. GÁN THÔNG TIN VÀO APPSESSION TRƯỚC
                AppSession.NguoiDungId = phien.NguoiDungId;
                AppSession.TaiKhoan = phien.TaiKhoan;
                AppSession.HoTen = phien.HoTen;
                AppSession.VaiTro = vaiTro;

                // 2. GÁN KHOA THEO TÀI KHOẢN — tài khoản thuộc khoa nào thì vào thẳng khoa đó,
                //      KHÔNG cho chọn khoa khác (khoa lấy từ NguoiDung.KhoaId).
                AppSession.KhoaId = phien.KhoaId;

                if (!phien.KhoaId.HasValue)
                {
                    // Chỉ Admin chưa được gán khoa mới phải tự chọn; các vai trò khác bị từ chối.
                    if (vaiTro == "Admin")
                        KhoaSelector.ChonKhoa();

                    if (!AppSession.KhoaId.HasValue)
                    {
                        ApiClient.DangXuat();
                        MessageBox.Show(
                            "Tài khoản này chưa được gán vào khoa nào.\n" +
                            "Vui lòng liên hệ Admin để được gán khoa trước khi đăng nhập.",
                            "Chưa có khoa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMatKhau.Clear();
                        txtTaiKhoan.Focus();
                        return;
                    }
                }

                // 3. Tài khoản bị bắt đổi mật khẩu (cờ BatBuocDoiMatKhau trên web): đổi xong mới vào form chính
                if (phien.BatBuocDoiMatKhau)
                {
                    using (var f = new QuanLyCDR.Forms.HeThong.frmDoiMatKhau(true))
                        if (f.ShowDialog(this) != DialogResult.OK)
                        {
                            ApiClient.DangXuat();
                            txtMatKhau.Clear();
                            return;
                        }
                }

                // 4. ĐĂNG NHẬP THÀNH CÔNG → VÀO FORM CHÍNH
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ApiException ex) when (ex.Ma == HttpStatusCode.BadRequest)
            {
                MessageBox.Show(ex.Message, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhau.SelectAll();
                txtMatKhau.Focus();
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không xác định:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThuNho_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Minimized;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đóng?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.PasswordChar = chkHienMatKhau.Checked ? '\0' : '*';
        }

        private void btnKiemTraKetNoi_Click(object sender, EventArgs e)
        {
            try
            {
                ApiClient.Lay<object>("api/ping");
                MessageBox.Show("Kết nối API thành công ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối API:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}