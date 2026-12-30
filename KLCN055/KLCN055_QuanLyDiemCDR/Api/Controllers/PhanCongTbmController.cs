using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/phancongtbm")]
    public class PhanCongTbmController : ApiBaseController
    {
        [PhamVi(Loai = "nguoidung", Cot = "NguoiDungId")]
        [HttpGet, Route("danhsach"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult GetDanhsach()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"SELECT nd.NguoiDungId, nd.TaiKhoan, nd.HoTen,
                        ISNULL(gv.BoMon, N'') AS BoMon, vt.TenVaiTro,
                        nd.KhoaId, ISNULL(k.TenKhoa, N'') AS TenKhoa
                    FROM NguoiDung nd
                    JOIN VaiTro vt ON vt.VaiTroId = nd.VaiTroId
                    LEFT JOIN GiangVien gv ON gv.NguoiDungId = nd.NguoiDungId
                    LEFT JOIN Khoa k ON k.KhoaId = nd.KhoaId
                    WHERE vt.TenVaiTro IN ('GiangVien','CNHP','TBM')
                    ORDER BY vt.TenVaiTro, nd.TaiKhoan", b, ApiDb.T()));
        }

        [PhamVi(Loai = "nguoidung", Cot = "NguoiDungId")]
        [HttpGet, Route("combo-nguoidung"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult GetComboNguoidung()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT NguoiDungId, TaiKhoan + ' - ' + HoTen AS Ten FROM NguoiDung WHERE TrangThai = 1 ORDER BY TaiKhoan", b, ApiDb.T()));
        }

        [HttpGet, Route("combo-khoa"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult GetComboKhoa()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT KhoaId, TenKhoa FROM Khoa ORDER BY TenKhoa", b, ApiDb.T()));
        }

        [HttpGet, Route("combo-vaitro"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult GetComboVaitro()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT VaiTroId, TenVaiTro FROM VaiTro WHERE TenVaiTro IN ('TBM')", b, ApiDb.T()));
        }

        [HttpPut, Route("capvaitro"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult PutCapvaitro(JObject body)
        {
            var b = body;
            // Chỉ được cấp vai trò TBM (form chỉ liệt kê TBM); không tin vai trò client gửi.
            var vtx = ApiDb.Bang("SELECT TenVaiTro FROM VaiTro WHERE VaiTroId = @vt", b, ApiDb.T("vt"));
            if (vtx.Rows.Count == 0 || !string.Equals(System.Convert.ToString(vtx.Rows[0]["TenVaiTro"]).Trim(), "TBM", System.StringComparison.OrdinalIgnoreCase))
                return Loi(System.Net.HttpStatusCode.BadRequest, "Chỉ được cấp vai trò Trưởng bộ môn (TBM).");
                        // Người được cấp phải là giảng viên/CNHP/TBM hiện có, cùng khoa với người cấp (Admin: mọi khoa); khoa gán cho TBM do server quyết định.
            var tgt = ApiDb.Bang("SELECT vt.TenVaiTro, nd.KhoaId FROM NguoiDung nd JOIN VaiTro vt ON vt.VaiTroId = nd.VaiTroId WHERE nd.NguoiDungId = @nd", b, ApiDb.T("nd"));
            if (tgt.Rows.Count == 0) return Loi(System.Net.HttpStatusCode.BadRequest, "Không tìm thấy người dùng.");
            var vtHienTai = System.Convert.ToString(tgt.Rows[0]["TenVaiTro"]).Trim();
            if (vtHienTai != "GiangVien" && vtHienTai != "CNHP" && vtHienTai != "TBM")
                return Loi(System.Net.HttpStatusCode.BadRequest, "Chỉ được cấp chức danh TBM cho giảng viên/CNHP.");
            bool laAdmin = string.Equals(NguoiDung.VaiTro, "Admin", System.StringComparison.OrdinalIgnoreCase);
            if (!laAdmin && (tgt.Rows[0]["KhoaId"] == System.DBNull.Value || !NguoiDung.KhoaId.HasValue
                || System.Convert.ToInt32(tgt.Rows[0]["KhoaId"]) != NguoiDung.KhoaId.Value))
                return NgoaiPhamVi();
            object khoaGan = laAdmin ? Id(b, "khoa") : (object)NguoiDung.KhoaId.Value;
            ApiDb.Bang(@"UPDATE NguoiDung SET VaiTroId = @vt,
                            KhoaId = CASE WHEN @laTBM = 1 THEN @khoa ELSE KhoaId END
                        WHERE NguoiDungId = @nd;
                        IF NOT EXISTS (SELECT 1 FROM GiangVien WHERE NguoiDungId = @nd)
                            INSERT INTO GiangVien (NguoiDungId, BoMon) VALUES (@nd, @bm);
                        ELSE
                            UPDATE GiangVien SET BoMon = @bm WHERE NguoiDungId = @nd;", b, ApiDb.T("vt", "nd", "bm", "laTBM"), new System.Data.SqlClient.SqlParameter("@khoa", khoaGan));
            return Ok(new { ok = true });
        }
    }
}
