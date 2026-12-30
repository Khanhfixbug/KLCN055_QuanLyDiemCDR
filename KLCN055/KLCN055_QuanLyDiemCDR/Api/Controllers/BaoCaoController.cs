using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/baocao")]
    public class BaoCaoController : ApiBaseController
    {
        [PhamVi(Loai = "lopma", Cot = "MaLopHP")]
        [HttpGet, Route("diem-clo"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetDiemClo()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"SELECT lhp.MaLopHP, hp.TenMonHoc, sv.MaSV, sv.HoLot, sv.Ten, c.MaCLO, k.DiemTrungBinhCLO
                        FROM KetQuaCLO k JOIN SinhVien sv ON sv.SinhVienId=k.SinhVienId JOIN CLO c ON c.CLOId=k.CLOId
                        JOIN LopHocPhan lhp ON lhp.LopHocPhanId=k.LopHocPhanId JOIN HocPhan hp ON hp.HocPhanId=lhp.HocPhanId", b, ApiDb.T()));
        }

        [PhamVi(Loai = "lopma", Cot = "MaLopHP")]
        [HttpGet, Route("gpa-cdr"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetGpaCdr()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"SELECT lhp.MaLopHP, hp.TenMonHoc, sv.MaSV, sv.HoLot, sv.Ten, g.GPATichLuy, g.KetQuaDatCDR
                        FROM KetQuaCDRHocPhan g JOIN SinhVien sv ON sv.SinhVienId=g.SinhVienId
                        JOIN LopHocPhan lhp ON lhp.LopHocPhanId=g.LopHocPhanId JOIN HocPhan hp ON hp.HocPhanId=lhp.HocPhanId", b, ApiDb.T()));
        }

        [PhamVi(Loai = "hocphanma", Cot = "MaHocPhan")]
        [HttpGet, Route("matran-ctdt"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetMatranCtdt()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT * FROM vw_MaTranCTDT", b, ApiDb.T()));
        }

        [PhamVi(Loai = "lop", Cot = "LopHocPhanId")]
        [HttpGet, Route("combo-lop"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboLop()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT l.LopHocPhanId, l.MaLopHP + ' - ' + hp.TenMonHoc AS Ten " +
                "FROM LopHocPhan l JOIN HocPhan hp ON hp.HocPhanId = l.HocPhanId ORDER BY l.MaLopHP", b, ApiDb.T()));
        }

        [PhamVi(Loai = "lop", Tham = "lop")]
        [HttpGet, Route("ketqua-lop"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetKetquaLop()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                    SELECT sv.MaSV, sv.HoLot, sv.Ten, c.MaCLO, kq.DiemTrungBinhCLO,
                           g.DiemGPATongKet, cd.KetQuaDatCDR
                    FROM KetQuaCLO kq
                    JOIN CLO c ON c.CLOId = kq.CLOId
                    JOIN SinhVien sv ON sv.SinhVienId = kq.SinhVienId
                    LEFT JOIN DiemGPA g ON g.SinhVienId = kq.SinhVienId AND g.LopHocPhanId = kq.LopHocPhanId
                    LEFT JOIN KetQuaCDRHocPhan cd ON cd.SinhVienId = kq.SinhVienId AND cd.LopHocPhanId = kq.LopHocPhanId
                    WHERE kq.LopHocPhanId = @lop
                    ORDER BY sv.MaSV, c.MaCLO", b, ApiDb.T("lop")));
        }

        [PhamVi(Loai = "lop", Tham = "lop")]
        [HttpGet, Route("thongke-clo"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetThongkeClo()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                    SELECT MaCLO, TongSV, SoSVDat, TyLeDat, KetLuan
                    FROM v_ThongKeCLO_LopHP
                    WHERE LopHocPhanId = @lop
                    ORDER BY MaCLO", b, ApiDb.T("lop")));
        }
    }
}
