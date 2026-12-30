using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Services
{
    public interface IDeCuongService
    {
        DeCuongDTO LayTheoHocPhan(int hocPhanId);
        void Luu(DeCuongDTO dto, int nguoiDungId);
        void GuiDuyet(int deCuongId, int nguoiDungId, string ghiChu = null);
        void MoLaiChinhSua(int deCuongId, int nguoiDungId);
        List<LichSuDuyetDeCuongDTO> LayLichSuDuyet(int deCuongId);
        int LayHocPhanIdTheoDeCuong(int deCuongId);

        int LuuKhung(DeCuongDTO dto, int nguoiDungId);
        List<CLODTO> LuuCLO(int hocPhanId, List<CLODTO> list, int nguoiDungId);
        void LuuChuong(int hocPhanId, List<ChuongDTO> list, int nguoiDungId);
        void LuuPhuongPhap(int hocPhanId, List<PhuongPhapDTO> list, int nguoiDungId);
        void LuuTaiLieu(int hocPhanId, List<TaiLieuDTO> list, int nguoiDungId);
        DeCuongXuatDTO LayDuLieuXuatDeCuong(int deCuongId, int nguoiDungId);
        List<GiangVienGanDeCuongDTO> LayGiangVienCoTheGan(int hocPhanId);
        void GanGiangVienVaoDeCuong(int hocPhanId, List<int> giangVienIds, int nguoiDungId);
        List<GiangVienGanDeCuongDTO> TimKiemGiangVien(int hocPhanId, string tuKhoa);

        /* ✅ MỚI: expose ma trận PLO (key = MaPLO thật "PLO1".."PLO9") cho Controller */
        Dictionary<string, string> LayMaTranPLO(int hocPhanId);
    }

    public class DeCuongService : IDeCuongService
    {
        private readonly IDeCuongRepository _repo = new DeCuongRepository();
        private readonly ICLORepository _cloRepo = new CLORepository();

        /* ✅ FIX #3: Regex PLO cho phép 1..n chữ số (PLO1..PLO99), có thể có sub (.2) */
        private static readonly Regex RegexPLO = new Regex(@"^PLO\d+(\.\d+)?$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        /* ===== HỆ SỐ TÍNH TIẾT / GIỜ TỰ HỌC ===== */
        public const int TIET_MOI_TIN_CHI_LT = 15;
        public const int TIET_MOI_TIN_CHI_TH = 30;
        public const decimal HE_SO_TU_HOC_LT = 2m;
        public const decimal HE_SO_TU_HOC_TH = 0.5m;

        public static int TinhTietLT(int? tcLT) => (tcLT ?? 0) * TIET_MOI_TIN_CHI_LT;
        public static int TinhTietTH(int? tcTH) => (tcTH ?? 0) * TIET_MOI_TIN_CHI_TH;
        public static int TinhGioTuHoc(decimal lt, decimal th)
            => (int)Math.Round(lt * HE_SO_TU_HOC_LT + th * HE_SO_TU_HOC_TH, 0, MidpointRounding.AwayFromZero);

        public List<GiangVienGanDeCuongDTO> TimKiemGiangVien(int hocPhanId, string tuKhoa)
            => _repo.TimKiemGiangVien(hocPhanId, tuKhoa);

        /* ✅ MỚI: expose ma trận cho Controller/View — key là MaPLO THẬT */
        public Dictionary<string, string> LayMaTranPLO(int hocPhanId)
            => LayKyHieuPLO_TuMaTran(hocPhanId);

        private void ApDungTietTuDong(DeCuongDTO dto, DeCuongDTO hienTai)
        {
            dto.SoTietLyThuyet = TinhTietLT(hienTai.SoTinChiLyThuyet);
            dto.SoTietTH = TinhTietTH(hienTai.SoTinChiThucHanh);
            dto.SoGioTuHoc = TinhGioTuHoc(dto.SoTietLyThuyet ?? 0, dto.SoTietTH ?? 0);
        }

        private void ValidateTietVaChuong(DeCuongDTO dto)
        {
            int ltCan = dto.SoTietLyThuyet ?? 0, thCan = dto.SoTietTH ?? 0;
            if (ltCan + thCan <= 0)
                throw new BusinessException("Học phần chưa được TBM thiết lập cơ cấu tín chỉ LT/TH — không thể suy số tiết.");
            if (dto.Chuongs == null || dto.Chuongs.Count == 0) return;
            int lt = dto.Chuongs.Sum(c => c.SoTietLyThuyet ?? 0);
            int th = dto.Chuongs.Sum(c => c.SoTietTH ?? 0);
            if (lt != ltCan) throw new BusinessException($"Tổng tiết LT các chương ({lt}) ≠ số tiết LT của môn ({ltCan}).");
            if (th != thCan) throw new BusinessException($"Tổng tiết TH các chương ({th}) ≠ số tiết TH của môn ({thCan}).");
        }

        /* =========================================================
           1) ĐỌC ĐỀ CƯƠNG THEO HỌC PHẦN
           ========================================================= */
        public DeCuongDTO LayTheoHocPhan(int hocPhanId)
        {
            if (hocPhanId <= 0) throw new BusinessException("HocPhanId không hợp lệ.");
            return _repo.LayTheoHocPhan(hocPhanId)
                   ?? throw new BusinessException("Không tìm thấy học phần.");
        }

        /* =========================================================
           ✅ FIX #4: CNHP GỬI DUYỆT — validate phủ CLO TRƯỚC khi gọi SP
           ========================================================= */
        public void GuiDuyet(int deCuongId, int nguoiDungId, string ghiChu = null)
        {
            if (deCuongId <= 0) throw new BusinessException("DeCuongId không hợp lệ.");
            if (nguoiDungId <= 0) throw new BusinessException("NguoiDungId không hợp lệ.");

            /* Kiểm tra phủ CLO ở tầng Service (tránh phụ thuộc SP) */
            int hocPhanId = _repo.LayHocPhanIdTheoDeCuong(deCuongId);
            if (hocPhanId > 0)
            {
                var phu = _repo.KiemTraPhuCLO(hocPhanId);
                if (phu.SoTieuChiKhongGanCLO > 0)
                    throw new BusinessException(
                        $"Template gốc còn {phu.SoTieuChiKhongGanCLO} tiêu chí CHƯA gắn CLO — " +
                        "hoàn thiện template trước khi gửi duyệt.");
                if (phu.CLOKhongDuocDanhGia != null && phu.CLOKhongDuocDanhGia.Count > 0)
                    throw new BusinessException(
                        "Các CLO chưa được tiêu chí nào đánh giá trong template: " +
                        string.Join(", ", phu.CLOKhongDuocDanhGia) +
                        ". Hãy gắn chúng vào ít nhất 1 tiêu chí trước khi gửi duyệt.");

                /* CLO có thể thêm sau khi lưu chương: kiểm tra lại chương phủ đủ CLO */
                var dc = _repo.LayTheoHocPhan(hocPhanId);
                if (dc != null)
                    KiemTraCLOChuong(dc.Chuongs, (dc.CLOs ?? new List<CLODTO>()).Select(c => c.MaCLO));
            }

            _repo.GuiDuyet(deCuongId, nguoiDungId, ghiChu);
        }

        /* =========================================================
           3) CNHP MỞ LẠI SAU KHI TBM/BCN TỪ CHỐI
           ========================================================= */
        public void MoLaiChinhSua(int deCuongId, int nguoiDungId)
        {
            if (deCuongId <= 0) throw new BusinessException("DeCuongId không hợp lệ.");
            if (nguoiDungId <= 0) throw new BusinessException("NguoiDungId không hợp lệ.");
            _repo.MoLaiChinhSua(deCuongId, nguoiDungId);
        }

        /* =========================================================
           4) LỊCH SỬ DUYỆT ĐỀ CƯƠNG
           ========================================================= */
        public List<LichSuDuyetDeCuongDTO> LayLichSuDuyet(int deCuongId)
        {
            if (deCuongId <= 0) throw new BusinessException("DeCuongId không hợp lệ.");
            return _repo.LayLichSuDuyet(deCuongId);
        }

        public int LayHocPhanIdTheoDeCuong(int deCuongId)
        {
            if (deCuongId <= 0) throw new BusinessException("DeCuongId không hợp lệ.");
            return _repo.LayHocPhanIdTheoDeCuong(deCuongId);
        }

        /* =========================================================
           HELPER: chuẩn hóa danh sách PLO (bỏ trùng, rỗng)
           ========================================================= */
        private static List<string> ChuanHoaPLOs(List<string> maPLOs)
        {
            if (maPLOs == null) return new List<string>();
            return maPLOs
                .Select(s => (s ?? "").Trim())
                .Where(s => s.Length > 0)
                /* Giữ nguyên cả "PLO1.2" (không cắt .2) — nếu có sub-PLO */
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        /* =========================================================
           Mức năng lực = TRẦN TBM theo PLO đầu tiên (tự động)
           ========================================================= */
        private void ApMucNangLucTheoTran(
            CLODTO clo,
            List<string> plos,
            Dictionary<string, string> maTranKyHieu)
        {
            if (plos == null || plos.Count == 0) return;

            string tranDau = null;
            foreach (var p in plos)
            {
                string t;
                if (maTranKyHieu.TryGetValue(p, out t) && !string.IsNullOrWhiteSpace(t))
                {
                    tranDau = t.Trim();
                    break;
                }
            }
            if (tranDau == null)
                throw new BusinessException(
                    $"TBM chưa gán mức trần cho bất kỳ PLO nào của CLO '{clo.MaCLO}'. " +
                    $"Hãy báo TBM bổ sung ma trận trước khi lưu.");

            clo.MucDoNangLuc_KySu = tranDau;
            clo.MucDoNangLuc_CuNhan = null;

            int so;
            clo.MucNangLuc = (tranDau.Length >= 2 && int.TryParse(tranDau.Substring(1), out so))
                ? (int?)so : null;
        }

        /* =========================================================
           Đọc TRẦN dưới dạng KyHieu ("C3", "P3") cho từng PLO
           (Dùng EF navigation property PLO.MaPLO)
           ========================================================= */
        private Dictionary<string, string> LayKyHieuPLO_TuMaTran(int hocPhanId)
        {
            /* Đọc bằng ADO qua DefaultConnection như phần còn lại của đề cương (trước dùng EF với chuỗi kết nối riêng:
               chuỗi đó trỏ sai máy thì lỗi bị nuốt, ma trận rỗng -> "TBM chưa gán mức") */
            var kq = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (System.Data.DataRow r in KLCN055_QuanLyDiemCDR.Data.DbHelper.Sql(
                "SELECT p.MaPLO, m.KyHieu FROM MaTran_HocPhan_PLO m JOIN PLO p ON p.PLOId = m.PLOId WHERE m.HocPhanId = @hp",
                new System.Data.SqlClient.SqlParameter("@hp", hocPhanId)).Rows)
                kq[Convert.ToString(r["MaPLO"]).Trim()] = r["KyHieu"] == DBNull.Value ? "" : Convert.ToString(r["KyHieu"]).Trim();
            return kq;
        }

        /* =========================================================
           5) LƯU ĐỀ CƯƠNG TOÀN KHỐI (validate đủ luật)
           ========================================================= */
        public void Luu(DeCuongDTO dto, int nguoiDungId)
        {
            if (nguoiDungId <= 0) throw new BusinessException("NguoiDungId không hợp lệ.");
            var hienTai = KiemTraTonTai(dto);

            ApDungTietTuDong(dto, hienTai);
            KiemTraTuThamChieu(dto);
            KiemTraDuLieu(dto, hienTai);

            dto.ApDungTuHocKy = null;

            /* Mức năng lực = TRẦN TBM (tự động gán, CNHP không chọn) */
            var maTranKyHieu = LayKyHieuPLO_TuMaTran(dto.HocPhanId);
            foreach (var clo in dto.CLOs ?? new List<CLODTO>())
            {
                clo.MaPLOs = ChuanHoaPLOs(clo.MaPLOs);
                ApMucNangLucTheoTran(clo, clo.MaPLOs, maTranKyHieu);
            }

            _repo.Luu(dto, nguoiDungId);
        }

        /* ---------------------------------------------------------
           5.1) Kiểm tra tồn tại
           --------------------------------------------------------- */
        private DeCuongDTO KiemTraTonTai(DeCuongDTO dto)
        {
            if (dto == null) throw new BusinessException("Dữ liệu đề cương rỗng.");
            if (dto.HocPhanId <= 0) throw new BusinessException("Đề cương chưa gắn với học phần.");
            var hienTai = _repo.LayTheoHocPhan(dto.HocPhanId);
            if (hienTai == null) throw new BusinessException("Không tìm thấy học phần.");
            if (dto.DeCuongId > 0 && hienTai.DeCuongId != dto.DeCuongId)
                throw new BusinessException("Sai đề cương của học phần này.");
            if (dto.DeCuongId <= 0 && hienTai.DeCuongId > 0)
                throw new BusinessException("Học phần này đã có đề cương – hãy nạp đề cương hiện có để chỉnh sửa (không tạo mới).");
            return hienTai;
        }

        /* ---------------------------------------------------------
           5.2) Validate nội dung – chặn theo trạng thái THẬT từ DB
           --------------------------------------------------------- */
        private void KiemTraDuLieu(DeCuongDTO dto, DeCuongDTO hienTai)
        {
            var trangThai = hienTai.TrangThai ?? "DuThao";
            /* ✅ FIX #1 (phần KiemTraDuLieu): whitelist 3 trạng thái cho sửa */
            if (!LaTrangThaiDuocSua(trangThai))
                throw new BusinessException(
                    $"Đề cương đang ở trạng thái '{trangThai}' – không thể chỉnh sửa. " +
                    "Cần TBM mở khóa hoặc tạo phiên bản mới.");

            ValidateTietVaChuong(dto);
            ValidateChuong(dto.Chuongs);
            ValidatePhuongPhap(dto.PhuongPhaps);
            ValidateTaiLieu(dto.TaiLieus);
            ValidateCLO(dto.CLOs, dto.HocPhanId);
        }

        /* ✅ FIX #1: Helper whitelist 3 trạng thái cho phép sửa */
        private static bool LaTrangThaiDuocSua(string tt)
            => string.Equals(tt, "DuThao", StringComparison.OrdinalIgnoreCase)
            || string.Equals(tt, "TuChoi", StringComparison.OrdinalIgnoreCase)
            || string.Equals(tt, "BCNTuChoi", StringComparison.OrdinalIgnoreCase);

        /* =========================================================
           VALIDATE: CHƯƠNG BÀI
           ========================================================= */
        /* Mỗi chương đáp ứng ít nhất 1 CLO của học phần; các chương cộng lại phải phủ đủ mọi CLO */
        private static void KiemTraCLOChuong(List<ChuongDTO> list, IEnumerable<string> maCLOHocPhan)
        {
            var hopLe = new HashSet<string>(maCLOHocPhan.Where(m => !string.IsNullOrWhiteSpace(m)).Select(m => m.Trim()),
                                            StringComparer.OrdinalIgnoreCase);
            var daPhu = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var ch in list ?? new List<ChuongDTO>())
            {
                var ds = (ch.CLODapUng ?? "").Split(',').Select(s => s.Trim()).Where(s => s.Length > 0).ToList();
                if (ds.Count == 0)
                    throw new BusinessException($"Chương '{ch.TenChuong}' phải đáp ứng ít nhất 1 CLO.");
                foreach (var m in ds)
                {
                    if (!hopLe.Contains(m))
                        throw new BusinessException($"Chương '{ch.TenChuong}': {m} không phải CLO của học phần.");
                    daPhu.Add(m);
                }
            }
            var thieu = hopLe.Where(m => !daPhu.Contains(m)).OrderBy(m => m).ToList();
            if (thieu.Count > 0)
                throw new BusinessException("Các chương học chưa đáp ứng đủ CLO của học phần, còn thiếu: " +
                                            string.Join(", ", thieu) + ".");
        }

        private void ValidateChuong(List<ChuongDTO> list)
        {
            if (list == null || list.Count == 0) return;

            foreach (var ch in list)
            {
                if (string.IsNullOrWhiteSpace(ch.TenChuong))
                    throw new BusinessException("Tên chương không được trống.");

                if (ch.SoTietLyThuyet.HasValue && ch.SoTietLyThuyet.Value < 0)
                    throw new BusinessException($"Chương '{ch.TenChuong}': số tiết lý thuyết không được âm.");
                if (ch.SoTietTH.HasValue && ch.SoTietTH.Value < 0)
                    throw new BusinessException($"Chương '{ch.TenChuong}': số tiết thực hành không được âm.");
                if (ch.SoGioTuHoc.HasValue && ch.SoGioTuHoc.Value < 0)
                    throw new BusinessException($"Chương '{ch.TenChuong}': số giờ tự học không được âm.");
            }
        }

        /* =========================================================
           VALIDATE: PHƯƠNG PHÁP DẠY & HỌC
           ========================================================= */
        private void ValidatePhuongPhap(List<PhuongPhapDTO> list)
        {
            if (list == null || list.Count == 0) return;

            foreach (var pp in list)
            {
                if (string.IsNullOrWhiteSpace(pp.TenPhuongPhap))
                    throw new BusinessException("Tên phương pháp giảng dạy không được trống.");
            }
        }

        /* =========================================================
           VALIDATE: TÀI LIỆU HỌC LIỆU
           ========================================================= */
        private void ValidateTaiLieu(List<TaiLieuDTO> list)
        {
            if (list == null || list.Count == 0) return;

            var loaiHopLe = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "GiaoTrinh", "ThamKhao", "PhanMem"
            };

            foreach (var tl in list)
            {
                if (string.IsNullOrWhiteSpace(tl.TenTaiLieu))
                    throw new BusinessException("Tên tài liệu không được trống.");

                if (!string.IsNullOrWhiteSpace(tl.LoaiTaiLieu) && !loaiHopLe.Contains(tl.LoaiTaiLieu.Trim()))
                    throw new BusinessException($"Loại tài liệu '{tl.LoaiTaiLieu}' không hợp lệ (chấp nhận: GiaoTrinh, ThamKhao, PhanMem).");
            }
        }

        /* =========================================================
           VALIDATE CLO (map trực tiếp PLO, không qua G)
           ========================================================= */
        private void ValidateCLO(List<CLODTO> list, int hocPhanId)
        {
            if (list == null || list.Count == 0) return;

            var cloHopLeCuaMon = _cloRepo.LayTheoHocPhan(hocPhanId)
                                         .Select(c => c.CLOId)
                                         .ToHashSet();

            foreach (var c in list)
            {
                if (c.CLOId <= 0)
                    throw new BusinessException(
                        $"CNHP không được thêm CLO mới. Mã '{c.MaCLO}' phải do TBM gán từ trước.");
                if (!cloHopLeCuaMon.Contains(c.CLOId))
                    throw new BusinessException(
                        $"CLO id {c.CLOId} không thuộc học phần này – không thể cập nhật.");

                if (string.IsNullOrWhiteSpace(c.MoTaCLO))
                    throw new BusinessException($"Mô tả CLO '{c.MaCLO}' không được trống.");

                if (c.NguongDatPhanTram < 1 || c.NguongDatPhanTram > 100)
                    throw new BusinessException($"Ngưỡng đạt của CLO '{c.MaCLO}' phải từ 1–100%.");

                var plos = c.MaPLOs ?? new List<string>();
                if (plos.Count == 0)
                    throw new BusinessException(
                        $"CLO '{c.MaCLO}' phải được ánh xạ đến ít nhất 1 PLO (Chuẩn đầu ra của CTĐT).");

                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var p in plos)
                {
                    var pt = (p ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(pt)) continue;

                    if (!RegexPLO.IsMatch(pt))
                        throw new BusinessException(
                            $"CLO '{c.MaCLO}': PLO '{pt}' không đúng định dạng (phải là PLO1..PLO99 hoặc PLO1.2).");
                    if (!seen.Add(pt.ToUpper()))
                        throw new BusinessException(
                            $"CLO '{c.MaCLO}': PLO '{pt}' bị khai báo trùng.");
                }
            }
        }

        /* =========================================================
           ✅ FIX #5: XUẤT WORD — CHỈ cho phép ở trạng thái "ChinhThuc"
           (theo nghiệp vụ: chỉ khi BCN Khoa đã phê duyệt chính thức)
           ========================================================= */
        public DeCuongXuatDTO LayDuLieuXuatDeCuong(int deCuongId, int nguoiDungId)
        {
            if (deCuongId <= 0) throw new BusinessException("DeCuongId không hợp lệ.");

            var tt = (_repo.LayTrangThai(deCuongId) ?? "").Trim();
            if (!string.Equals(tt, "ChinhThuc", StringComparison.OrdinalIgnoreCase))
                throw new BusinessException(
                    "Chỉ xuất đề cương Word khi BCN Khoa đã phê duyệt CHÍNH THỨC. " +
                    "Trạng thái hiện tại: " + tt);

            return WordExportRepository.LayDuLieuXuat(deCuongId);
        }

        /* =========================================================
           CHẶN TỰ THAM CHIẾU (exact match)
           ========================================================= */
        private void KiemTraTuThamChieu(DeCuongDTO dto)
        {
            var loai = new[] { dto.HocPhanTienQuyet, dto.HocPhanHocTruoc, dto.HocPhanSongHanh };
            var ten = new[] { "Tiên quyết", "Học trước", "Song hành" };

            var maHienTai = (dto.MaHocPhan ?? "").Trim().ToUpper();
            var tenHienTai = (dto.TenHocPhan ?? "").Trim().ToUpper();

            for (int i = 0; i < 3; i++)
            {
                var v = loai[i] ?? "";
                if (string.IsNullOrWhiteSpace(v) || v.Trim().Equals("KHÔNG", StringComparison.OrdinalIgnoreCase)) continue;

                var cacMon = v.Split(new[] { ',', ';', '\n', '\r', '|' }, StringSplitOptions.RemoveEmptyEntries)
                              .Select(s => s.Trim().ToUpper())
                              .Where(s => !string.IsNullOrEmpty(s));

                foreach (var mon in cacMon)
                {
                    if (!string.IsNullOrEmpty(maHienTai) && mon == maHienTai)
                        throw new BusinessException($"Ô '{ten[i]}' không được khai báo chính mã học phần đang soạn ({dto.MaHocPhan}).");

                    if (!string.IsNullOrEmpty(tenHienTai) && mon == tenHienTai)
                        throw new BusinessException($"Ô '{ten[i]}' không được khai báo chính tên học phần đang soạn ({dto.TenHocPhan}).");
                }
            }
        }

        /* =========================================================
           ✅ FIX #2: LƯU KHUNG — whitelist 3 trạng thái cho sửa
           ========================================================= */
        public int LuuKhung(DeCuongDTO dto, int nguoiDungId)
        {
            KiemTraTuThamChieu(dto);
            if (dto == null || dto.HocPhanId <= 0)
                throw new BusinessException("Dữ liệu đề cương không hợp lệ.");

            var tt = _repo.LayTrangThaiTheoHocPhan(dto.HocPhanId);
            if (tt != null && !LaTrangThaiDuocSua(tt))
                throw new BusinessException($"Đề cương đang ở trạng thái '{tt}' – không thể chỉnh sửa.");

            var hp = _repo.LayTheoHocPhan(dto.HocPhanId);
            ApDungTietTuDong(dto, hp);

            dto.ApDungTuHocKy = null;

            return _repo.LuuKhung(dto, nguoiDungId);
        }

        /* =========================================================
           LƯU CLO — Mức năng lực = TRẦN TBM (tự động)
           ========================================================= */
        public List<CLODTO> LuuCLO(int hocPhanId, List<CLODTO> list, int nguoiDungId)
        {
            KiemTraDuThao(hocPhanId);
            ValidateCLO(list, hocPhanId);

            var maTranKyHieu = LayKyHieuPLO_TuMaTran(hocPhanId);
            foreach (var clo in list ?? new List<CLODTO>())
            {
                clo.MaPLOs = ChuanHoaPLOs(clo.MaPLOs);
                ApMucNangLucTheoTran(clo, clo.MaPLOs, maTranKyHieu);
            }

            return _repo.LuuCLO(hocPhanId, list, nguoiDungId);
        }

        public void LuuChuong(int hocPhanId, List<ChuongDTO> list, int nguoiDungId)
        {
            KiemTraDuThao(hocPhanId);

            var hp = _repo.LayTheoHocPhan(hocPhanId);
            foreach (var ch in list ?? new List<ChuongDTO>())
                ch.SoGioTuHoc = TinhGioTuHoc(ch.SoTietLyThuyet ?? 0, ch.SoTietTH ?? 0);

            int lt = list?.Sum(c => c.SoTietLyThuyet ?? 0) ?? 0, th = list?.Sum(c => c.SoTietTH ?? 0) ?? 0;
            int ltCan = TinhTietLT(hp.SoTinChiLyThuyet), thCan = TinhTietTH(hp.SoTinChiThucHanh);

            if (lt != ltCan) throw new BusinessException($"Tổng tiết LT các chương ({lt}) phải = {ltCan} (theo tín chỉ TBM gán).");
            if (th != thCan) throw new BusinessException($"Tổng tiết TH các chương ({th}) phải = {thCan} (theo tín chỉ TBM gán).");

            ValidateChuong(list);
            KiemTraCLOChuong(list, (hp?.CLOs ?? new List<CLODTO>()).Select(c => c.MaCLO));
            _repo.LuuChuong(hocPhanId, list, nguoiDungId);
        }

        public void LuuPhuongPhap(int hocPhanId, List<PhuongPhapDTO> list, int nguoiDungId)
        {
            KiemTraDuThao(hocPhanId);
            ValidatePhuongPhap(list);
            _repo.LuuPhuongPhap(hocPhanId, list, nguoiDungId);
        }

        public void LuuTaiLieu(int hocPhanId, List<TaiLieuDTO> list, int nguoiDungId)
        {
            KiemTraDuThao(hocPhanId);
            ValidateTaiLieu(list);
            _repo.LuuTaiLieu(hocPhanId, list, nguoiDungId);
        }

        private void KiemTraDuThao(int hocPhanId)
        {
            var tt = _repo.LayTrangThaiTheoHocPhan(hocPhanId);
            if (tt == null) throw new BusinessException("Chưa tạo khung đề cương – hãy lưu Thông tin chung trước.");
            if (!LaTrangThaiDuocSua(tt))
                throw new BusinessException($"Đề cương đang ở trạng thái '{tt}' – không thể chỉnh sửa.");
        }

        /* =========================================================
           GIẢNG VIÊN GẮN VÀO ĐỀ CƯƠNG
           ========================================================= */
        public List<GiangVienGanDeCuongDTO> LayGiangVienCoTheGan(int hocPhanId)
            => _repo.LayGiangVienCoTheGan(hocPhanId);

        public void GanGiangVienVaoDeCuong(int hocPhanId, List<int> giangVienIds, int nguoiDungId)
            => _repo.GanGiangVienVaoDeCuong(hocPhanId, giangVienIds, nguoiDungId);
    }
}