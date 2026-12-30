namespace KLCN055_QuanLyDiemCDR.Helpers
{
    public static class DotThiHelper
    {
        public static string TenTrangThai(int tt)
        {
            switch (tt)
            {
                case 0: return "Đang nhập";
                case 2: return "Chờ TBM duyệt";
                case 3: return "Chờ BCN công bố";
                case 4: return "Đã công bố";
                default: return "—";
            }
        }

        public static string MauTrangThai(int tt)
        {
            switch (tt)
            {
                case 0: return "warning";
                case 2: return "info";
                case 3: return "primary";
                case 4: return "success";
                default: return "default";
            }
        }

        public const string Excel = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    }
}
