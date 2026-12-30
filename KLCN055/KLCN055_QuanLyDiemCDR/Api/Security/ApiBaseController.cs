using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace KLCN055_QuanLyDiemCDR.Api.Security
{
    /// <summary>Lớp cơ sở của mọi controller API: lấy người dùng đã xác thực và trả lỗi dạng {"message": "..."}.</summary>
    public abstract class ApiBaseController : ApiController
    {
        protected NguoiDungApi NguoiDung
        {
            get
            {
                object o;
                return Request.Properties.TryGetValue("nguoidung", out o) ? (NguoiDungApi)o : null;
            }
        }

        /// <summary>Khoa đang làm việc: tài khoản có khoa thì luôn là khoa đó; Admin chưa gán khoa được chọn khoa (giá trị client gửi); vai trò khác không có.</summary>
        protected int? KhoaHieuLuc(int? khoaTuClient)
        {
            if (NguoiDung.KhoaId.HasValue) return NguoiDung.KhoaId;
            return string.Equals(NguoiDung.VaiTro, "Admin", System.StringComparison.OrdinalIgnoreCase) ? khoaTuClient : null;
        }

        /// <summary>Tham số truy vấn của yêu cầu GET dưới dạng JObject (giá trị là chuỗi).</summary>
        protected Newtonsoft.Json.Linq.JObject Query()
        {
            var o = new Newtonsoft.Json.Linq.JObject();
            foreach (var kv in Request.GetQueryNameValuePairs())
            {
                // Trùng tên (kể cả khác hoa/thường) làm bộ lọc phạm vi và câu SQL đọc hai giá trị khác nhau.
                if (o.Property(kv.Key, System.StringComparison.OrdinalIgnoreCase) != null)
                    throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException("Tham số truy vấn bị trùng: " + kv.Key);
                o[kv.Key] = kv.Value;
            }
            return o;
        }

        /// <summary>Giá trị khoa hiệu lực cho tham số SQL: khoa của tài khoản, hoặc khoaId Admin chọn, hoặc DBNull.</summary>
        protected object KhoaGiaTri(Newtonsoft.Json.Linq.JObject b)
        {
            int? tu = null;
            Newtonsoft.Json.Linq.JToken v;
            int n;
            if (b != null && b.TryGetValue("khoaId", System.StringComparison.OrdinalIgnoreCase, out v) && int.TryParse((string)v, out n)) tu = n;
            var k = KhoaHieuLuc(tu);
            return k.HasValue ? (object)k.Value : System.DBNull.Value;
        }

        /// <summary>Bộ môn của người gọi (bảng GiangVien) hoặc DBNull.</summary>
        protected object BoMonCuaToi()
        {
            var dt = KLCN055_QuanLyDiemCDR.Data.DbHelper.Sql("SELECT BoMonId FROM GiangVien WHERE NguoiDungId = @id",
                new System.Data.SqlClient.SqlParameter("@id", NguoiDung.NguoiDungId));
            return dt.Rows.Count == 0 || dt.Rows[0]["BoMonId"] == System.DBNull.Value ? System.DBNull.Value : dt.Rows[0]["BoMonId"];
        }

        /// <summary>Bộ môn dùng khi ghi dữ liệu: TBM luôn là bộ môn của mình (không cho tự chọn bộ môn khác); vai trò khác dùng giá trị client gửi (khóa BoMonId).</summary>
        protected object BoMonChoGhi(Newtonsoft.Json.Linq.JObject b)
        {
            if (string.Equals(NguoiDung.VaiTro, "TBM", System.StringComparison.OrdinalIgnoreCase)) return BoMonCuaToi();
            Newtonsoft.Json.Linq.JToken v = null;
            if (b != null) b.TryGetValue("BoMonId", System.StringComparison.OrdinalIgnoreCase, out v);
            return KLCN055_QuanLyDiemCDR.Api.Repositories.ApiDb.GiaTri(v);
        }


        // ===================== PHẠM VI THEO KHOA / BỘ MÔN =====================
        // Admin: mọi dữ liệu. TBM: chỉ dữ liệu thuộc bộ môn của mình (và cùng khoa). Vai trò khác (BCNKhoa...): chỉ dữ liệu thuộc khoa của mình.
        private bool LaAdminApi { get { return string.Equals(NguoiDung.VaiTro, "Admin", System.StringComparison.OrdinalIgnoreCase); } }
        private bool LaTbmApi { get { return string.Equals(NguoiDung.VaiTro, "TBM", System.StringComparison.OrdinalIgnoreCase); } }

        private int DemSql(string sql, params System.Data.SqlClient.SqlParameter[] ps)
        {
            var dt = KLCN055_QuanLyDiemCDR.Data.DbHelper.Sql(sql, ps);
            return dt.Rows.Count == 0 ? 0 : System.Convert.ToInt32(dt.Rows[0][0]);
        }

        private System.Data.SqlClient.SqlParameter PK() { return new System.Data.SqlClient.SqlParameter("@k", NguoiDung.KhoaId.HasValue ? (object)NguoiDung.KhoaId.Value : System.DBNull.Value); }

        /// <summary>Giá trị id lấy từ thân/query JSON (khóa không phân biệt hoa thường); DBNull nếu thiếu.</summary>
        protected object Id(Newtonsoft.Json.Linq.JObject b, string ten)
        {
            Newtonsoft.Json.Linq.JToken v = null;
            if (b != null) b.TryGetValue(ten, System.StringComparison.OrdinalIgnoreCase, out v);
            return KLCN055_QuanLyDiemCDR.Api.Repositories.ApiDb.GiaTri(v);
        }

        protected IHttpActionResult NgoaiPhamVi()
        {
            return Loi(HttpStatusCode.Forbidden, "Dữ liệu này không thuộc khoa/bộ môn của bạn.");
        }

        protected bool CtdtTrongPhamVi(object ctdtId)
        {
            if (LaAdminApi) return true;
            if (ctdtId == System.DBNull.Value) return false;
            return DemSql("SELECT COUNT(*) FROM ChuongTrinhDaoTao WHERE CTDTId = @c AND KhoaQuanLyCTDTId = @k",
                new System.Data.SqlClient.SqlParameter("@c", ctdtId), PK()) > 0;
        }

        protected bool CtdtTheoMaTrongPhamVi(string ma)
        {
            if (LaAdminApi) return true;
            return DemSql("SELECT COUNT(*) FROM ChuongTrinhDaoTao WHERE MaCTDT = @c AND KhoaQuanLyCTDTId = @k",
                new System.Data.SqlClient.SqlParameter("@c", (object)ma ?? System.DBNull.Value), PK()) > 0;
        }

        protected bool HocPhanTrongPhamVi(object hocPhanId)
        {
            if (LaAdminApi) return true;
            if (hocPhanId == System.DBNull.Value) return false;
            return DemSql(@"SELECT COUNT(*) FROM HocPhan hp JOIN ChuongTrinhDaoTao c ON c.CTDTId = hp.CTDTId
                            WHERE hp.HocPhanId = @h AND (hp.KhoaQuanLyMonHocId = @k OR c.KhoaQuanLyCTDTId = @k)
                              AND (@tbm = 0 OR hp.BoMonId = @bm)",
                new System.Data.SqlClient.SqlParameter("@h", hocPhanId), PK(),
                new System.Data.SqlClient.SqlParameter("@tbm", LaTbmApi ? 1 : 0),
                new System.Data.SqlClient.SqlParameter("@bm", BoMonCuaToi())) > 0;
        }

        protected bool CloTrongPhamVi(object cloId)
        {
            if (LaAdminApi) return true;
            if (cloId == System.DBNull.Value) return false;
            var dt = KLCN055_QuanLyDiemCDR.Data.DbHelper.Sql("SELECT HocPhanId FROM CLO WHERE CLOId = @c", new System.Data.SqlClient.SqlParameter("@c", cloId));
            return dt.Rows.Count > 0 && HocPhanTrongPhamVi(dt.Rows[0]["HocPhanId"]);
        }

        protected bool PloTrongPhamVi(object ploId)
        {
            if (LaAdminApi) return true;
            if (ploId == System.DBNull.Value) return false;
            var dt = KLCN055_QuanLyDiemCDR.Data.DbHelper.Sql("SELECT CTDTId FROM PLO WHERE PLOId = @p", new System.Data.SqlClient.SqlParameter("@p", ploId));
            return dt.Rows.Count > 0 && CtdtTrongPhamVi(dt.Rows[0]["CTDTId"]);
        }

        /// <summary>PLO và học phần phải cùng một CTĐT (dùng cho ma trận học phần – PLO).</summary>
        protected bool HocPhanVaPloCungCtdt(object hocPhanId, object ploId)
        {
            if (hocPhanId == System.DBNull.Value || ploId == System.DBNull.Value) return false;
            return DemSql("SELECT COUNT(*) FROM HocPhan hp JOIN PLO p ON p.CTDTId = hp.CTDTId WHERE hp.HocPhanId = @h AND p.PLOId = @p",
                new System.Data.SqlClient.SqlParameter("@h", hocPhanId), new System.Data.SqlClient.SqlParameter("@p", ploId)) > 0;
        }

        /// <summary>CLO và PLO phải cùng một CTĐT.</summary>
        protected bool CloVaPloCungCtdt(object cloId, object ploId)
        {
            if (cloId == System.DBNull.Value || ploId == System.DBNull.Value) return false;
            return DemSql(@"SELECT COUNT(*) FROM CLO c JOIN HocPhan hp ON hp.HocPhanId = c.HocPhanId JOIN PLO p ON p.CTDTId = hp.CTDTId
                            WHERE c.CLOId = @c AND p.PLOId = @p",
                new System.Data.SqlClient.SqlParameter("@c", cloId), new System.Data.SqlClient.SqlParameter("@p", ploId)) > 0;
        }

        protected bool LopTrongPhamVi(object lopId)
        {
            if (LaAdminApi) return true;
            if (lopId == System.DBNull.Value) return false;
            var dt = KLCN055_QuanLyDiemCDR.Data.DbHelper.Sql("SELECT HocPhanId FROM LopHocPhan WHERE LopHocPhanId = @l", new System.Data.SqlClient.SqlParameter("@l", lopId));
            return dt.Rows.Count > 0 && HocPhanTrongPhamVi(dt.Rows[0]["HocPhanId"]);
        }

        protected bool BaiTrongPhamVi(object baiId)
        {
            if (LaAdminApi) return true;
            if (baiId == System.DBNull.Value) return false;
            var dt = KLCN055_QuanLyDiemCDR.Data.DbHelper.Sql("SELECT LopHocPhanId FROM BaiKiemTra WHERE BaiKiemTraId = @b", new System.Data.SqlClient.SqlParameter("@b", baiId));
            return dt.Rows.Count > 0 && dt.Rows[0]["LopHocPhanId"] != System.DBNull.Value && LopTrongPhamVi(dt.Rows[0]["LopHocPhanId"]);
        }

        protected bool LaAdminOrTrong(object boMonId)
        {
            return LaAdminApi || BoMonTrongPhamVi(boMonId);
        }

        protected bool BoMonTrongPhamVi(object boMonId)
        {
            if (LaAdminApi) return true;
            if (boMonId == System.DBNull.Value) return false;
            if (LaTbmApi) { var m = BoMonCuaToi(); return m != System.DBNull.Value && System.Convert.ToInt32(m) == System.Convert.ToInt32(boMonId); }
            return DemSql("SELECT COUNT(*) FROM BoMon WHERE BoMonId = @b AND KhoaId = @k", new System.Data.SqlClient.SqlParameter("@b", boMonId), PK()) > 0;
        }

        /// <summary>Giảng viên thuộc phạm vi: TBM cùng bộ môn; vai trò khác cùng khoa (theo khoa của tài khoản hoặc khoa của bộ môn).</summary>
        protected bool GiangVienTrongPhamVi(object giangVienId)
        {
            if (LaAdminApi) return true;
            if (giangVienId == System.DBNull.Value) return false;
            var dt = KLCN055_QuanLyDiemCDR.Data.DbHelper.Sql(
                @"SELECT g.BoMonId, n.KhoaId AS KhoaTK, b.KhoaId AS KhoaBM FROM GiangVien g
                  JOIN NguoiDung n ON n.NguoiDungId = g.NguoiDungId LEFT JOIN BoMon b ON b.BoMonId = g.BoMonId WHERE g.GiangVienId = @g",
                new System.Data.SqlClient.SqlParameter("@g", giangVienId));
            if (dt.Rows.Count == 0) return false;
            var r = dt.Rows[0];
            if (LaTbmApi)
            {
                var m = BoMonCuaToi();
                return m != System.DBNull.Value && r["BoMonId"] != System.DBNull.Value && System.Convert.ToInt32(r["BoMonId"]) == System.Convert.ToInt32(m);
            }
            if (!NguoiDung.KhoaId.HasValue) return false;
            int k = NguoiDung.KhoaId.Value;
            // Khoa của giảng viên = khoa của tài khoản; nếu tài khoản chưa gán khoa thì lấy khoa của bộ môn.
            object khoaGv = r["KhoaTK"] != System.DBNull.Value ? r["KhoaTK"] : r["KhoaBM"];
            return khoaGv != System.DBNull.Value && System.Convert.ToInt32(khoaGv) == k;
        }

        protected bool PhanCongTrongPhamVi(object phanCongId)
        {
            if (LaAdminApi) return true;
            if (phanCongId == System.DBNull.Value) return false;
            var dt = KLCN055_QuanLyDiemCDR.Data.DbHelper.Sql("SELECT LopHocPhanId, GiangVienId FROM PhanCongGiangDay WHERE PhanCongId = @p", new System.Data.SqlClient.SqlParameter("@p", phanCongId));
            return dt.Rows.Count > 0 && LopTrongPhamVi(dt.Rows[0]["LopHocPhanId"]) && GiangVienTrongPhamVi(dt.Rows[0]["GiangVienId"]);
        }

        /// <summary>Giảng viên đích (b["id"] là GiangVienId) có thuộc phạm vi của người gọi không.</summary>
        protected bool GiangVienThuocBoMonToi(Newtonsoft.Json.Linq.JObject b)
        {
            var id = Id(b, "id");
            if (!GiangVienTrongPhamVi(id)) return false;
            // Không cho sửa/xóa tài khoản Admin hay BCNKhoa qua dòng GiangVien của họ (trừ Admin).
            return LaAdminApi || DemSql(@"SELECT COUNT(*) FROM GiangVien g JOIN NguoiDung n ON n.NguoiDungId = g.NguoiDungId
                JOIN VaiTro v ON v.VaiTroId = n.VaiTroId WHERE g.GiangVienId = @g AND v.TenVaiTro IN ('Admin','BCNKhoa')",
                new System.Data.SqlClient.SqlParameter("@g", id)) == 0;
        }

        protected IHttpActionResult Loi(HttpStatusCode ma, string thongDiep)
        {
            return Content(ma, new { message = thongDiep });
        }
    }
}
