using System;
using System.IO;

namespace KLCN055_QuanLyDiemCDR.Helpers
{
    public static class LogHeThong
    {
        private static readonly object _khoa = new object();

        public static void GhiLoi(Exception ex, string nguon)
        {
            try
            {
                var dir = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/Logs");
                Directory.CreateDirectory(dir);
                var file = Path.Combine(dir, "loi-" + DateTime.Now.ToString("yyyyMMdd") + ".txt");
                lock (_khoa)
                    File.AppendAllText(file,
                        $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{nguon}]{Environment.NewLine}{ex}{Environment.NewLine}");
            }
            catch { /* không bao giờ để việc ghi log làm sập request */ }
        }
    }
}