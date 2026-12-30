using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/giangvien")]
    public class GiangVienController : ApiBaseController
    {
        [HttpGet, Route("bomon-cuatoi"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetBomonCuatoi()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                        SELECT BoMonId
                        FROM GiangVien
                        WHERE NguoiDungId = @NguoiDungId
                        ", b, ApiDb.T(), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpGet, Route("tenbomon-cuatoi"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetTenbomonCuatoi()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                        SELECT bm.TenBoMon
                        FROM GiangVien gv
                        INNER JOIN BoMon bm
                            ON bm.BoMonId = gv.BoMonId
                        WHERE gv.NguoiDungId = @NguoiDungId
                        ", b, ApiDb.T(), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [PhamVi(Loai = "bomon", Cot = "BoMonId")]
        [HttpGet, Route("bomon-theoten"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetBomonTheoten()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                    SELECT TOP 1
                        BoMonId
                    FROM BoMon
                    WHERE MaBoMon = @GiaTri
                       OR TenBoMon = @GiaTri
                    ", b, ApiDb.T("GiaTri")));
        }

        [PhamVi(Loai = "giangvien", Cot = "GiangVienId")]
        [HttpGet, Route("danhsach"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetDanhsach()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                    SELECT
                        gv.GiangVienId,

                        gv.NguoiDungId,

                        nd.TaiKhoan,

                        nd.HoTen,

                        nd.Email,

                        gv.BoMonId,

                        bm.MaBoMon,

                        bm.TenBoMon AS BoMon,

                        vt.TenVaiTro

                    FROM GiangVien gv

                    INNER JOIN NguoiDung nd
                        ON nd.NguoiDungId = gv.NguoiDungId

                    INNER JOIN VaiTro vt
                        ON vt.VaiTroId = nd.VaiTroId

                    LEFT JOIN BoMon bm
                        ON bm.BoMonId = gv.BoMonId

                    WHERE
                        (
                            @VaiTro IN ('Admin', 'BCNKhoa')
                            OR gv.BoMonId = @BoMonId
                        )

                    ORDER BY
                        bm.TenBoMon,
                        nd.HoTen;
                ", b, ApiDb.T(), new SqlParameter("@VaiTro", NguoiDung.VaiTro), new SqlParameter("@BoMonId", BoMonCuaToi())));
        }

        [HttpPost, Route("them"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostThem(JObject body)
        {
            var b = body;
            if (!LaAdminOrTrong(BoMonChoGhi(b))) return NgoaiPhamVi();
            ApiDb.Bang(@"
                    BEGIN TRY

                        BEGIN TRANSACTION;

                        DECLARE @nd INT;
                        DECLARE @TenBoMon NVARCHAR(200);

                        SELECT
                            @TenBoMon = TenBoMon
                        FROM BoMon
                        WHERE BoMonId = @BoMonId;

                        INSERT INTO NguoiDung
                        (
                            TaiKhoan,
                            MatKhauHash,
                            HoTen,
                            Email,
                            VaiTroId,
                            KhoaId
                        )
                        VALUES
                        (
                            @tk,
                            @hash,
                            @hoten,
                            @email,
                            (
                                SELECT VaiTroId
                                FROM VaiTro
                                WHERE TenVaiTro = 'GiangVien'
                            ),
                            @khoaId
                        );

                        SET @nd = SCOPE_IDENTITY();

                        INSERT INTO GiangVien
                        (
                            NguoiDungId,
                            BoMonId,
                            BoMon
                        )
                        VALUES
                        (
                            @nd,
                            @BoMonId,
                            @TenBoMon
                        );

                        COMMIT TRANSACTION;

                    END TRY

                    BEGIN CATCH

                        IF @@TRANCOUNT > 0
                            ROLLBACK TRANSACTION;

                        THROW;

                    END CATCH;
                    ", b, ApiDb.T("tk", "hoten", "email"), new SqlParameter("@hash", "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92"), new SqlParameter("@khoaId", KhoaGiaTri(b)), new SqlParameter("@BoMonId", BoMonChoGhi(b)));
            return Ok(new { ok = true });
        }

        [HttpPut, Route("sua"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PutSua(JObject body)
        {
            var b = body;
            if (!LaAdminOrTrong(BoMonChoGhi(b))) return NgoaiPhamVi();
            if (!GiangVienThuocBoMonToi(b)) return Loi(System.Net.HttpStatusCode.Forbidden, "Giảng viên này không thuộc bộ môn của bạn.");
            ApiDb.Bang(@"
                    BEGIN TRY

                        BEGIN TRANSACTION;

                        DECLARE @TenBoMon NVARCHAR(200);

                        SELECT
                            @TenBoMon = TenBoMon
                        FROM BoMon
                        WHERE BoMonId = @BoMonId;

                        UPDATE NguoiDung
                        SET
                            HoTen = @hoten,
                            Email = @email
                        WHERE NguoiDungId =
                        (
                            SELECT NguoiDungId
                            FROM GiangVien
                            WHERE GiangVienId = @id
                        );

                        UPDATE GiangVien
                        SET
                            BoMonId = @BoMonId,
                            BoMon = @TenBoMon
                        WHERE GiangVienId = @id;

                        COMMIT TRANSACTION;

                    END TRY

                    BEGIN CATCH

                        IF @@TRANCOUNT > 0
                            ROLLBACK TRANSACTION;

                        THROW;

                    END CATCH;
                    ", b, ApiDb.T("hoten", "email", "id"), new SqlParameter("@BoMonId", BoMonChoGhi(b)));
            return Ok(new { ok = true });
        }

        [HttpDelete, Route("xoa"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult DeleteXoa(JObject body)
        {
            var b = body;
            if (!GiangVienThuocBoMonToi(b)) return Loi(System.Net.HttpStatusCode.Forbidden, "Giảng viên này không thuộc bộ môn của bạn.");
            ApiDb.Bang(@"
                    BEGIN TRY

                        BEGIN TRANSACTION;

                        DECLARE @nd INT;

                        SELECT
                            @nd = NguoiDungId
                        FROM GiangVien
                        WHERE GiangVienId = @id;

                        /*
                         * Không cho xóa nếu GV đang là CNHP.
                         */

                        IF EXISTS
                        (
                            SELECT 1
                            FROM HocPhan
                            WHERE GiangVienChuNhiemId = @id
                        )
                        BEGIN
                            THROW 51001,
                                  N'Không thể xóa: giảng viên đang là Chủ nhiệm học phần (CNHP).',
                                  1;
                        END;

                        /*
                         * Xóa phân công nếu có.
                         */

                        DELETE FROM PhanCongGiangDay
                        WHERE GiangVienId = @id;

                        /*
                         * Xóa Giảng viên.
                         */

                        DELETE FROM GiangVien
                        WHERE GiangVienId = @id;

                        /*
                         * Xóa tài khoản.
                         */

                        DELETE FROM NguoiDung
                        WHERE NguoiDungId = @nd;

                        COMMIT TRANSACTION;

                    END TRY

                    BEGIN CATCH

                        IF @@TRANCOUNT > 0
                            ROLLBACK TRANSACTION;

                        THROW;

                    END CATCH;
                    ", b, ApiDb.T("id"));
            return Ok(new { ok = true });
        }
    }
}
