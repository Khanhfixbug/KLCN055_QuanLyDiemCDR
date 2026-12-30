using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Bảng điểm chi tiết một lớp học phần cho form "Qui định điểm & Ký duyệt" (TBM/BCN xem trước khi duyệt, công bố).
    [RoutePrefix("api/duyetdiem-chitiet")]
    public class DuyetDiemChiTietController : ApiBaseController
    {
        // Mỗi sinh viên đăng ký lớp: điểm QT/CK/tổng kết, điểm chữ, kết luận học phần (QĐ 5396) và kết quả đạt CĐR
        [PhamVi(Loai = "lop", Tham = "l")]
        [HttpGet, Route("bangdiem"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetBangDiem()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                SELECT sv.MaSV, LTRIM(ISNULL(sv.HoLot, '') + ' ' + sv.Ten) AS HoTen, sv.Lop,
                       g.DiemQuaTrinh, g.DiemCuoiKy, g.DiemGPATongKet AS DiemTongKet,
                       CASE WHEN g.DiemGPATongKet IS NULL THEN '-'
                            WHEN g.DiemGPATongKet >= 8.5 THEN 'A'
                            WHEN g.DiemGPATongKet >= 7.0 THEN 'B'
                            WHEN g.DiemGPATongKet >= 5.5 THEN 'C'
                            WHEN g.DiemGPATongKet >= 4.0 THEN 'D'
                            ELSE 'F' END AS DiemChu,
                       ISNULL(dbo.ufn_KetLuanHocPhan(dk.LopHocPhanId, sv.SinhVienId), N'Chưa có điểm') AS KetQuaMon,
                       ISNULL(k.KetQuaDatCDR, N'') AS KetQuaCDR
                FROM DangKyHocPhan dk
                JOIN SinhVien sv ON sv.SinhVienId = dk.SinhVienId
                LEFT JOIN DiemGPA g ON g.SinhVienId = sv.SinhVienId AND g.LopHocPhanId = dk.LopHocPhanId
                LEFT JOIN KetQuaCDRHocPhan k ON k.SinhVienId = sv.SinhVienId AND k.LopHocPhanId = dk.LopHocPhanId
                WHERE dk.LopHocPhanId = @l
                ORDER BY sv.MaSV", b, ApiDb.T("l")));
        }

        // Thống kê đạt từng CLO của học phần trong lớp (CLO chưa có kết quả vẫn hiện, ghi "Chưa đánh giá")
        [PhamVi(Loai = "lop", Tham = "l")]
        [HttpGet, Route("thongke-clo"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetThongKeCLO()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                SELECT c.MaCLO, c.MoTa, c.NguongDatPhanTram,
                       ISNULL(kq.TongSV, 0) AS TongSV, ISNULL(kq.SoSVDat, 0) AS SoSVDat,
                       CAST(ROUND(ISNULL(kq.TyLeDat, 0), 1) AS DECIMAL(5,1)) AS TyLeDat, ISNULL(kq.KetLuan, N'Chưa đánh giá') AS KetLuan
                FROM LopHocPhan l
                JOIN CLO c ON c.HocPhanId = l.HocPhanId
                LEFT JOIN v_ThongKeCLO_LopHP kq ON kq.CLOId = c.CLOId AND kq.LopHocPhanId = l.LopHocPhanId
                WHERE l.LopHocPhanId = @l
                ORDER BY c.MaCLO", b, ApiDb.T("l")));
        }

        // Điểm từng bài kiểm tra của từng sinh viên: cộng điểm các tiêu chí, quy về thang 10
        [PhamVi(Loai = "lop", Tham = "l")]
        [HttpGet, Route("diem-thanhphan"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetDiemThanhPhan()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                SELECT sv.MaSV, LTRIM(ISNULL(sv.HoLot, '') + ' ' + sv.Ten) AS HoTen,
                       n.TenNhom AS Nhom, bkt.TenBaiKiemTra AS BaiKiemTra, bkt.TiLePhanTram AS TyLe,
                       SUM(d.DiemDat) AS Diem, SUM(t.DiemToiDa) AS DiemToiDa,
                       CAST(ROUND(SUM(d.DiemDat) / NULLIF(SUM(t.DiemToiDa), 0) * 10, 2) AS DECIMAL(5,2)) AS Diem10
                FROM BaiKiemTra bkt
                LEFT JOIN NhomDanhGia n ON n.NhomDanhGiaId = bkt.NhomDanhGiaId
                JOIN TieuChiChamDiem t ON t.BaiKiemTraId = bkt.BaiKiemTraId
                JOIN DiemThanhPhan d ON d.TieuChiId = t.TieuChiId
                JOIN SinhVien sv ON sv.SinhVienId = d.SinhVienId
                WHERE bkt.LopHocPhanId = @l
                GROUP BY sv.MaSV, sv.HoLot, sv.Ten, n.TenNhom, n.ThuTu, bkt.BaiKiemTraId, bkt.TenBaiKiemTra, bkt.TiLePhanTram, bkt.ThuTu
                ORDER BY sv.MaSV, n.ThuTu, bkt.ThuTu", b, ApiDb.T("l")));
        }
    }
}
