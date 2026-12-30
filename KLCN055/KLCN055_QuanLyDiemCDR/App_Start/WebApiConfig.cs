using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace KLCN055_QuanLyDiemCDR
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // WinForms không phải trình duyệt nên không bật CORS; token Bearer cấp qua api/auth/dangnhap.

            // Dùng Attribute Routing: [Route("api/auth/dangnhap")]
            config.MapHttpAttributeRoutes();

            // BusinessException / lỗi THROW của SQL -> 400 {message}; lỗi khác -> 500 chung
            config.Filters.Add(new ApiExceptionFilter());
            config.Filters.Add(new ApiBangCotFilter());

            // JSON giữ nguyên tên trường như đặt trong server (cột SQL giữ nguyên hoa/thường)
            config.Formatters.Remove(config.Formatters.XmlFormatter);
            config.Formatters.JsonFormatter.SerializerSettings.ContractResolver = new DefaultContractResolver();
        }
    }
}
