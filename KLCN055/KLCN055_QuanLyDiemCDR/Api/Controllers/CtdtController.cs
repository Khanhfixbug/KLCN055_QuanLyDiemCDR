using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Repositories;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    /// <summary>Chương trình đào tạo + ma trận học phần – PLO (frmChuongTrinh, frmDanhSachHocPhanCTDT, frmMaTranCTDT). Ghi CTĐT: Admin, BCNKhoa.</summary>
    [RoutePrefix("api/ctdt")]
    public class CtdtController : ApiBaseController
    {
        private const string Doc = "Admin,BCNKhoa,TBM";
        private const string Ghi = "Admin,BCNKhoa";

        private static int? KhoaTu(JObject b)
        {
            JToken v;
            return b != null && b.TryGetValue("khoaId", StringComparison.OrdinalIgnoreCase, out v) && v.Type == JTokenType.Integer ? (int?)(int)v : null;
        }

        // ---- danh sách / thông tin ----
        [HttpGet, Route(""), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult DanhSach(int? khoaId = null)
        {
            var k = KhoaHieuLuc(khoaId);
            return Ok(DbHelper.Sql(@"SELECT c.CTDTId, c.MaCTDT, c.TenCTDT, c.KhoaApDung, c.NamBanHanh, k.TenKhoa AS KhoaQuanLy,
                       c.DaKhoa
                       FROM ChuongTrinhDaoTao c
                       LEFT JOIN Khoa k ON k.KhoaId = c.KhoaQuanLyCTDTId
                       WHERE (@k IS NULL OR c.KhoaQuanLyCTDTId = @k)
                       ORDER BY c.MaCTDT", new SqlParameter("@k", k.HasValue ? (object)k.Value : DBNull.Value)));
        }

        [PhamVi(Loai = "ctdt", Cot = "CTDTId")]
        [HttpGet, Route("combo"), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult Combo()
        {
            return Ok(DbHelper.Sql("SELECT CTDTId, TenCTDT FROM ChuongTrinhDaoTao ORDER BY MaCTDT"));
        }

        [PhamVi(Loai = "ctdtma", Tham = "ma")]
        [HttpGet, Route("{ma}/thongtin"), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult ThongTin(string ma)
        {
            return Ok(DbHelper.Sql(
                "SELECT c.MaCTDT, c.TenCTDT, c.KhoaApDung, c.NamBanHanh, k.TenKhoa " +
                "FROM ChuongTrinhDaoTao c LEFT JOIN Khoa k ON c.KhoaQuanLyCTDTId = k.KhoaId " +
                "WHERE c.MaCTDT = @m", new SqlParameter("@m", ma)));
        }

        [PhamVi(Loai = "ctdt", Tham = "id")]
        [HttpGet, Route("{id:int}/hocphan"), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult HocPhanCuaCtdt(int id, int? khoaId = null)
        {
            var k = KhoaHieuLuc(khoaId);
            return Ok(DbHelper.Sql(@"
                    SELECT hp.HocPhanId, hp.ThuTu, hp.MaHocPhan, hp.MaTuQuan, hp.TenMonHoc,
                           hp.KhoiKienThuc, hp.LoaiHP, hp.SoTinChi,
                           hp.SoTinChiLyThuyet, hp.SoTinChiThucHanh, hp.LaHocPhanCotLoi,
                           ISNULL(bm.TenBoMon, N'(Chưa gán bộ môn)') AS BoMon,
                           ISNULL(nd.HoTen, N'- chưa gán -')         AS CNHP
                    FROM HocPhan hp
                    JOIN ChuongTrinhDaoTao c ON c.CTDTId = hp.CTDTId
                    LEFT JOIN BoMon bm    ON bm.BoMonId = hp.BoMonId
                    LEFT JOIN GiangVien gv ON gv.GiangVienId = hp.GiangVienChuNhiemId
                    LEFT JOIN NguoiDung nd ON nd.NguoiDungId = gv.NguoiDungId
                    WHERE hp.CTDTId = @ct
                      AND (@k IS NULL OR c.KhoaQuanLyCTDTId = @k)
                    ORDER BY bm.TenBoMon, hp.ThuTu",
                new SqlParameter("@ct", id), new SqlParameter("@k", k.HasValue ? (object)k.Value : DBNull.Value)));
        }

        // ---- thêm / sửa / xóa (thủ tục kiểm tra quyền theo @NguoiDungId lấy từ token) ----
        [HttpPost, Route(""), ApiAuthorize(Roles = Ghi)]
        public IHttpActionResult Them(JObject b)
        {
            var k = KhoaHieuLuc(KhoaTu(b));
            if (!k.HasValue) return Loi(HttpStatusCode.BadRequest, "Chưa chọn khoa quản lý. Đăng nhập lại và chọn khoa.");
            var ma = DbHelper.Sql("SELECT MaKhoa FROM Khoa WHERE KhoaId=@k", new SqlParameter("@k", k.Value));
            if (ma.Rows.Count == 0) return Loi(HttpStatusCode.BadRequest, "Không tìm thấy mã khoa.");
            ApiDb.Proc("sp_BCN_ThemCTDT", b, ApiDb.T("MaCTDT", "TenCTDT", "KhoaApDung", "NamBanHanh"),
                new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId),
                new SqlParameter("@MaKhoaQuanLy", ma.Rows[0]["MaKhoa"]),
                new SqlParameter("@SoPLO", 9));
            return Ok(new { ok = true });
        }

        [HttpPut, Route("{id:int}"), ApiAuthorize(Roles = Ghi)]
        public IHttpActionResult Sua(int id, JObject b)
        {
            var k = KhoaHieuLuc(KhoaTu(b));
            if (DaKhoaTheoId(id)) return Loi(HttpStatusCode.BadRequest, MsgKhoa);
            // Tài khoản thuộc khoa chỉ được sửa CTĐT do khoa mình quản lý (Admin: mọi khoa).
            if (!string.Equals(NguoiDung.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                var so = DbHelper.Sql("SELECT COUNT(*) AS N FROM ChuongTrinhDaoTao WHERE CTDTId=@id AND KhoaQuanLyCTDTId=@k",
                    new SqlParameter("@id", id), new SqlParameter("@k", k.HasValue ? (object)k.Value : DBNull.Value));
                if (Convert.ToInt32(so.Rows[0]["N"]) == 0) return Loi(HttpStatusCode.Forbidden, "CTĐT này không thuộc khoa của bạn.");
            }
            ApiDb.Bang(@"UPDATE ChuongTrinhDaoTao
                    SET MaCTDT=@ma, TenCTDT=@ten, KhoaApDung=@kad, NamBanHanh=@nam, KhoaQuanLyCTDTId=@kql
                    WHERE CTDTId=@id", b, ApiDb.T("ma", "ten", "kad", "nam"),
                new SqlParameter("@kql", k.HasValue ? (object)k.Value : DBNull.Value), new SqlParameter("@id", id));
            return Ok(new { ok = true });
        }

        [HttpDelete, Route("{ma}"), ApiAuthorize(Roles = Ghi)]
        public IHttpActionResult Xoa(string ma)
        {
            if (!CtdtTheoMaTrongPhamVi(ma)) return NgoaiPhamVi();
            if (DaKhoaTheoMa(ma)) return Loi(HttpStatusCode.BadRequest, MsgKhoa);
            DbHelper.Proc("sp_BCN_XoaCTDT", new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId), new SqlParameter("@MaCTDT", ma));
            return Ok(new { ok = true });
        }

        [HttpPut, Route("{ma}/khoa"), ApiAuthorize(Roles = "BCNKhoa")]
        public IHttpActionResult Khoa(string ma)
        {
            if (!CtdtTheoMaTrongPhamVi(ma)) return NgoaiPhamVi();
            DbHelper.Proc("sp_BCN_KhoaMoCTDT", new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId), new SqlParameter("@MaCTDT", ma), new SqlParameter("@Khoa", true));
            return Ok(new { ok = true });
        }

        /// <summary>Mở khóa CTĐT (như nút "Mở khóa" trên web BCN/CTDT).</summary>
        [HttpPut, Route("{ma}/mokhoa"), ApiAuthorize(Roles = "BCNKhoa")]
        public IHttpActionResult MoKhoa(string ma)
        {
            if (!CtdtTheoMaTrongPhamVi(ma)) return NgoaiPhamVi();
            DbHelper.Proc("sp_BCN_KhoaMoCTDT", new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId), new SqlParameter("@MaCTDT", ma), new SqlParameter("@Khoa", false));
            return Ok(new { ok = true });
        }
        // ---- ma trận học phần – PLO ----
        [PhamVi(Loai = "ctdt", Tham = "id")]
        [HttpGet, Route("{id:int}/plo"), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult Plo(int id)
        {
            return Ok(DbHelper.Sql("SELECT PLOId, MaPLO FROM PLO WHERE CTDTId=@c ORDER BY MaPLO", new SqlParameter("@c", id)));
        }

        [PhamVi(Loai = "ctdt", Tham = "id")]
        [HttpGet, Route("{id:int}/matran"), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult MaTran(int id)
        {
            return Ok(DbHelper.Sql(@"
                SELECT v.HocPhanId, v.STT, v.MaHocPhan, v.MaTuQuan, v.TenMonHoc, v.KhoiKienThuc,
                       v.SoTinChi, v.LoaiHP,
                       ISNULL(v.PLO1,'') AS PLO1, ISNULL(v.PLO2,'') AS PLO2, ISNULL(v.PLO3,'') AS PLO3,
                       ISNULL(v.PLO4,'') AS PLO4, ISNULL(v.PLO5,'') AS PLO5, ISNULL(v.PLO6,'') AS PLO6,
                       ISNULL(v.PLO7,'') AS PLO7, ISNULL(v.PLO8,'') AS PLO8, ISNULL(v.PLO9,'') AS PLO9
                FROM vw_MaTranCTDT v
                WHERE v.CTDTId = @c   -- lọc theo HocPhanId/CTDTId của view: cùng MaHocPhan có ở nhiều CTĐT, JOIN theo mã sẽ nhân dòng
                ORDER BY v.STT, v.MaHocPhan", new SqlParameter("@c", id)));
        }

        /// <summary>Đặt ký hiệu một ô ma trận: ký hiệu rỗng thì xóa ô.</summary>
        [HttpPut, Route("matran/o"), ApiAuthorize(Roles = Ghi)]   // TBM chỉ xem ma trận, sửa phải qua BCN Khoa
        public IHttpActionResult DatO(JObject b)
        {
            if (!HocPhanTrongPhamVi(Id(b, "hp")) || !HocPhanVaPloCungCtdt(Id(b, "hp"), Id(b, "p"))) return NgoaiPhamVi();
            if (DaKhoaTheoHocPhan(Id(b, "hp"))) return Loi(HttpStatusCode.BadRequest, MsgKhoa);

            var kh = b == null || b["kh"] == null || b["kh"].Type == JTokenType.Null ? "" : (string)b["kh"];
            if (kh == "")
                ApiDb.Bang("DELETE FROM MaTran_HocPhan_PLO WHERE HocPhanId=@hp AND PLOId=@p", b, ApiDb.T("hp", "p"));
            else
                ApiDb.Bang(@"
                        IF EXISTS (SELECT 1 FROM MaTran_HocPhan_PLO WHERE HocPhanId=@hp AND PLOId=@p)
                            UPDATE MaTran_HocPhan_PLO SET KyHieu=@kh WHERE HocPhanId=@hp AND PLOId=@p;
                        ELSE
                            INSERT INTO MaTran_HocPhan_PLO (HocPhanId, PLOId, KyHieu) VALUES (@hp,@p,@kh);", b, ApiDb.T("hp", "p", "kh"));
            return Ok(new { ok = true });
        }

        // ---- import file trường (CSV/TXT): đọc dòng ở client, chạy trong một giao dịch ở server ----
        [HttpPost, Route("import"), ApiAuthorize(Roles = Ghi)]
        public IHttpActionResult Import(JObject b)
        {
            var k = KhoaHieuLuc(KhoaTu(b));
            if (!k.HasValue) return Loi(HttpStatusCode.BadRequest, "Chưa chọn khoa quản lý. Đăng nhập lại và chọn khoa.");
            var dong = b == null || b["dong"] == null ? new JArray() : (JArray)b["dong"];
            int soCT = 0, soHP = 0;
            using (var conn = new SqlConnection(DbHelper.ConnStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var raw in dong)
                        {
                            var line = ((string)raw ?? "").Trim();
                            if (line.Length == 0 || line.StartsWith("#")) continue;
                            var p = line.Split('|');
                            if (p.Length < 2) continue;
                            string loai = p[0].Trim().ToUpper();
                            if (loai == "CTDT")
                            {
                                if (p.Length < 5) throw new BusinessException("Dòng CTĐT thiếu cột: " + line);
                                Chay(conn, tran, @"
                                    IF NOT EXISTS (SELECT 1 FROM ChuongTrinhDaoTao WHERE MaCTDT=@ma)
                                    INSERT INTO ChuongTrinhDaoTao (MaCTDT, TenCTDT, KhoaApDung, NamBanHanh, KhoaQuanLyCTDTId)
                                    VALUES (@ma, @ten, @kad, @nam, @kql);
                                    IF NOT EXISTS (SELECT 1 FROM PLO WHERE CTDTId=(SELECT CTDTId FROM ChuongTrinhDaoTao WHERE MaCTDT=@ma))
                                    BEGIN
                                        DECLARE @c INT = (SELECT CTDTId FROM ChuongTrinhDaoTao WHERE MaCTDT=@ma);
                                        ;WITH s AS (SELECT 1 n UNION ALL SELECT n+1 FROM s WHERE n<9)
                                        INSERT INTO PLO (CTDTId, MaPLO) SELECT @c, 'PLO'+CAST(n AS VARCHAR(3)) FROM s;
                                    END",
                                    P("@ma", p[1].Trim()), P("@ten", p[2].Trim()), P("@kad", p[3].Trim()),
                                    P("@nam", Nguyen(p[4], line)), P("@kql", k.Value));
                                soCT++;
                            }
                            else if (loai == "HP")
                            {
                                if (p.Length < 10) throw new BusinessException("Dòng HP thiếu cột: " + line);
                                if (DaKhoaTheoMa(p[1].Trim()))
                                    throw new BusinessException("CTĐT '" + p[1].Trim() + "' đã bị khóa, không thể import thêm học phần.");
                                if (!string.Equals(NguoiDung.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase))
                                {
                                    using (var kt = new SqlCommand("SELECT COUNT(*) FROM ChuongTrinhDaoTao WHERE MaCTDT=@c AND KhoaQuanLyCTDTId=@k", conn, tran))
                                    {
                                        kt.Parameters.AddWithValue("@c", p[1].Trim());
                                        kt.Parameters.AddWithValue("@k", k.Value);
                                        if (Convert.ToInt32(kt.ExecuteScalar()) == 0)
                                            throw new BusinessException("CTĐT '" + p[1].Trim() + "' không thuộc khoa của bạn: " + line);
                                    }
                                }
                                int? lt = p.Length > 11 && int.TryParse(p[11].Trim(), out int v1) ? v1 : (int?)null;
                                int? th = p.Length > 12 && int.TryParse(p[12].Trim(), out int v2) ? v2 : (int?)null;
                                // Mã học phần chỉ duy nhất trong một CTĐT: cùng môn được có ở nhiều CTĐT, chỉ bỏ qua khi đã có trong CTĐT này
                                Chay(conn, tran, @"
                                    IF NOT EXISTS (SELECT 1 FROM HocPhan hp JOIN ChuongTrinhDaoTao c ON c.CTDTId=hp.CTDTId WHERE hp.MaHocPhan=@ma AND c.MaCTDT=@ctdt)
                                    INSERT INTO HocPhan (CTDTId, ThuTu, MaHocPhan, MaTuQuan, TenMonHoc, KhoiKienThuc,
                                                         SoTinChi, LoaiHP, LaHocPhanCotLoi, BoMonId, KhoaQuanLyMonHocId,
                                                         SoTinChiLyThuyet, SoTinChiThucHanh)
                                    SELECT c.CTDTId, @tt, @ma, @mt, @ten, @khoi, @tc, @loaiHP, @cl,
                                           (SELECT BoMonId FROM BoMon WHERE MaBoMon=@bm), c.KhoaQuanLyCTDTId,
                                           ISNULL(@lt, @tc - ISNULL(@th, 0)), ISNULL(@th, @tc - ISNULL(@lt, @tc))
                                    FROM ChuongTrinhDaoTao c WHERE c.MaCTDT=@ctdt",
                                    P("@ctdt", p[1].Trim()), P("@tt", Nguyen(p[2], line)),
                                    P("@ma", p[3].Trim()), P("@mt", p[4].Trim()), P("@ten", p[5].Trim()),
                                    P("@khoi", p[6].Trim()), P("@tc", Nguyen(p[7], line)),
                                    P("@loaiHP", p[8].Trim()), P("@cl", p[9].Trim() == "1"),
                                    P("@bm", p.Length > 10 ? p[10].Trim() : ""), P("@lt", lt), P("@th", th));

                                if (p.Length > 13 && !string.IsNullOrWhiteSpace(p[13]))
                                    foreach (var pair in p[13].Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                                    {
                                        var kv = pair.Split(':');
                                        if (kv.Length != 2) continue;
                                        Chay(conn, tran, @"
                                            INSERT INTO MaTran_HocPhan_PLO (HocPhanId, PLOId, KyHieu)
                                            SELECT hp.HocPhanId, plo.PLOId, @kh
                                            FROM HocPhan hp, PLO plo
                                            WHERE hp.MaHocPhan=@ma AND plo.MaPLO=@plo AND plo.CTDTId=hp.CTDTId
                                              AND hp.CTDTId=(SELECT CTDTId FROM ChuongTrinhDaoTao WHERE MaCTDT=@ctdt)
                                              AND NOT EXISTS (SELECT 1 FROM MaTran_HocPhan_PLO m WHERE m.HocPhanId=hp.HocPhanId AND m.PLOId=plo.PLOId)",
                                            P("@ma", p[3].Trim()), P("@plo", kv[0].Trim()), P("@kh", kv[1].Trim()), P("@ctdt", p[1].Trim()));
                                    }
                                soHP++;
                            }
                        }
                        tran.Commit();
                    }
                    catch { tran.Rollback(); throw; }
                }
            }
            return Ok(new { soCTDT = soCT, soHocPhan = soHP });
        }
        private static bool DaKhoaTheoId(int ctdtId)
        {
            var t = DbHelper.Sql("SELECT DaKhoa FROM ChuongTrinhDaoTao WHERE CTDTId=@i", new SqlParameter("@i", ctdtId));
            return t.Rows.Count > 0 && Convert.ToBoolean(t.Rows[0][0]);
        }
        private static bool DaKhoaTheoMa(string ma)
        {
            var t = DbHelper.Sql("SELECT DaKhoa FROM ChuongTrinhDaoTao WHERE MaCTDT=@m", new SqlParameter("@m", ma));
            return t.Rows.Count > 0 && Convert.ToBoolean(t.Rows[0][0]);
        }
        private static bool DaKhoaTheoHocPhan(object hpId)
        {
            var t = DbHelper.Sql("SELECT c.DaKhoa FROM HocPhan h JOIN ChuongTrinhDaoTao c ON c.CTDTId=h.CTDTId WHERE h.HocPhanId=@h",
                new SqlParameter("@h", Convert.ToInt32(hpId)));
            return t.Rows.Count > 0 && Convert.ToBoolean(t.Rows[0][0]);
        }
        private const string MsgKhoa = "CTĐT đã bị khóa, không thể thêm, sửa hoặc xóa.";
        private static int Nguyen(string s, string dong)
        {
            int v;
            if (!int.TryParse((s ?? "").Trim(), out v)) throw new BusinessException("Giá trị số không hợp lệ ở dòng: " + dong);
            return v;
        }

        private static SqlParameter P(string ten, object giaTri) { return new SqlParameter(ten, giaTri ?? DBNull.Value); }

        private static void Chay(SqlConnection c, SqlTransaction t, string sql, params SqlParameter[] ps)
        {
            using (var cmd = new SqlCommand(sql, c, t))
            {
                cmd.Parameters.AddRange(ps);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
