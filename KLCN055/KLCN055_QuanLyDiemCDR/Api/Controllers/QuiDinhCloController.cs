using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/quidinhclo")]
    public class QuiDinhCloController : ApiBaseController
    {
        [HttpGet, Route("hocphan-theobomon"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetHocphanTheobomon()
        {
            var b = Query();
            return Ok(ApiDb.Proc("sp_TBM_DanhSachHocPhan_TheoBoMon", b, ApiDb.T("MaCTDT"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [PhamVi(Loai = "hocphan", Tham = "hp")]
        [HttpGet, Route("matran-hocphan"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetMatranHocphan()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                SELECT p.PLOId, p.MaPLO, m.KyHieu
                FROM MaTran_HocPhan_PLO m
                JOIN PLO p ON p.PLOId = m.PLOId
                WHERE m.HocPhanId = @hp
                ORDER BY TRY_CAST(REPLACE(p.MaPLO, 'PLO', '') AS INT)", b, ApiDb.T("hp")));
        }

        [HttpPost, Route("thietlap-dsclo"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult PostThietlapDsclo(JObject body)
        {
            var b = body;
            if (!HocPhanTrongPhamVi(Id(b, "HocPhanId"))) return NgoaiPhamVi();
            return Ok(ApiDb.Proc("sp_TBM_ThietLapDanhSachCLO", b, ApiDb.T("HocPhanId", "DanhSachMaCLO"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpPost, Route("xoa-cloplo-hocphan"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult PostXoaCloploHocphan(JObject body)
        {
            var b = body;
            if (!HocPhanTrongPhamVi(Id(b, "hp"))) return NgoaiPhamVi();
            ApiDb.Bang(@"
                    DELETE cp
                    FROM CLO_PLO cp
                    JOIN dbo.CLO c ON c.CLOId = cp.CLOId
                    WHERE c.HocPhanId = @hp AND c.MaCLO LIKE 'CLO[0-9]%';", b, ApiDb.T("hp"));
            return Ok(new { ok = true });
        }

        [HttpPost, Route("tao-cloplo-tumatran"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult PostTaoCloploTumatran(JObject body)
        {
            var b = body;
            if (!HocPhanTrongPhamVi(Id(b, "hp"))) return NgoaiPhamVi();
            ApiDb.Bang(@"
                    ;WITH cte_mt AS (
                        SELECT m.PLOId, m.KyHieu,
                               ROW_NUMBER() OVER (ORDER BY TRY_CAST(REPLACE(p.MaPLO, 'PLO', '') AS INT)) AS STT
                        FROM MaTran_HocPhan_PLO m
                        JOIN PLO p ON p.PLOId = m.PLOId
                        WHERE m.HocPhanId = @hp
                    ),
                    cte_clo AS (
                        SELECT CLOId,
                               CAST(SUBSTRING(MaCLO, 4, LEN(MaCLO) - 3) AS INT) AS STT
                        FROM dbo.CLO
                        WHERE HocPhanId = @hp AND MaCLO LIKE 'CLO[0-9]%'
                    )
                    INSERT INTO CLO_PLO (CLOId, PLOId)
                    SELECT cl.CLOId, mt.PLOId
                    FROM cte_clo cl JOIN cte_mt mt ON mt.STT = cl.STT;

                    ;WITH cte_mt AS (
                        SELECT m.PLOId, m.KyHieu,
                               ROW_NUMBER() OVER (ORDER BY TRY_CAST(REPLACE(p.MaPLO, 'PLO', '') AS INT)) AS STT
                        FROM MaTran_HocPhan_PLO m
                        JOIN PLO p ON p.PLOId = m.PLOId
                        WHERE m.HocPhanId = @hp
                    ),
                    cte_clo AS (
                        SELECT CLOId,
                               CAST(SUBSTRING(MaCLO, 4, LEN(MaCLO) - 3) AS INT) AS STT
                        FROM dbo.CLO
                        WHERE HocPhanId = @hp AND MaCLO LIKE 'CLO[0-9]%'
                    )
                    UPDATE c
                    SET c.MucDoNangLuc_CuNhan = mt.KyHieu,
                        c.MucNangLuc = TRY_CAST(SUBSTRING(mt.KyHieu, 2, 10) AS INT)
                    FROM dbo.CLO c
                    JOIN cte_clo cl ON cl.CLOId = c.CLOId
                    JOIN cte_mt mt ON mt.STT = cl.STT;", b, ApiDb.T("hp"));
            return Ok(new { ok = true });
        }

        [PhamVi(Loai = "hocphan", Tham = "hp")]
        [HttpGet, Route("maclo-hocphan"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetMacloHocphan()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT MaCLO FROM CLO WHERE HocPhanId = @hp ORDER BY MaCLO", b, ApiDb.T("hp")));
        }

        [PhamVi(Loai = "hocphan", Tham = "hp")]
        [HttpGet, Route("clo-hocphan"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetCloHocphan()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                SELECT c.CLOId, c.MaCLO, c.MoTa, c.MucNangLuc, c.MucDoNangLuc_CuNhan, c.NguongDatPhanTram,
                       ISNULL(STUFF((
                           SELECT ', ' + p.MaPLO
                           FROM CLO_PLO cp JOIN PLO p ON p.PLOId = cp.PLOId
                           WHERE cp.CLOId = c.CLOId
                           ORDER BY p.MaPLO
                           FOR XML PATH('')), 1, 2, ''), '') AS DanhSachPLO
                FROM CLO c
                WHERE c.HocPhanId = @hp
                ORDER BY c.MaCLO", b, ApiDb.T("hp")));
        }

        [HttpPut, Route("nguong-clo"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult PutNguongClo(JObject body)
        {
            var b = body;
            if (!CloTrongPhamVi(Id(b, "c"))) return NgoaiPhamVi();
            // Ngưỡng đạt CLO cố định 40% (script 26): không cho đổi
            return BadRequest("Ngưỡng đạt CLO cố định 40%, không thay đổi được.");
        }
    }
}
