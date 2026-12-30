using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Compilation;
using System.Web.Hosting;
using KLCN055_QuanLyDiemCDR.Models;

namespace KLCN055_QuanLyDiemCDR.Helpers
{
    /// <summary>
    /// Làm nóng ứng dụng ngay sau khi khởi động: dịch sẵn các view Razor, nạp mô hình EF và mở sẵn kết nối CSDL ở luồng nền.
    /// Không có bước này thì người đầu tiên mở mỗi trang phải chờ ASP.NET dịch view đó (2-6 giây mỗi khu vực).
    /// </summary>
    public static class KhoiDongNong
    {
        public static void Chay()
        {
            // EF dựng mô hình mất vài giây ở lần dùng đầu (bước đăng nhập dùng EF): chạy song song với việc dịch view
            HostingEnvironment.QueueBackgroundWorkItem(ct =>
            {
                try
                {
                    using (var db = new QLDiemCDR_KLCN055Entities1())
                        db.NguoiDungs.Select(u => u.NguoiDungId).FirstOrDefault();
                }
                catch (Exception ex) { LogHeThong.GhiLoi(ex, "KhoiDongNong_CSDL"); }
            });
            HostingEnvironment.QueueBackgroundWorkItem(ct =>
            {
                foreach (var v in DanhSachView())
                {
                    if (ct.IsCancellationRequested) return;
                    try { BuildManager.GetCompiledType(v); }
                    catch { }   // view lỗi biên dịch sẽ báo lỗi bình thường khi được mở
                }
            });
        }

        // Trang đích sau đăng nhập của từng vai trò (khớp AccountController.DieuHuongTheoVaiTro)
        private static readonly string[] TrangChu =
        {
            "~/Views/Account/DangNhap.cshtml",
            "~/Areas/TBM/Views/HocPhan/TrangChu.cshtml",
            "~/Areas/BCN/Views/CTDT/Index.cshtml",
            "~/Areas/CNHP/Views/Home/Index.cshtml",
            "~/Areas/GiangVien/Views/GiangVien/Index.cshtml",
            "~/Areas/SinhVien/Views/SinhVien/Index.cshtml",
            "~/Views/Account/ThongTin.cshtml",
        };

        // Trang đăng nhập và trang chủ từng vai trò (kéo theo layout của khu vực) dịch trước,
        // rồi tới các view dùng chung, trang Index của từng màn hình, cuối cùng là các view còn lại
        private static IEnumerable<string> DanhSachView()
        {
            string goc = HostingEnvironment.MapPath("~/").TrimEnd('\\');
            var tatCa = new[] { "Views", "Areas" }
                .Select(t => Path.Combine(goc, t))
                .Where(Directory.Exists)
                .SelectMany(t => Directory.EnumerateFiles(t, "*.cshtml", SearchOption.AllDirectories))
                .Select(f => "~" + f.Substring(goc.Length).Replace('\\', '/'))
                .ToList();
            Func<string, int> uuTien = v =>
                Array.FindIndex(TrangChu, t => t.Equals(v, StringComparison.OrdinalIgnoreCase)) >= 0 ? 0
                : v.IndexOf("/Shared/", StringComparison.OrdinalIgnoreCase) >= 0 || v.EndsWith("_ViewStart.cshtml", StringComparison.OrdinalIgnoreCase) ? 1
                : v.EndsWith("/Index.cshtml", StringComparison.OrdinalIgnoreCase) || v.EndsWith("/TrangChu.cshtml", StringComparison.OrdinalIgnoreCase) ? 2
                : 3;
            return tatCa.OrderBy(uuTien)
                        .ThenBy(v => Array.FindIndex(TrangChu, t => t.Equals(v, StringComparison.OrdinalIgnoreCase)));
        }
    }
}
