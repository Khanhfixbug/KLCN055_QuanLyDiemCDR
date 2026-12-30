using System;
using System.Collections.Generic;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using QuanLyCDR.Data;

namespace QuanLyCDR.Helpers
{
    public class BanSaoLuu
    {
        public string DuongDan { get; set; }
        public DateTime Ngay { get; set; }
        public decimal DungLuongMB { get; set; }
        public bool CauTrucCu { get; set; }       // cấu trúc CSDL của bản này khác phiên bản hiện tại (hoặc không rõ): khôi phục có thể làm
        public bool CauTrucKhongRo { get; set; }  // bản không do phần mềm tạo nên không có dấu vân tay cấu trúc
        public string Loai { get; set; }
    }

    /// <summary>Sao lưu / khôi phục CSDL qua API của website (máy chủ web chạy BACKUP/RESTORE; file .bak nằm trên máy chủ SQL Server).</summary>
    public static class SaoLuuHelper
    {
        private static string _tenCSDL;

        public static string TenCSDL
        {
            get
            {
                if (_tenCSDL == null) _tenCSDL = (string)ApiClient.Lay<JObject>("api/saoluu")["tenCSDL"];
                return _tenCSDL;
            }
        }

        /// <summary>Sao lưu đầy đủ; trả về đường dẫn file .bak.</summary>
        public static string SaoLuu(string hauTo = null)
        {
            return (string)ApiClient.Gui<JObject>(HttpMethod.Post, "api/saoluu", null)["duongDan"];
        }

        public static List<BanSaoLuu> DanhSach(int top = 20)
        {
            var j = ApiClient.Lay<JObject>("api/saoluu");
            _tenCSDL = (string)j["tenCSDL"];
            var kq = new List<BanSaoLuu>();
            foreach (JObject b in (JArray)j["danhSach"])
                kq.Add(new BanSaoLuu
                {
                    DuongDan = (string)b["DuongDan"],
                    Ngay = (DateTime)b["Ngay"],
                    DungLuongMB = (decimal)b["DungLuongMB"],
                    CauTrucCu = (bool)b["CauTrucCu"],
                    CauTrucKhongRo = (bool)b["CauTrucKhongRo"],
                    Loai = (string)b["Loai"]
                });
            return kq;
        }

        /// <summary>Khôi phục từ file .bak; xacNhan phải là tên CSDL. Trả về đường dẫn bản an toàn đã sao lưu trước khi ghi đè.</summary>
        public static string KhoiPhuc(string duongDan, string xacNhan)
        {
            var kq = ApiClient.Gui<JObject>(HttpMethod.Post, "api/saoluu/khoiphuc", new { duongDan, xacNhan });
            return (string)kq["banAnToan"];
        }
    }
}
