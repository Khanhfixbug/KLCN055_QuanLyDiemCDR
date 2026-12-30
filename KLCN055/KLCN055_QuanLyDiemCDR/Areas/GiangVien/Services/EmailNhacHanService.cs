using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Text;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Helpers;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Services
{
    /// <summary>
    /// Gửi email nhắc giảng viên các bài kiểm tra sắp đến hoặc đã quá hạn nhập điểm (lớp chưa chốt).
    /// Mỗi giảng viên nhận một email gộp mỗi ngày; mỗi lớp chỉ thử gửi một lần trong ngày (ghi ở bảng EmailNhacHan).
    /// Cấu hình: Email.NhacHan.Gio, Email.NhacHan.SoNgayBaoTruoc trong appSettings và mục system.net/mailSettings.
    /// </summary>
    public class EmailNhacHanService
    {
        private static string Cfg(string khoa) { return ConfigurationManager.AppSettings[khoa]; }

        /// <summary>Đến giờ cấu hình thì gửi; trả về số email đã gửi thành công (0 nếu chưa tới giờ hoặc chưa cấu hình SMTP).</summary>
        public int GuiNeuDenGio()
        {
            TimeSpan gio;
            if (!TimeSpan.TryParse(Cfg("Email.NhacHan.Gio"), out gio)) return 0;
            if (DateTime.Now < DateTime.Today + gio) return 0;
            return GuiNgay();
        }

        public static bool DaCauHinhSmtp { get { return !string.IsNullOrWhiteSpace(Cfg("Email.Smtp.Host")); } }

        public int GuiNgay()
        {
            int soLoi;
            return GuiNgay(null, false, out soLoi);
        }

        /// <summary>Nút "Gửi email nhắc hạn ngay" (web TBM và WinForms): gửi lại được nhiều lần, trả câu thông báo kết quả.
        /// coLoi = true khi có email gửi lỗi. Chưa cấu hình SMTP thì ném BusinessException.</summary>
        public string GuiNgayVaBaoKetQua(System.Collections.Generic.ISet<int> chiLop, out bool coLoi)
        {
            if (!DaCauHinhSmtp)
                throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException(
                    "Chưa cấu hình SMTP (Email.Smtp.Host trong appsettings.local.config) nên không gửi được email.");
            int soLoi;
            int so = GuiNgay(chiLop, true, out soLoi);
            coLoi = soLoi > 0;
            if (so == 0 && soLoi == 0)
                return "Không có email nào cần gửi: chưa có lớp chưa chốt điểm nào sắp đến hạn (trong "
                     + (Cfg("Email.NhacHan.SoNgayBaoTruoc") ?? "3") + " ngày) hoặc quá hạn tối đa 30 ngày.";
            if (soLoi == 0) return "Đã gửi email nhắc hạn cho " + so + " giảng viên.";
            return "Đã gửi " + so + " email, " + soLoi + " email gửi lỗi (xem nhật ký lỗi hệ thống).";
        }

        /// <summary>Gửi ngay (không chờ giờ cấu hình). chiLop != null: chỉ nhắc các lớp trong tập này (vd. lớp của bộ môn TBM).
        /// guiLai = true: bỏ giới hạn mỗi lớp 1 lần/ngày (nút gửi tay).</summary>
        public int GuiNgay(System.Collections.Generic.ISet<int> chiLop, bool guiLai, out int soLoi)
        {
            soLoi = 0;
            if (!DaCauHinhSmtp) return 0;   // chưa cấu hình SMTP: không gửi, không ghi nhật ký

            int soNgay;
            if (!int.TryParse(Cfg("Email.NhacHan.SoNgayBaoTruoc"), out soNgay)) soNgay = 3;

            DataTable dt = DbHelper.Proc("dbo.sp_LayEmailNhacHanNhapDiem",
                new SqlParameter("@SoNgayBaoTruoc", soNgay), new SqlParameter("@GuiLai", guiLai));
            int daGui = 0;
            var dsDong = dt.AsEnumerable().Where(r => chiLop == null || chiLop.Contains(Convert.ToInt32(r["LopHocPhanId"])));
            foreach (var nhom in dsDong.GroupBy(r => Convert.ToInt32(r["NguoiDungId"])))
            {
                var dong = nhom.ToList();
                string loi = null;
                try { GuiMail(DbHelper.S(dong[0]["Email"]), DbHelper.S(dong[0]["HoTen"]), dong); daGui++; }
                catch (Exception ex) { loi = ex.Message; soLoi++; LogHeThong.GhiLoi(ex, "EmailNhacHan"); }

                foreach (int lopId in dong.Select(r => Convert.ToInt32(r["LopHocPhanId"])).Distinct())
                    DbHelper.Exec("dbo.sp_GhiNhanEmailNhacHan",
                        new SqlParameter("@NguoiDungId", nhom.Key),
                        new SqlParameter("@LopHocPhanId", lopId),
                        new SqlParameter("@ThanhCong", loi == null),
                        new SqlParameter("@ChiTiet", DbHelper.O(loi)));
            }
            return daGui;
        }

        private static SmtpClient TaoSmtp()
        {
            int cong;
            if (!int.TryParse(Cfg("Email.Smtp.Port"), out cong)) cong = 587;
            var smtp = new SmtpClient(Cfg("Email.Smtp.Host"), cong)
            {
                EnableSsl = !string.Equals(Cfg("Email.Smtp.EnableSsl"), "false", StringComparison.OrdinalIgnoreCase),
                Timeout = 30000
            };
            string user = Cfg("Email.Smtp.User");
            if (!string.IsNullOrWhiteSpace(user))
                smtp.Credentials = new System.Net.NetworkCredential(user, Cfg("Email.Smtp.Password"));
            return smtp;
        }

        private static void GuiMail(string email, string hoTen, System.Collections.Generic.List<DataRow> dong)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Kính gửi " + hoTen + ",");
            sb.AppendLine();
            sb.AppendLine("Hệ thống Quản lý & Đánh giá Chuẩn đầu ra học phần nhắc thầy/cô các lớp học phần sắp đến hạn hoặc đã quá hạn nhập điểm:");
            sb.AppendLine();
            foreach (var r in dong)
            {
                int conLai = Convert.ToInt32(r["SoNgayConLai"]);
                string tinhTrang = conLai < 0 ? "ĐÃ QUÁ HẠN " + (-conLai) + " ngày"
                                 : conLai == 0 ? "hạn là HÔM NAY"
                                 : "còn " + conLai + " ngày";
                string bai = DbHelper.S(r["TenBaiKiemTra"]);   // null: hạn đặt cho cả lớp
                sb.AppendLine(string.Format("- Lớp {0} ({1}): {2}hạn nhập điểm {3:dd/MM/yyyy}, {4}.",
                    r["MaLopHP"], r["TenMonHoc"], bai == null ? "" : "bài \"" + bai + "\", ", Convert.ToDateTime(r["HanNopDiem"]), tinhTrang));
            }
            sb.AppendLine();
            sb.AppendLine("Vui lòng đăng nhập hệ thống để nhập điểm và chốt bảng điểm đúng hạn.");
            sb.AppendLine("Đây là email tự động, vui lòng không trả lời.");

            int quaHan = dong.Where(r => Convert.ToInt32(r["SoNgayConLai"]) < 0).Select(r => Convert.ToInt32(r["LopHocPhanId"])).Distinct().Count();
            int soLop = dong.Select(r => Convert.ToInt32(r["LopHocPhanId"])).Distinct().Count();
            string tieuDe = quaHan > 0
                ? "[Cảnh báo] " + quaHan + " lớp học phần đã quá hạn nhập điểm"
                : "[Nhắc hạn] " + soLop + " lớp học phần sắp đến hạn nhập điểm";

            using (var mail = new MailMessage())
            using (var smtp = TaoSmtp())
            {
                string tu = Cfg("Email.Smtp.From");
                if (string.IsNullOrWhiteSpace(tu)) tu = Cfg("Email.Smtp.User");
                mail.From = new MailAddress(tu, "Hệ thống Quản lý CĐR học phần", Encoding.UTF8);
                mail.To.Add(email);
                mail.Subject = tieuDe;
                mail.SubjectEncoding = Encoding.UTF8;
                mail.Body = sb.ToString();
                mail.BodyEncoding = Encoding.UTF8;
                smtp.Send(mail);
            }
        }
    }

    public static class EmailNhacHanTuDong
    {
        private static System.Threading.Timer _timer;
        private static int _dangChay;

        public static void Khoi()
        {
            if (_timer != null) return;
            _timer = new System.Threading.Timer(_ => Chay(), null, TimeSpan.FromSeconds(45), TimeSpan.FromMinutes(1));
        }

        private static void Chay()
        {
            if (System.Threading.Interlocked.Exchange(ref _dangChay, 1) == 1) return;   // lần trước chưa xong
            try { new EmailNhacHanService().GuiNeuDenGio(); }
            catch (Exception ex) { LogHeThong.GhiLoi(ex, "EmailNhacHan_TuDong"); }
            finally { System.Threading.Interlocked.Exchange(ref _dangChay, 0); }
        }
    }
}
