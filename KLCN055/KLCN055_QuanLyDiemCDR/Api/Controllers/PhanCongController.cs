using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/phancong")]
    public class PhanCongController : ApiBaseController
    {
        [PhamVi(Loai = "phancong", Cot = "PhanCongId")]
        [HttpGet, Route("chitiet"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetChitiet()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"SELECT pc.PhanCongId, nd.HoTen AS GiangVien, gv.BoMon,
                    hp.MaHocPhan, hp.TenMonHoc, lhp.MaLopHP, hk.HocKy, hk.NamHoc, lhp.Phong, 
                    CASE WHEN pc.LaChuNhiemHocPhan = 1 THEN 'Có' ELSE '' END AS LaChuNhiemHocPhan
                    FROM PhanCongGiangDay pc
                    JOIN GiangVien gv ON gv.GiangVienId = pc.GiangVienId
                    JOIN NguoiDung nd ON nd.NguoiDungId = gv.NguoiDungId
                    JOIN LopHocPhan lhp ON lhp.LopHocPhanId = pc.LopHocPhanId
                    JOIN DanhMucHocKy hk ON hk.HocKyId = lhp.HocKyId
                    JOIN HocPhan hp ON hp.HocPhanId = lhp.HocPhanId ORDER BY lhp.MaLopHP", b, ApiDb.T()));
        }

        [PhamVi(Loai = "phancong", Tham = "id")]
        [HttpGet, Route("mot"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetMot()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT pc.PhanCongId, pc.GiangVienId, pc.LopHocPhanId, ISNULL(hp.GiangVienChuNhiemId, 0) as LaChuNhiemHocPhan " + // Note: CNHP lưu ở bảng HocPhan
                "FROM PhanCongGiangDay pc " +
                "JOIN LopHocPhan lhp ON lhp.LopHocPhanId = pc.LopHocPhanId " +
                "JOIN HocPhan hp ON hp.HocPhanId = lhp.HocPhanId " +
                "WHERE pc.PhanCongId = @id", b, ApiDb.T("id")));
        }

        [HttpPost, Route("them"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostThem(JObject body)
        {
            var b = body;
            if (!(LopTrongPhamVi(Id(b, "LopHocPhanId")) && GiangVienTrongPhamVi(Id(b, "GiangVienId")))) return NgoaiPhamVi();
            return Ok(ApiDb.Proc("sp_ThemPhanCong", b, ApiDb.T("GiangVienId", "LopHocPhanId", "LaChuNhiemHocPhan")));
        }

        [HttpPut, Route("sua"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PutSua(JObject body)
        {
            var b = body;
            if (!(PhanCongTrongPhamVi(Id(b, "PhanCongId")) && LopTrongPhamVi(Id(b, "LopHocPhanId")) && GiangVienTrongPhamVi(Id(b, "GiangVienId")))) return NgoaiPhamVi();
            return Ok(ApiDb.Proc("sp_SuaPhanCong", b, ApiDb.T("PhanCongId", "GiangVienId", "LopHocPhanId", "LaChuNhiemHocPhan")));
        }

        [HttpDelete, Route("xoa"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult DeleteXoa(JObject body)
        {
            var b = body;
            if (!PhanCongTrongPhamVi(Id(b, "PhanCongId"))) return NgoaiPhamVi();
            return Ok(ApiDb.Proc("sp_XoaPhanCong", b, ApiDb.T("PhanCongId")));
        }

        [PhamVi(Loai = "giangvien", Cot = "GiangVienId")]
        [HttpGet, Route("combo-giangvien"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboGiangvien()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT gv.GiangVienId, nd.HoTen FROM GiangVien gv JOIN NguoiDung nd ON nd.NguoiDungId=gv.NguoiDungId", b, ApiDb.T()));
        }

        [PhamVi(Loai = "lop", Cot = "LopHocPhanId")]
        [HttpGet, Route("combo-lop"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboLop()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT lhp.LopHocPhanId, lhp.MaLopHP + ' - ' + hp.TenMonHoc AS TenLop FROM LopHocPhan lhp JOIN HocPhan hp ON hp.HocPhanId=lhp.HocPhanId", b, ApiDb.T()));
        }

        [HttpGet, Route("cnhp/hocphan-theobomon"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetCnhpHocphanTheobomon()
        {
            var b = Query();
            return Ok(ApiDb.Proc("sp_TBM_DanhSachHocPhan_TheoBoMon", b, ApiDb.T("MaCTDT"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [PhamVi(Loai = "hocphan", Tham = "hpId")]
        [HttpGet, Route("cnhp/hienhanh"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetCnhpHienhanh()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                SELECT gv.GiangVienId, nd.HoTen AS TenCNHP, gv.BoMon, hp.NgayGanCNHP
                FROM HocPhan hp
                LEFT JOIN GiangVien gv ON hp.GiangVienChuNhiemId = gv.GiangVienId
                LEFT JOIN NguoiDung nd ON gv.NguoiDungId = nd.NguoiDungId
                WHERE hp.HocPhanId = @hpId", b, ApiDb.T("hpId")));
        }

        [HttpGet, Route("cnhp/giangvien-theobomon"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetCnhpGiangvienTheobomon()
        {
            var b = Query();
            return Ok(ApiDb.Proc("sp_TBM_DanhSachGiangVien_TheoBoMon", b, ApiDb.T(), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpPost, Route("cnhp/gan"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostCnhpGan(JObject body)
        {
            var b = body;
            if (!(HocPhanTrongPhamVi(Id(b, "HocPhanId")) && GiangVienTrongPhamVi(Id(b, "GiangVienId")))) return NgoaiPhamVi();
            return Ok(ApiDb.Proc("sp_GanChuNhiemHocPhan", b, ApiDb.T("HocPhanId", "GiangVienId"), new SqlParameter("@NguoiThucHien", NguoiDung.NguoiDungId)));
        }

        [HttpPost, Route("cnhp/bo"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostCnhpBo(JObject body)
        {
            var b = body;
            if (!HocPhanTrongPhamVi(Id(b, "HocPhanId"))) return NgoaiPhamVi();
            return Ok(ApiDb.Proc("sp_BoChuNhiemHocPhan", b, ApiDb.T("HocPhanId"), new SqlParameter("@NguoiThucHien", NguoiDung.NguoiDungId)));
        }

        [PhamVi(Loai = "giangvien", Cot = "GiangVienId")]
        [HttpGet, Route("edit/combo-giangvien"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetEditComboGiangvien()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT gv.GiangVienId, nd.HoTen + ' – ' + ISNULL(gv.BoMon, '') AS TenGV " +
                "FROM GiangVien gv JOIN NguoiDung nd ON nd.NguoiDungId = gv.NguoiDungId ORDER BY nd.HoTen", b, ApiDb.T()));
        }

        [PhamVi(Loai = "lop", Cot = "LopHocPhanId")]
        [HttpGet, Route("edit/combo-lop"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetEditComboLop()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT lhp.LopHocPhanId, lhp.MaLopHP + ' – ' + hp.TenMonHoc AS TenLop " +
                "FROM LopHocPhan lhp JOIN HocPhan hp ON hp.HocPhanId = lhp.HocPhanId ORDER BY lhp.MaLopHP", b, ApiDb.T()));
        }
    }
}
