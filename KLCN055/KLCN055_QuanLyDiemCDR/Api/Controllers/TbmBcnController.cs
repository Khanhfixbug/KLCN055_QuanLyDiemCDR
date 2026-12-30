using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Security;
using KLCN055_QuanLyDiemCDR.Areas.BCN.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Data;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    /// <summary>
    /// Các chức năng TBM / BCN Khoa có trên web nhưng trước đây chưa có trên WinForms:
    /// hạn nhập điểm, duyệt / công bố điểm thi tập trung, kết quả PLO theo khóa, sinh viên dự kiến tốt nghiệp,
    /// yêu cầu sửa học phần (bảng YeCauPheDuyetHocPhan). Dùng lại đúng repository và thủ tục của web.
    /// </summary>
    [RoutePrefix("api/tbmbcn")]
    public class TbmBcnController : ApiBaseController
    {
        private int Nd { get { return NguoiDung.NguoiDungId; } }

        private static List<DataTable> Bang(DataSet ds) { return ds.Tables.Cast<DataTable>().ToList(); }

        private static DateTime? Ngay(JObject b, string ten)
        {
            var v = (string)b?[ten];
            DateTime d;
            if (string.IsNullOrWhiteSpace(v)) return null;
            if (DateTime.TryParse(v, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out d)) return d;
            throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException("Ngày hạn không hợp lệ.");
        }

        /* ---------- Hạn nhập điểm (TBM): cột LopHocPhan.HanNhapDiem + sp_TBM_*HanNhapDiem (script 11) ---------- */
        [HttpGet, Route("hannhapdiem/hocky"), ApiAuthorize(Roles = "Admin,TBM")]
        public IHttpActionResult HocKy() { return Ok(new HanNhapDiemRepository().LayDanhSachHocKy()); }

        [HttpGet, Route("hannhapdiem/lop"), ApiAuthorize(Roles = "Admin,TBM")]
        public IHttpActionResult LopHan(int? hocKyId = null) { return Ok(new HanNhapDiemRepository().LayDanhSachLop(Nd, hocKyId)); }

        [HttpPost, Route("hannhapdiem/dat"), ApiAuthorize(Roles = "Admin,TBM")]
        public IHttpActionResult DatHan(JObject b)
        {
            var lop = (int?)b?["LopHocPhanId"];
            if (!lop.HasValue) throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException("Thiếu lớp học phần.");
            new HanNhapDiemRepository().DatHan(Nd, lop.Value, Ngay(b, "Han"));
            return Ok(new { ok = true });
        }

        [HttpPost, Route("hannhapdiem/dathangloat"), ApiAuthorize(Roles = "Admin,TBM")]
        public IHttpActionResult DatHanHangLoat(JObject b)
        {
            var han = Ngay(b, "Han");
            if (!han.HasValue) throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException("Chọn ngày hạn nhập điểm.");
            var hk = (int?)b?["HocKyId"];
            if (!hk.HasValue) throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException("Chọn học kỳ.");
            int so = new HanNhapDiemRepository().DatHanHangLoat(Nd, hk.Value, han.Value, (bool?)b["GhiDe"] == true);
            return Ok(new { value = so });
        }

        /// <summary>Gửi ngay email nhắc hạn cho giảng viên các lớp của bộ môn (như nút trên web, gửi lại được nhiều lần).</summary>
        [HttpPost, Route("hannhapdiem/guiemail"), ApiAuthorize(Roles = "Admin,TBM")]
        public IHttpActionResult GuiEmailNhacHan()
        {
            var lopBoMon = new HashSet<int>(new HanNhapDiemRepository().LayDanhSachLop(Nd, null).Select(l => l.LopHocPhanId));
            bool coLoi;
            string tb = new KLCN055_QuanLyDiemCDR.Areas.GiangVien.Services.EmailNhacHanService().GuiNgayVaBaoKetQua(lopBoMon, out coLoi);
            return Ok(new { value = tb, coLoi });
        }


        /* ---------- Điểm thi tập trung: TBM duyệt (trạng thái từ 2), BCN công bố (từ 3) ---------- */
        [HttpGet, Route("dotthi"), ApiAuthorize(Roles = "Admin,TBM,BCNKhoa")]
        public IHttpActionResult DotThi()
        {
            int tu = string.Equals(NguoiDung.VaiTro, "BCNKhoa", StringComparison.OrdinalIgnoreCase) ? 3 : 2;
            return Ok(new DotThiRepository().DanhSach(Nd, tu));
        }

        [HttpGet, Route("dotthi/{id:int}/chitiet"), ApiAuthorize(Roles = "Admin,TBM,BCNKhoa")]
        public IHttpActionResult DotThiChiTiet(int id) { return Ok(Bang(new DotThiRepository().ChiTiet(id, Nd))); }

        [HttpGet, Route("dotthi/{id:int}/ketqua"), ApiAuthorize(Roles = "Admin,TBM,BCNKhoa")]
        public IHttpActionResult DotThiKetQua(int id) { return Ok(Bang(new DotThiRepository().KetQuaTongHop(id, Nd))); }

        [HttpPost, Route("dotthi/{id:int}/tbm-duyet"), ApiAuthorize(Roles = "Admin,TBM")]
        public IHttpActionResult TbmDuyet(int id, JObject b) { new DotThiRepository().TBMDuyet(id, Nd, (string)b?["GhiChu"]); return Ok(new { ok = true }); }

        [HttpPost, Route("dotthi/{id:int}/tbm-tuchoi"), ApiAuthorize(Roles = "Admin,TBM")]
        public IHttpActionResult TbmTuChoi(int id, JObject b) { new DotThiRepository().TBMTuChoi(id, Nd, (string)b?["LyDo"]); return Ok(new { ok = true }); }

        [HttpPost, Route("dotthi/{id:int}/bcn-congbo"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult BcnCongBo(int id, JObject b) { new DotThiRepository().BCNCongBo(id, Nd, (string)b?["GhiChu"]); return Ok(new { ok = true }); }

        [HttpPost, Route("dotthi/{id:int}/bcn-tuchoi"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult BcnTuChoi(int id, JObject b) { new DotThiRepository().BCNTuChoi(id, Nd, (string)b?["LyDo"]); return Ok(new { ok = true }); }

        /* ---------- Kết quả PLO theo khóa và dự kiến tốt nghiệp ---------- */
        [HttpGet, Route("plo/ctdt"), ApiAuthorize(Roles = "Admin,TBM,BCNKhoa")]
        public IHttpActionResult PloCtdt() { return Ok(new PLOBaoCaoRepository().LayDanhSachCTDT(Nd).Select(c => new { c.MaCTDT, c.TenCTDT })); }

        [HttpGet, Route("plo/khoa"), ApiAuthorize(Roles = "Admin,TBM,BCNKhoa")]
        public IHttpActionResult PloKhoa(string maCTDT) { return Ok(new PLOBaoCaoRepository().LayDanhSachKhoa(maCTDT).Select(k => new { MaKhoa = k })); }

        private void KiemTraCTDT(string maCTDT)
        {
            if (!new PLOBaoCaoRepository().LayDanhSachCTDT(Nd).Any(c => c.MaCTDT == maCTDT))
                throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException("Bạn không có quyền xem chương trình đào tạo này.");
        }

        /// <summary>Bảng điểm PLO từng sinh viên đã ghép cột (MSSV, Họ tên, Lớp, Khóa, PLO1..n).</summary>
        private static DataTable GhepBang(DataSet ds)
        {
            var dsMa = ds.Tables[0].AsEnumerable().Select(r => DbHelper.S(r["MaPLO"])).ToList();
            var t = new DataTable();
            foreach (var c in new[] { "MSSV", "Họ tên", "Lớp", "Khóa" }) t.Columns.Add(c);
            foreach (var m in dsMa) t.Columns.Add(m, typeof(decimal));
            t.Columns.Add("PLO chưa đạt");
            foreach (var sv in PLOBaoCaoRepository.GhepCotTheoPLO(ds.Tables[1], dsMa))
            {
                var r = t.NewRow();
                r[0] = sv.MaSV; r[1] = sv.HoTen; r[2] = sv.Lop; r[3] = sv.MaKhoa;
                foreach (var m in dsMa) { decimal? d; sv.Diem.TryGetValue(m, out d); r[m] = d.HasValue ? (object)d.Value : DBNull.Value; }
                r["PLO chưa đạt"] = string.Join(", ", sv.Dat.Where(x => !x.Value).Select(x => x.Key));
                t.Rows.Add(r);
            }
            return t;
        }

        /// <summary>[0] thống kê từng PLO, [1] bảng điểm PLO sinh viên đã ghép cột, [2] sĩ số.</summary>
        [HttpGet, Route("plo/baocao"), ApiAuthorize(Roles = "Admin,TBM,BCNKhoa")]
        public IHttpActionResult PloBaoCao(string maCTDT, string maKhoa = null)
        {
            KiemTraCTDT(maCTDT);
            var ds = new PLOBaoCaoRepository().LayBaoCao(maCTDT, maKhoa);
            return Ok(new List<DataTable> { ds.Tables[0], GhepBang(ds), ds.Tables[2] });
        }

        /// <summary>[0] sinh viên đủ điều kiện (đã ghép cột PLO), [1] sĩ số khóa và số đủ điều kiện.</summary>
        [HttpGet, Route("totnghiep"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult TotNghiep(string maCTDT, string maKhoa = null)
        {
            KiemTraCTDT(maCTDT);
            var ds = new TotNghiepRepository().LayDanhSach(maCTDT, maKhoa);
            return Ok(new List<DataTable> { GhepBang(ds), ds.Tables[2] });
        }

        /* ---------- Yêu cầu sửa học phần TBM gửi từ web (BCN Khoa duyệt) ---------- */
        /// <summary>BCN/Admin: yêu cầu thuộc khoa mình; TBM: yêu cầu của bộ môn mình (chỉ xem, giống trang web TBM/HocPhan).</summary>
        private System.Collections.Generic.List<KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs.YeCauDto> DsYeCau(bool chiChoDuyet)
        {
            return string.Equals(NguoiDung.VaiTro, "TBM", StringComparison.OrdinalIgnoreCase)
                ? new KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories.HocPhanRepository().LayYeCauCuaToi(Nd)
                      .Where(y => !chiChoDuyet || y.TrangThai == "ChoPheDuyet").ToList()
                : new BCNRepository().LayYeCauChoDuyet(Nd, chiChoDuyet);
        }

        [HttpGet, Route("yecau"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult YeCau(string trangThai = null)
        {
            bool choDuyet = string.IsNullOrEmpty(trangThai) || trangThai == "ChoDuyet" || trangThai == "ChoPheDuyet";
            var ds = DsYeCau(choDuyet)
                .Where(y => choDuyet || trangThai == "TatCa" || y.TrangThai == trangThai);
            return Ok(ds.Select(y => new
            {
                y.YeCauId, y.MaHocPhan, y.TenMonHoc, y.TenBoMon, y.NguoiYeCau, y.MoTaYeCau, y.TrangThai,
                y.NgayTao, y.NguoiXuLy, y.LyDoTuChoi, y.NgayXuLy, y.HocPhanId, y.JsonDeXuat, y.JsonMaTranPLO
            }));
        }

        /// <summary>[0] học phần hiện tại, [1] ma trận PLO hiện tại (MaPLO, KyHieu) của học phần trong yêu cầu.</summary>
        [HttpGet, Route("yecau/{id:int}/hientai"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult YeCauHienTai(int id)
        {
            var y = DsYeCau(false).FirstOrDefault(x => x.YeCauId == id);
            if (y == null) throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException("Không tìm thấy yêu cầu hoặc yêu cầu không thuộc khoa của bạn.");
            var hp = new SqlParameter("@hp", y.HocPhanId);
            var hienTai = DbHelper.Sql(@"SELECT hp.MaHocPhan, hp.TenMonHoc, hp.MaTuQuan, hp.KhoiKienThuc, hp.SoTinChi, hp.SoTinChiLyThuyet,
                                         hp.SoTinChiThucHanh, hp.LoaiHP, hp.LaHocPhanCotLoi, c.MaCTDT
                                  FROM HocPhan hp JOIN ChuongTrinhDaoTao c ON c.CTDTId = hp.CTDTId WHERE hp.HocPhanId = @hp", hp);
            var maTran = DbHelper.Sql(@"SELECT p.MaPLO, m.KyHieu
                                  FROM PLO p JOIN HocPhan hp ON hp.CTDTId = p.CTDTId
                                  LEFT JOIN MaTran_HocPhan_PLO m ON m.PLOId = p.PLOId AND m.HocPhanId = hp.HocPhanId
                                  WHERE hp.HocPhanId = @hp ORDER BY p.ThuTu, p.MaPLO", new SqlParameter("@hp", y.HocPhanId));
            return Ok(new List<DataTable> { hienTai, maTran });
        }

        [HttpPost, Route("yecau/{id:int}/duyet"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult YeCauDuyet(int id) { new BCNRepository().PheDuyet(id, Nd, null); return Ok(new { ok = true }); }

        [HttpPost, Route("yecau/{id:int}/tuchoi"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult YeCauTuChoi(int id, JObject b) { new BCNRepository().TuChoi(id, Nd, (string)b?["LyDo"]); return Ok(new { ok = true }); }
    }
}
