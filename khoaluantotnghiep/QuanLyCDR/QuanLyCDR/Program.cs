using QuanLyCDR.Forms.Login;
using QuanLyCDR.Helpers;
using System;
using System.Windows.Forms;

namespace QuanLyCDR
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                bool loiNghiepVu = e.Exception.GetType().Name == "BusinessException";
                MessageBox.Show(
                    loiNghiepVu ? e.Exception.Message : "Có lỗi xảy ra: " + e.Exception.Message,
                    loiNghiepVu ? "Thông báo" : "Lỗi",
                    MessageBoxButtons.OK,
                    loiNghiepVu ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
            };

            while (true)
            {
                DialogResult kqDangNhap;
                using (var frmLogin = new frmDangNhap())
                {
                    kqDangNhap = frmLogin.ShowDialog();
                }
                if (kqDangNhap != DialogResult.OK)
                    break;

                var manHinhChinh = new Form1();
                Application.Run(manHinhChinh);

                if (!manHinhChinh.YeuCauDangXuat)
                    break;

                AppSession.NguoiDungId = 0;
                AppSession.TaiKhoan = "";
                AppSession.HoTen = "";
                AppSession.VaiTro = "";
            }
        }
    }
}