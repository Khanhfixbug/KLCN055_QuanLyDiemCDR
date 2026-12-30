using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Repositories;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories
{
    public static class WordExportRepository
    {
        private sealed class ConnAccess : BaseRepository
        {
            public SqlConnection Mo() { return MoKetNoi(); }
        }

        /* =====================================================
           ENTRY POINT
           ===================================================== */
        public static List<string> UngVienDuongDanTemplate()
        {
            var ds = new List<string>();
            try { ds.Add(System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/Templates/MauDeCuong.docx")); } catch { }
            try { ds.Add(System.Web.Hosting.HostingEnvironment.MapPath("~/Templates/MauDeCuong.docx")); } catch { }
            try { ds.Add(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"App_Data\Templates\MauDeCuong.docx")); } catch { }
            try { ds.Add(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Templates\MauDeCuong.docx")); } catch { }
            return ds.Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
        }

        public static string DuongDanTemplate()
        {
            return UngVienDuongDanTemplate().FirstOrDefault(p => File.Exists(p));
        }

        static byte[] DocFileAnToan(string duongDan)
        {
            for (int lan = 1; ; lan++)
            {
                try
                {
                    using (var fs = new FileStream(duongDan, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var ms = new MemoryStream())
                    { fs.CopyTo(ms); return ms.ToArray(); }
                }
                catch (IOException)
                {
                    if (lan >= 3)
                        throw new BusinessException(
                            "Không đọc được file template '" + duongDan + "' vì đang bị chương trình khác khóa.");
                    System.Threading.Thread.Sleep(200);
                }
            }
        }

        static int DemTokenTrongTemplate(string duongDan)
        {
            using (var zip = new ZipArchive(new MemoryStream(DocFileAnToan(duongDan)), ZipArchiveMode.Read))
            {
                var e = zip.GetEntry("word/document.xml");
                if (e == null) return 0;
                using (var s = e.Open())
                using (var r = new StreamReader(s, Encoding.UTF8))
                    return Regex.Matches(r.ReadToEnd(), @"\{\{[A-Za-z0-9_]+\}\}").Count;
            }
        }

        public static string ChanDoanTemplate()
        {
            var sb = new StringBuilder();
            foreach (var p in UngVienDuongDanTemplate())
                sb.AppendLine(p + "   =>   " + (File.Exists(p) ? "TÌM THẤY" : "không tồn tại"));
            var dung = DuongDanTemplate();
            if (dung == null)
            {
                sb.AppendLine("=> Đang dùng FALLBACK builder (chưa có template).");
                return sb.ToString();
            }
            sb.AppendLine("=> Đang dùng: " + dung);
            int n = DemTokenTrongTemplate(dung);
            sb.AppendLine("=> Số token {{...}} trong template: " + n + (n == 0 ? "  TEMPLATE CHƯA CHỨA TOKEN!" : "  "));
            return sb.ToString();
        }

        public static byte[] TaoBytes(DeCuongXuatDTO d)
        {
            string mau = DuongDanTemplate();
            if (mau != null)
            {
                int soToken = DemTokenTrongTemplate(mau);
                if (soToken == 0)
                    throw new BusinessException(
                        "Đã tìm thấy MauDeCuong.docx nhưng file KHÔNG chứa token {{...}} nào.");
                return DienTemplate(mau, d);
            }
            return TaoBytesTrucTiep(d);
        }

        /* =====================================================
           1. ĐỌC DỮ LIỆU TỪ DB (KHỚP MẪU 9b — 11 MỤC)
           ===================================================== */
        public static DeCuongXuatDTO LayDuLieuXuat(int deCuongId)
        {
            var d = new DeCuongXuatDTO();
            using (var conn = new ConnAccess().Mo())
            {
                int hocPhanId = 0;

                // 1a. Thông tin chung (+ HinhThucGiangDay + DonViPhuTrach tự động từ Khoa–BoMon)
                using (var cmd = new SqlCommand(@"
                    SELECT hp.HocPhanId, hp.MaHocPhan, hp.MaTuQuan, hp.TenMonHoc, hp.KhoiKienThuc, hp.LoaiHP, hp.SoTinChi,
                           hp.SoTinChiLyThuyet, hp.SoTinChiThucHanh, hp.HinhThucDanhGia,
                           ISNULL(dc.HinhThucGiangDay, hp.HinhThucGiangDay) AS HinhThucGiangDay,
                           dc.TenTiengAnh,
                           COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(k.TenKhoa, N'') +
                               CASE WHEN bm.TenBoMon IS NOT NULL THEN N' – ' + bm.TenBoMon ELSE N'' END)), N''),
                                    dc.DonViPhuTrach) AS DonViPhuTrach,
                           dc.SoTietLyThuyet, dc.SoTietTH, dc.SoGioTuHoc,
                           dc.MoTaHocPhan, dc.HocPhanTienQuyet, dc.HocPhanHocTruoc, dc.HocPhanSongHanh,
                           dc.LanPheDuyet, dc.NgayDuyet, dc.TrangThai,
                           k.TenKhoa, c.TenCTDT, c.KhoaApDung,
                           ndCN.HoTen AS TenCNHP,
                           /* Người ký = người đã duyệt trong lần trình duyệt gần nhất (sau lần GuiDuyet cuối); chưa duyệt thì trống */
                           (SELECT TOP 1 ndTBM.HoTen FROM LichSuDuyetDeCuong ls JOIN NguoiDung ndTBM ON ndTBM.NguoiDungId = ls.NguoiDungId
                            WHERE ls.DeCuongId = dc.DeCuongId AND ls.HanhDong = N'Duyet'
                              AND ls.LichSuId > ISNULL((SELECT MAX(g.LichSuId) FROM LichSuDuyetDeCuong g
                                                        WHERE g.DeCuongId = dc.DeCuongId AND g.HanhDong IN (N'GuiDuyet', N'MoLai')), 0)
                            ORDER BY ls.LichSuId DESC) AS TenTBM,
                           (SELECT TOP 1 ndK.HoTen FROM LichSuDuyetDeCuong ls JOIN NguoiDung ndK ON ndK.NguoiDungId = ls.NguoiDungId
                            WHERE ls.DeCuongId = dc.DeCuongId AND ls.HanhDong = N'BCNDuyet'
                              AND ls.LichSuId > ISNULL((SELECT MAX(g.LichSuId) FROM LichSuDuyetDeCuong g
                                                        WHERE g.DeCuongId = dc.DeCuongId AND g.HanhDong IN (N'GuiDuyet', N'MoLai')), 0)
                            ORDER BY ls.LichSuId DESC) AS TenTruongKhoa
                    FROM DeCuongHocPhan dc
                    JOIN HocPhan hp ON hp.HocPhanId = dc.HocPhanId
                    LEFT JOIN Khoa  k  ON k.KhoaId  = hp.KhoaQuanLyMonHocId
                    LEFT JOIN BoMon bm ON bm.BoMonId = hp.BoMonId
                    LEFT JOIN ChuongTrinhDaoTao c ON c.CTDTId = hp.CTDTId
                    LEFT JOIN GiangVien gvCN ON gvCN.GiangVienId = hp.GiangVienChuNhiemId
                    LEFT JOIN NguoiDung ndCN ON ndCN.NguoiDungId = gvCN.NguoiDungId
                    WHERE dc.DeCuongId = @dc", conn))
                {
                    cmd.Parameters.AddWithValue("@dc", deCuongId);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            hocPhanId = r.GetInt32(0);
                            d.MaHocPhan = r.IsDBNull(1) ? "" : r.GetString(1);
                            d.MaTuQuan = r.IsDBNull(2) ? "" : r.GetString(2);
                            d.TenMonHoc = r.IsDBNull(3) ? "" : r.GetString(3);
                            d.KhoiKienThuc = r.IsDBNull(4) ? "" : r.GetString(4);
                            d.LoaiHP = r.IsDBNull(5) ? "" : r.GetString(5);
                            d.SoTinChi = r.IsDBNull(6) ? (int?)null : r.GetInt32(6);
                            d.SoTinChiLyThuyet = r.IsDBNull(7) ? (int?)null : r.GetInt32(7);
                            d.SoTinChiThucHanh = r.IsDBNull(8) ? (int?)null : r.GetInt32(8);
                            d.HinhThucDanhGia = r.IsDBNull(9) ? "" : r.GetString(9);
                            d.HinhThucGiangDay = r.IsDBNull(10) ? "" : r.GetString(10);
                            d.TenTiengAnh = r.IsDBNull(11) ? "" : r.GetString(11);
                            d.DonViPhuTrach = r.IsDBNull(12) ? "" : r.GetString(12);
                            d.SoTietLyThuyet = r.IsDBNull(13) ? (int?)null : r.GetInt32(13);
                            d.SoTietTH = r.IsDBNull(14) ? (int?)null : r.GetInt32(14);
                            d.SoGioTuHoc = r.IsDBNull(15) ? (int?)null : r.GetInt32(15);
                            d.MoTaHocPhan = r.IsDBNull(16) ? "" : r.GetString(16);
                            d.HocPhanTienQuyet = r.IsDBNull(17) ? "" : r.GetString(17);
                            d.HocPhanHocTruoc = r.IsDBNull(18) ? "" : r.GetString(18);
                            d.HocPhanSongHanh = r.IsDBNull(19) ? "" : r.GetString(19);
                            d.LanPheDuyet = r.IsDBNull(20) ? 1 : r.GetInt32(20);
                            if (d.LanPheDuyet <= 0) d.LanPheDuyet = 1;
                            d.NgayDuyet = r.IsDBNull(21) ? (DateTime?)null : r.GetDateTime(21);

                            // Gán trạng thái đề cương (cột index 22)
                            d.TrangThai = r.IsDBNull(22) ? "" : r.GetString(22);

                            d.TenKhoa = r.IsDBNull(23) ? "" : r.GetString(23);
                            d.TenNganh = r.IsDBNull(24) ? "" : r.GetString(24);
                            d.KhoaHoc = r.IsDBNull(25) ? "" : r.GetString(25);
                            d.TenCNHP = r.IsDBNull(26) ? "" : r.GetString(26);
                            d.TenTBM = r.IsDBNull(27) ? "" : r.GetString(27);
                            d.TenTruongKhoa = r.IsDBNull(28) ? "" : r.GetString(28);
                        }
                        else throw new BusinessException("Không tìm thấy đề cương để xuất.");
                    }
                }

                /* Ngày cập nhật = ngày duyệt khi đây là bản cập nhật (lần > 1) */
                d.NgayCapNhat = d.LanPheDuyet > 1 ? d.NgayDuyet : (DateTime?)null;

                // 1a-bis. Khóa + năm học
                using (var cmd = new SqlCommand(@"
                    SELECT MaKhoa, NamTuyenSinh FROM KhoaDaoTao
                    WHERE CTDTId = (SELECT CTDTId FROM HocPhan WHERE HocPhanId = @hp)
                    ORDER BY NamTuyenSinh", conn))
                {
                    cmd.Parameters.AddWithValue("@hp", hocPhanId);
                    var dsKhoa = new List<string>();
                    int namDau = 0;
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            dsKhoa.Add(r.GetString(0));
                            if (namDau == 0) namDau = r.GetInt32(1);
                        }
                    if (dsKhoa.Count > 0 && namDau > 0)
                        d.KhoaHoc = "khóa " + string.Join(", ", dsKhoa) + " năm học " + namDau + "-" + (namDau + 1);
                }

                // 1a-ter. Học kỳ áp dụng
                using (var cmd = new SqlCommand(@"
                    SELECT N'HK ' + CAST(hk.HocKy AS NVARCHAR(10)) + N' – ' + hk.NamHoc
                    FROM DeCuongHocPhan dc
                    JOIN DanhMucHocKy hk ON hk.HocKyId = dc.ApDungTuHocKy
                    WHERE dc.DeCuongId = @dc", conn))
                {
                    cmd.Parameters.AddWithValue("@dc", deCuongId);
                    d.HocKyApDung = cmd.ExecuteScalar() as string;
                }

                // 1b. GIẢNG VIÊN (ưu tiên DeCuong_GiangVien → fallback PhanCongGiangDay)
                using (var cmd = new SqlCommand(@"
                    SELECT nd.HoTen, nd.Email, ISNULL(gv.BoMon, N'')
                    FROM DeCuong_GiangVien dg
                    JOIN GiangVien gv ON gv.GiangVienId = dg.GiangVienId
                    JOIN NguoiDung nd ON nd.NguoiDungId = gv.NguoiDungId
                    WHERE dg.DeCuongId = @dc ORDER BY dg.ThuTu", conn))
                {
                    cmd.Parameters.AddWithValue("@dc", deCuongId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            d.GiangViens.Add(new GiangVienLienHe
                            {
                                HoTen = r.GetString(0),
                                Email = r.IsDBNull(1) ? "" : r.GetString(1),
                                DonVi = r.IsDBNull(2) ? "" : r.GetString(2)
                            });
                }

                if (d.GiangViens.Count == 0)
                    using (var cmd = new SqlCommand(@"
                        SELECT DISTINCT nd.HoTen, nd.Email, ISNULL(gv.BoMon, N'')
                        FROM PhanCongGiangDay pc
                        JOIN GiangVien gv ON gv.GiangVienId = pc.GiangVienId
                        JOIN NguoiDung nd ON nd.NguoiDungId = gv.NguoiDungId
                        JOIN LopHocPhan l ON l.LopHocPhanId = pc.LopHocPhanId
                        WHERE l.HocPhanId = @hp", conn))
                    {
                        cmd.Parameters.AddWithValue("@hp", hocPhanId);
                        using (var r = cmd.ExecuteReader())
                            while (r.Read())
                                d.GiangViens.Add(new GiangVienLienHe
                                {
                                    HoTen = r.GetString(0),
                                    Email = r.IsDBNull(1) ? "" : r.GetString(1),
                                    DonVi = r.IsDBNull(2) ? "" : r.GetString(2)
                                });
                    }

                if (!string.IsNullOrWhiteSpace(d.TenCNHP) && !d.GiangViens.Any(g => g.HoTen.Contains(d.TenCNHP)))
                    d.GiangViens.Insert(0, new GiangVienLienHe
                    {
                        HoTen = d.TenCNHP + " (CNHP)",
                        Email = "",
                        DonVi = d.DonViPhuTrach
                    });

                // 1c. Map mức độ PLO (cột KyHieu)
                var mapMucDoRaw = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                using (var cmd = new SqlCommand(@"
                    SELECT p.MaPLO, mt.KyHieu
                    FROM MaTran_HocPhan_PLO mt
                    JOIN PLO p ON p.PLOId = mt.PLOId
                    WHERE mt.HocPhanId = @hp AND mt.KyHieu IS NOT NULL", conn))
                {
                    cmd.Parameters.AddWithValue("@hp", hocPhanId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            var ma = r.IsDBNull(0) ? "" : r.GetString(0);
                            var md = r.IsDBNull(1) ? "" : r.GetString(1);
                            if (!string.IsNullOrWhiteSpace(ma) && !string.IsNullOrWhiteSpace(md) && !mapMucDoRaw.ContainsKey(ma))
                                mapMucDoRaw[ma] = md.Trim();
                        }
                }

                // 1d. CLO + MaPLOs từ CLO_PLO
                using (var cmd = new SqlCommand(@"
                    SELECT c.CLOId, c.MaCLO, c.MoTa, c.MucNangLuc,
                           STUFF((
                               SELECT DISTINCT ', ' + p.MaPLO
                               FROM CLO_PLO cp
                               JOIN PLO p ON p.PLOId = cp.PLOId
                               JOIN HocPhan h ON h.HocPhanId = c.HocPhanId AND h.CTDTId = p.CTDTId
                               WHERE cp.CLOId = c.CLOId
                               ORDER BY ', ' + p.MaPLO
                               FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS MaPLOs
                    FROM CLO c
                    WHERE c.HocPhanId = @hp
                    ORDER BY c.MaCLO", conn))
                {
                    cmd.Parameters.AddWithValue("@hp", hocPhanId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            var maPLOs = (r.IsDBNull(4) ? "" : r.GetString(4))
                                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(s => s.Trim())
                                .Where(s => s.Length > 0)
                                .ToList();
                            var mucDoStrs = maPLOs
                                .Where(ma => mapMucDoRaw.ContainsKey(ma))
                                .Select(ma => mapMucDoRaw[ma])
                                .Distinct()
                                .ToList();

                            d.CLOs.Add(new CLOXuatDTO
                            {
                                MaCLO = r.IsDBNull(1) ? "" : r.GetString(1),
                                MoTa = r.IsDBNull(2) ? "" : r.GetString(2),
                                MucNangLuc = r.IsDBNull(3) ? 0 : r.GetInt32(3),
                                MaPLOs = string.Join(", ", maPLOs),
                                MucDoPLO = string.Join(", ", mucDoStrs)
                            });
                        }
                }
                d.CLOAll = string.Join(", ", d.CLOs.Select(c => c.MaCLO));

                var mapCLOtoPLOs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var c in d.CLOs)
                    if (!string.IsNullOrWhiteSpace(c.MaCLO) && !mapCLOtoPLOs.ContainsKey(c.MaCLO.Trim()))
                        mapCLOtoPLOs[c.MaCLO.Trim()] = c.MaPLOs ?? "";

                // 1e. Chương
                using (var cmd = new SqlCommand("SELECT TenChuong, CLODapUng, SoTietLyThuyet, SoTietTH, SoGioTuHoc, NoiDungChiTiet FROM DeCuong_Chuong WHERE DeCuongId=@dc ORDER BY ThuTu", conn))
                {
                    cmd.Parameters.AddWithValue("@dc", deCuongId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            d.Chuongs.Add(new ChuongXuatDTO
                            {
                                TenChuong = r.GetString(0),
                                CLODapUng = r.IsDBNull(1) ? "" : r.GetString(1),
                                SoTietLyThuyet = r.IsDBNull(2) ? (int?)null : r.GetInt32(2),
                                SoTietTH = r.IsDBNull(3) ? (int?)null : r.GetInt32(3),
                                SoGioTuHoc = r.IsDBNull(4) ? (int?)null : r.GetInt32(4),
                                NoiDungChiTiet = r.IsDBNull(5) ? "" : r.GetString(5)
                            });
                }

                // 1f. Phương pháp
                using (var cmd = new SqlCommand("SELECT TenPhuongPhap, TenCachHoc, CloKienThuc, CloKyNangCaNhan, CloNhom, CloTuChu FROM DeCuong_PhuongPhap WHERE DeCuongId=@dc", conn))
                {
                    cmd.Parameters.AddWithValue("@dc", deCuongId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            d.PhuongPhaps.Add(new PhuongPhapXuatDTO
                            {
                                TenPhuongPhap = r.IsDBNull(0) ? "" : r.GetString(0),
                                TenCachHoc = r.IsDBNull(1) ? "" : r.GetString(1),
                                CloKienThuc = r.IsDBNull(2) ? "" : r.GetString(2),
                                CloKyNangCaNhan = r.IsDBNull(3) ? "" : r.GetString(3),
                                CloNhom = r.IsDBNull(4) ? "" : r.GetString(4),
                                CloTuChu = r.IsDBNull(5) ? "" : r.GetString(5)
                            });
                }

                // 1g. Tài liệu
                using (var cmd = new SqlCommand("SELECT TenTaiLieu, LoaiTaiLieu FROM DeCuong_TaiLieu WHERE DeCuongId=@dc ORDER BY ThuTu", conn))
                {
                    cmd.Parameters.AddWithValue("@dc", deCuongId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            d.TaiLieus.Add(new TaiLieuXuatDTO
                            {
                                TenTaiLieu = r.IsDBNull(0) ? "" : r.GetString(0),
                                LoaiTaiLieu = r.IsDBNull(1) ? "" : r.GetString(1)
                            });
                }

                // 1h. Bài kiểm tra + tiêu chí
                var dsBaiRaw = new List<Tuple<int, bool, BaiXuatDTO>>();
                using (var cmd = new SqlCommand(@"
                    SELECT b.BaiKiemTraMauId, n.MaLoaiNhom, b.TenBaiKiemTra, b.ThoiDiem, b.TiLePhanTram, n.TenNhom, n.TiLePhanTram
                    FROM NhomDanhGia n
                    JOIN BaiKiemTra_Mau b ON b.NhomDanhGiaId = n.NhomDanhGiaId
                    WHERE n.HocPhanId = @hp ORDER BY n.ThuTu, b.ThuTu", conn))
                {
                    cmd.Parameters.AddWithValue("@hp", hocPhanId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            bool isQT = r.GetString(1) == "QT";
                            var b = new BaiXuatDTO
                            {
                                TenBaiKiemTra = r.IsDBNull(2) ? "" : r.GetString(2),
                                ThoiDiem = r.IsDBNull(3) ? "" : r.GetString(3),
                                TiLePhanTram = r.IsDBNull(4) ? 0 : r.GetDecimal(4),
                                LaQuaTrinh = isQT,
                                MaNhom = r.GetString(1),
                                TenNhom = r.IsDBNull(5) ? r.GetString(1) : r.GetString(5),
                                TyLeNhom = r.IsDBNull(6) ? 0 : r.GetDecimal(6)
                            };
                            if (isQT) d.TyLeQT += b.TiLePhanTram; else d.TyLeCK += b.TiLePhanTram;
                            dsBaiRaw.Add(Tuple.Create(r.GetInt32(0), isQT, b));
                        }
                }

                var sttTheoNhom = new Dictionary<string, int>();
                foreach (var item in dsBaiRaw)
                {
                    int baiId = item.Item1;
                    bool isQT = item.Item2;
                    var b = item.Item3;
                    int idxNhom = dsBaiRaw.Select(x => x.Item3.MaNhom).Distinct().ToList().IndexOf(b.MaNhom) + 1;
                    int sttNhom; sttTheoNhom.TryGetValue(b.MaNhom, out sttNhom); sttTheoNhom[b.MaNhom] = ++sttNhom;
                    b.MaRubric = Roman(idxNhom) + "." + sttNhom;

                    var dsCLO = new HashSet<string>();
                    using (var cmd = new SqlCommand(@"
                        SELECT tc.TenTieuChi, c.MaCLO, tc.MucNangLuc, tc.DiemToiDa
                        FROM TieuChiChamDiem_Mau tc
                        LEFT JOIN CLO c ON c.CLOId = tc.CLOId
                        WHERE tc.BaiKiemTraMauId = @baiId ORDER BY tc.ThuTuCot", conn))
                    {
                        cmd.Parameters.AddWithValue("@baiId", baiId);
                        using (var r = cmd.ExecuteReader())
                            while (r.Read())
                            {
                                var maCLO = r.IsDBNull(1) ? "" : r.GetString(1);
                                var maPLOsOfTC = "";
                                if (!string.IsNullOrWhiteSpace(maCLO))
                                {
                                    string tmp;
                                    if (mapCLOtoPLOs.TryGetValue(maCLO.Trim(), out tmp)) maPLOsOfTC = tmp ?? "";
                                }

                                var tc = new TieuChiXuatDTO
                                {
                                    TenTieuChi = r.IsDBNull(0) ? "" : r.GetString(0),
                                    MaCLO = maCLO,
                                    MucNangLuc = r.IsDBNull(2) ? (int?)null : r.GetInt32(2),
                                    DiemToiDa = r.IsDBNull(3) ? 0 : r.GetDecimal(3),
                                    MaPLOs = maPLOsOfTC
                                };
                                b.TieuChi.Add(tc);
                                if (!string.IsNullOrWhiteSpace(maCLO)) dsCLO.Add(maCLO);
                            }
                    }
                    b.CLOs = string.Join(", ", dsCLO);
                    d.BaiKiemTraMau.Add(b);
                }
            }
            return d;
        }

        /* =====================================================
           2. ENGINE ĐIỀN TEMPLATE .docx
           ===================================================== */
        public static byte[] DienTemplate(string duongDanMau, DeCuongXuatDTO d)
        {
            var entries = new Dictionary<string, byte[]>();
            using (var zip = new ZipArchive(new MemoryStream(DocFileAnToan(duongDanMau)), ZipArchiveMode.Read))
                foreach (var e in zip.Entries)
                    using (var s = e.Open())
                    using (var ms = new MemoryStream())
                    { s.CopyTo(ms); entries[e.FullName] = ms.ToArray(); }

            string raw = Encoding.UTF8.GetString(entries["word/document.xml"]);
            if (raw.Length > 0 && raw[0] == '\uFEFF') raw = raw.Substring(1);

            string xml = BienDoiXml(raw, d, true);
            if (!LaXmlHopLe(xml)) xml = BienDoiXml(raw, d, false);
            if (!LaXmlHopLe(xml))
                throw new BusinessException(
                    "Template sinh XML không hợp lệ: " + MoTaLoiXml(xml) +
                    " — kiểm tra đoạn văn chứa token trong MauDeCuong.docx.");

            var conSot = Regex.Matches(xml, @"\{\{[A-Za-z0-9_]+\}\}");
            if (conSot.Count > 0)
            {
                var dsTen = new List<string>();
                foreach (Match m in conSot) { if (dsTen.Count < 5) dsTen.Add(m.Value); }
                throw new BusinessException(
                    "Template còn token chưa được điền: " + string.Join(", ", dsTen) +
                    (conSot.Count > 5 ? " … và " + (conSot.Count - 5) + " token khác" : "") + ".");
            }

            // Có phụ lục rubric: section cuối (phụ lục) để khổ ngang cho bảng rubric nhiều cột
            if (d.BaiKiemTraMau.Any(b => b.TieuChi != null && b.TieuChi.Count > 0))
            {
                int s = xml.LastIndexOf("<w:sectPr", StringComparison.Ordinal);
                int e = s < 0 ? -1 : xml.IndexOf("</w:sectPr>", s, StringComparison.Ordinal);
                if (s >= 0 && e > s)
                {
                    int moXong = xml.IndexOf('>', s) + 1;
                    string than = Regex.Replace(xml.Substring(moXong, e - moXong), @"<w:(pgSz|pgMar)\b[^>]*/>", "");
                    xml = xml.Substring(0, moXong) + KHO_NGANG + than + xml.Substring(e);
                }
            }

            entries["word/document.xml"] = Encoding.UTF8.GetBytes(xml);
            using (var ms = new MemoryStream())
            {
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
                    foreach (var kv in entries)
                    {
                        var e = zip.CreateEntry(kv.Key, CompressionLevel.Optimal);
                        using (var s = e.Open()) s.Write(kv.Value, 0, kv.Value.Length);
                    }
                return ms.ToArray();
            }
        }

        static string BienDoiXml(string xml, DeCuongXuatDTO d, bool gopRun)
        {
            if (gopRun)
                xml = Regex.Replace(xml, @"<w:p(?:\s[^>]*)?>.*?</w:p>",
                    m => ChuanHoaDoanVan(m.Value), RegexOptions.Singleline);

            xml = Regex.Replace(xml, @"\{\{\s*([A-Za-z0-9_]+)\s*\}\}", "{{$1}}");

            foreach (var kv in KhoiXml(d))
                xml = Regex.Replace(xml,
                    @"<w:p(?:\s[^>]*)?>(?:(?!</w:p>).)*\{\{" + kv.Key + @"\}\}(?:(?!</w:p>).)*</w:p>",
                    m => kv.Value, RegexOptions.Singleline);

            foreach (var kv in TokenDon(d))
                xml = xml.Replace("{{" + kv.Key + "}}", Esc(kv.Value));
            return xml;
        }

        static bool LaXmlHopLe(string xml)
        {
            try { new System.Xml.XmlDocument().LoadXml(xml); return true; }
            catch (System.Xml.XmlException) { return false; }
        }

        static string MoTaLoiXml(string xml)
        {
            try { new System.Xml.XmlDocument().LoadXml(xml); return "(không rõ)"; }
            catch (System.Xml.XmlException ex)
            {
                int pos = Math.Max(0, ex.LinePosition - 121);
                int len = Math.Min(240, xml.Length - pos);
                return "ký tự " + ex.LinePosition + ": " + ex.Message +
                       " — mảnh XML: …" + xml.Substring(pos, len) + "…";
            }
        }

        static string ChuanHoaDoanVan(string pXml)
        {
            if (!pXml.Contains("{{")) return pXml;
            if (Regex.Matches(pXml, @"<w:p[\s>]").Count > 1) return pXml;
            var runs = Regex.Matches(pXml, @"<w:r(?:\s[^>]*)?(?:(?!</w:r>).)*</w:r>", RegexOptions.Singleline);
            if (runs.Count == 0) return pXml;
            var gop = new StringBuilder();
            foreach (Match r in runs)
                foreach (Match t in Regex.Matches(r.Value, @"<w:t(?:\s[^>]*)?>(.*?)</w:t>", RegexOptions.Singleline))
                    gop.Append(t.Groups[1].Value);

            if (!gop.ToString().Contains("{{")) return pXml;

            // Token nào cũng nằm trọn trong một <w:t> thì giữ nguyên các run (giữ chữ đậm của nhãn, tab)
            int tokenNguyen = 0;
            foreach (Match t in Regex.Matches(pXml, @"<w:t(?:\s[^>]*)?>(.*?)</w:t>", RegexOptions.Singleline))
                tokenNguyen += Regex.Matches(t.Groups[1].Value, @"\{\{\s*[A-Za-z0-9_]+\s*\}\}").Count;
            if (tokenNguyen == Regex.Matches(gop.ToString(), @"\{\{\s*[A-Za-z0-9_]+\s*\}\}").Count) return pXml;

            int start = runs[0].Index;
            int end = runs[runs.Count - 1].Index + runs[runs.Count - 1].Length;
            return pXml.Substring(0, start) +
                   "<w:r><w:t xml:space=\"preserve\">" + gop + "</w:t></w:r>" +
                   pXml.Substring(end);
        }

        /* =====================================================
           TOKEN ĐƠN
           ===================================================== */
        static Dictionary<string, string> TokenDon(DeCuongXuatDTO d)
        {
            var htgd = d.HinhThucGiangDay ?? "";
            int lan = d.LanPheDuyet > 0 ? d.LanPheDuyet : 1;
            return new Dictionary<string, string>
            {
                ["TIEUDE"] = "ĐỀ CƯƠNG HỌC PHẦN: " + (d.TenMonHoc ?? "").ToUpper(),
                ["TENMON_INHOA"] = (d.TenMonHoc ?? "").ToUpper(),
                ["TENMON"] = d.TenMonHoc ?? "",
                ["TENTIENGANH"] = d.TenTiengAnh ?? "",
                ["MAHOCPHAN"] = d.MaHocPhan ?? "",
                ["MATUQUAN"] = d.MaTuQuan ?? "",
                ["KHOIKIENTHUC"] = d.KhoiKienThuc ?? "",
                ["LOAIHP"] = d.LoaiHP ?? "",
                ["DONVI"] = d.DonViPhuTrach ?? "",
                ["COTINCHI"] = d.SoTinChi + " (" + d.SoTinChiLyThuyet + "," + d.SoTinChiThucHanh + ")",
                ["TIETLT"] = (d.SoTietLyThuyet ?? 0) + " tiết",
                ["TIETTH"] = (d.SoTietTH ?? 0) + " tiết",
                ["GIOTUHOC"] = (d.SoGioTuHoc ?? 0).ToString(),
                ["TIENQUYET"] = OrNull(d.HocPhanTienQuyet),
                ["HOCTRUOC"] = OrNull(d.HocPhanHocTruoc),
                ["SONGHANH"] = OrNull(d.HocPhanSongHanh),
                ["CHECK_TRUCTIEP"] = htgd.Equals("TrucTiep", StringComparison.OrdinalIgnoreCase) ? "☒" : "☐",
                ["CHECK_TRUCTUYEN"] = htgd.Equals("TrucTuyen", StringComparison.OrdinalIgnoreCase) ? "☒" : "☐",
                ["CHECK_THAYDOI"] = htgd.Equals("ThayDoiTheoHK", StringComparison.OrdinalIgnoreCase) ? "☒" : "☐",
                ["HINHTHUCDANHGIA"] = d.HinhThucDanhGia == "Chi_CuoiKy" ? "Chỉ cuối kỳ" : "Quá trình và Cuối kỳ",
                ["MOTA"] = string.IsNullOrWhiteSpace(d.MoTaHocPhan) ? "(chưa cập nhật)" : d.MoTaHocPhan,
                ["TENKHOA"] = d.TenTruongKhoa ?? "",
                ["TENTBM"] = d.TenTBM ?? "",
                ["TENCNHP"] = d.TenCNHP ?? "",
                ["NGAYDUYET"] = d.NgayDuyet.HasValue ? d.NgayDuyet.Value.ToString("dd/MM/yyyy") : "",
                ["NGAYCAPNHAT"] = d.NgayCapNhat.HasValue ? d.NgayCapNhat.Value.ToString("dd/MM/yyyy") : "",
                ["CHECK_LANDAU"] = lan > 1 ? "☐" : "☒",
                ["CHECK_CAPNHAT"] = lan > 1 ? "☒" : "☐",
                ["LAN_CAPNHAT"] = lan > 1 ? (lan - 1).ToString() : "",
                ["PHAMVI"] = "Đề cương này được áp dụng cho chương trình đại học " + d.TenNganh + " từ " + d.KhoaHoc,
                ["HOCKYAPDUNG"] = string.IsNullOrWhiteSpace(d.HocKyApDung) ? "theo quyết định phê duyệt của TBM" : d.HocKyApDung
            };
        }

        /* =====================================================
           TOKEN KHỐI
           ===================================================== */
        static Dictionary<string, string> KhoiXml(DeCuongXuatDTO d)
        {
            var k = new Dictionary<string, string>();

            var gv = new List<List<string>> { new List<string> { "STT", "Họ và tên", "Email", "Đơn vị công tác" } };
            int stt = 1;
            foreach (var g in d.GiangViens) gv.Add(new List<string> { (stt++).ToString(), g.HoTen, g.Email ?? "", g.DonVi ?? "" });
            k["BANG_GV"] = Table(gv, new[] { 700, 3300, 2700, 2300 }, null, null, new HashSet<int> { 0, 2, 3 });

            k["BANG_MT"] = "";

            var clo = new List<List<string>> { new List<string> {
                "CĐR của CTĐT\n[1]", "CĐR học phần\n[2]",
                "Mô tả CĐR\n(Sau khi học xong học phần này, người học có khả năng) [3]",
                "Mức độ năng lực\n[4]" } };
            foreach (var c in d.CLOs)
                clo.Add(new List<string> {
                    string.IsNullOrWhiteSpace(c.MaPLOs) ? "" : c.MaPLOs,
                    c.MaCLO,
                    c.MoTa,
                    c.MucDoPLO ?? ""
                });
            k["BANG_CLO"] = Table(clo, new[] { 1300, 1300, 5200, 1200 }, null, null, new HashSet<int> { 0, 1, 3 });

            var ch = new List<List<string>> {
                new List<string> { "STT\n[1]", "Tên chương/bài\n[2]", "Chuẩn đầu ra của học phần [3]", "Lý thuyết", "TN/TH", "Tự học" } };
            int i = 1;
            foreach (var c in d.Chuongs) ch.Add(new List<string> { (i++).ToString() + ".", c.TenChuong, c.CLODapUng, c.SoTietLyThuyet.HasValue ? c.SoTietLyThuyet.Value.ToString() : "0", c.SoTietTH.HasValue ? c.SoTietTH.Value.ToString() : "0", c.SoGioTuHoc.HasValue ? c.SoGioTuHoc.Value.ToString() : "0" });
            ch.Add(new List<string> { "Tổng", GOP, GOP,
                Fmt(d.Chuongs.Sum(x => (decimal)(x.SoTietLyThuyet ?? 0))), Fmt(d.Chuongs.Sum(x => (decimal)(x.SoTietTH ?? 0))), Fmt(d.Chuongs.Sum(x => (decimal)(x.SoGioTuHoc ?? 0))) });
            k["BANG_CHUONG"] = Table(ch, new[] { 700, 3300, 2300, 1000, 900, 900 }, new HashSet<int> { ch.Count - 1 }, null,
                                     new HashSet<int> { 0, 2, 3, 4, 5 });

            var sbCT = new StringBuilder(); int chIdx = 1;
            foreach (var c in d.Chuongs)
            {
                sbCT.Append(P("Chương " + (chIdx++) + ". " + c.TenChuong, null, true));
                if (!string.IsNullOrWhiteSpace(c.NoiDungChiTiet))
                    foreach (var line in c.NoiDungChiTiet.Split('\n'))
                        if (!string.IsNullOrWhiteSpace(line)) sbCT.Append(DongNoiDung(line.Trim()));
            }
            k["DS_CHUONG_CHITIET"] = sbCT.ToString();

            var pp = new List<List<string>> { new List<string> {
                "Phương pháp giảng dạy", "Phương pháp học tập",
                "Kiến thức", "Kỹ năng cá nhân", "Kỹ năng tương tác/nhóm", "Năng lực thực hành nghề nghiệp" } };
            foreach (var p in d.PhuongPhaps) pp.Add(new List<string> { p.TenPhuongPhap, p.TenCachHoc, p.CloKienThuc, p.CloKyNangCaNhan, p.CloNhom, p.CloTuChu });
            k["BANG_PP"] = Table(pp, new[] { 1900, 2500, 1150, 1150, 1150, 1150 }, null, null, new HashSet<int> { 0, 1, 2, 3, 4, 5 });

            var dg = new List<List<string>> { new List<string> { "Hoạt động đánh giá", "Thời điểm", "Chuẩn đầu ra", "Tỉ lệ (%)", "Thang điểm/Ru-brics" } };
            var grp = new HashSet<int>();
            ThemHangDanhGia(dg, grp, d.BaiKiemTraMau);
            grp.Add(dg.Count);
            dg.Add(new List<string> { "TỔNG CỘNG HỌC PHẦN", "", "", "100", "" });
            k["BANG_DANHGIA"] = Table(dg, new[] { 2600, 1900, 1300, 900, 2300 }, grp, null, new HashSet<int> { 1, 2, 3 });

            var gt = new StringBuilder(); int s1 = 1;
            foreach (var t in d.TaiLieus.Where(t => t.LoaiTaiLieu == "GiaoTrinh")) gt.Append(P("[" + (s1++) + "] " + t.TenTaiLieu));
            var tk = new StringBuilder(); int s2 = 1;
            foreach (var t in d.TaiLieus.Where(t => t.LoaiTaiLieu == "ThamKhao")) tk.Append(P("[" + (s2++) + "] " + t.TenTaiLieu));
            var pm = new StringBuilder(); int s3 = 1;
            foreach (var t in d.TaiLieus.Where(t => t.LoaiTaiLieu == "PhanMem")) pm.Append(P("[" + (s3++) + "] " + t.TenTaiLieu));
            k["DS_TL_GT"] = gt.ToString();
            k["DS_TL_TK"] = tk.ToString();
            k["DS_TL_PM"] = pm.ToString();

            var sbPL = new StringBuilder(); int pl = 1;
            foreach (var b in d.BaiKiemTraMau.Where(b => b.TieuChi != null && b.TieuChi.Count > 0))
            {
                // Ngắt section: phần đề cương giữ khổ dọc, phụ lục sang trang mới (khổ ngang do DienTemplate đặt)
                if (pl == 1) sbPL.Append("<w:p><w:pPr><w:sectPr>" + KHO_DOC + "</w:sectPr></w:pPr></w:p>")
                                 .Append(P("PHỤ LỤC ĐỀ CƯƠNG", "Heading1"));
                sbPL.Append(P(pl + ". Rubric đánh giá " + b.TenBaiKiemTra + " (Ký hiệu: " + b.MaRubric + ")", "Heading2"));
                sbPL.Append(RubricTable(b));
                pl++;
            }
            k["DS_PHULUC"] = sbPL.ToString();

            return k;
        }

        const string KHO_DOC = "<w:pgSz w:w=\"11906\" w:h=\"16838\"/>" +
            "<w:pgMar w:top=\"1134\" w:right=\"1134\" w:bottom=\"1134\" w:left=\"1418\" w:header=\"567\" w:footer=\"567\" w:gutter=\"0\"/>";
        const string KHO_NGANG = "<w:pgSz w:w=\"16838\" w:h=\"11906\" w:orient=\"landscape\"/>" +
            "<w:pgMar w:top=\"1134\" w:right=\"1134\" w:bottom=\"1134\" w:left=\"1134\" w:header=\"567\" w:footer=\"567\" w:gutter=\"0\"/>";

        /* Dòng nội dung chi tiết: thụt lề theo cấp số mục (1.1 → cấp 1, 1.1.1 → cấp 2) */
        static string DongNoiDung(string line)
        {
            var m = Regex.Match(line, @"^(\d+(?:\.\d+)+)\.?\s");
            int cap = m.Success ? m.Groups[1].Value.Split('.').Length - 1 : 1;
            return "<w:p><w:pPr><w:spacing w:before=\"0\" w:after=\"40\"/><w:ind w:left=\"" + (cap * 425) + "\"/></w:pPr>" +
                   "<w:r><w:t xml:space=\"preserve\">" + Esc(line) + "</w:t></w:r></w:p>";
        }

        static string Roman(int n)
        {
            string[] r = { "", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X" };
            return n >= 0 && n < r.Length ? r[n] : n.ToString();
        }

        /* Các hàng kế hoạch đánh giá: mỗi nhóm một hàng đậm (tên + trọng số nhóm) rồi các bài của nhóm */
        static void ThemHangDanhGia(List<List<string>> rows, ISet<int> hangNhom, List<BaiXuatDTO> bai)
        {
            var thuTu = new List<string>();
            foreach (var b in bai) if (!thuTu.Contains(b.MaNhom)) thuTu.Add(b.MaNhom);
            foreach (var ma in thuTu)
            {
                var cua = bai.Where(x => x.MaNhom == ma).ToList();
                hangNhom.Add(rows.Count);
                rows.Add(new List<string> { cua[0].TenNhom, "", "", Fmt(cua[0].TyLeNhom), "" });
                foreach (var b in cua)
                    rows.Add(new List<string> { b.TenBaiKiemTra, b.ThoiDiem,
                        string.IsNullOrWhiteSpace(b.CLOs) ? "Không đánh giá CLO" : b.CLOs, Fmt(b.TiLePhanTram), RubricRef(b) });
            }
        }

        static string RubricRef(BaiXuatDTO b)
        {
            if (b.TieuChi == null || b.TieuChi.Count == 0)
                return "Rubric chuẩn của Khoa (bảng qui định rubric)";
            return "Rubric số " + b.MaRubric + " – Phụ lục đề cương";
        }

        static string RubricTable(BaiXuatDTO b)
        {
            var rub = new List<List<string>> { new List<string> { "STT", "Tiêu chí đánh giá", "PLO", "CLO", "Trọng số", "Điểm" } };
            decimal tongDiemBai = b.TieuChi.Sum(tc => tc.DiemToiDa);
            int stt = 1;
            foreach (var tc in b.TieuChi)
            {
                var trongSoPct = tongDiemBai > 0 ? tc.DiemToiDa / tongDiemBai * 100m : 0m;
                rub.Add(new List<string> {
                    (stt++).ToString(),
                    tc.TenTieuChi,
                    string.IsNullOrWhiteSpace(tc.MaPLOs) ? "—" : tc.MaPLOs,
                    string.IsNullOrWhiteSpace(tc.MaCLO) ? "—" : tc.MaCLO,
                    Fmt(trongSoPct) + "%",
                    Fmt(tc.DiemToiDa)
                });
            }
            rub.Add(new List<string> { "Tổng", GOP, GOP, GOP, "100%", Fmt(tongDiemBai) });
            return Table(rub, new[] { 800, 7300, 1500, 1500, 1500, 1500 }, new HashSet<int> { rub.Count - 1 }, null,
                         new HashSet<int> { 0, 2, 3, 4, 5 });
        }

        /* =====================================================
           3. FALLBACK: BUILD XML WORD TRỰC TIẾP (11 mục kiểu 9b)
           ===================================================== */
        public static byte[] TaoBytesTrucTiep(DeCuongXuatDTO d)
        {
            var htgd = d.HinhThucGiangDay ?? "";
            var sb = new StringBuilder();

            sb.Append(P("ĐỀ CƯƠNG HỌC PHẦN: " + (d.TenMonHoc ?? "").ToUpper(), "Title"));
            sb.Append(P("ĐỀ CƯƠNG CHI TIẾT", "Title"));

            sb.Append(P("1. THÔNG TIN TỔNG QUÁT", "Heading1"));
            sb.Append(P("Tên học phần (tiếng Việt): " + d.TenMonHoc + "    Tên học phần (tiếng Anh): " + d.TenTiengAnh));
            sb.Append(P("Trình độ: Đại học"));
            sb.Append(P("Mã học phần: " + d.MaHocPhan + "    Mã tự quản: " + d.MaTuQuan));
            sb.Append(P("Thuộc khối kiến thức: " + d.KhoiKienThuc + "    Loại học phần: " + d.LoaiHP));
            sb.Append(P("Đơn vị phụ trách: " + d.DonViPhuTrach));
            sb.Append(P("Số tín chỉ: " + d.SoTinChi + " (" + d.SoTinChiLyThuyet + "," + d.SoTinChiThucHanh + ")"));
            sb.Append(P("Phân bố thời gian:"));
            sb.Append(P("- Số tiết lý thuyết: " + d.SoTietLyThuyet + " tiết", null, false, true));
            sb.Append(P("- Số tiết thí nghiệm/thực hành (TN/TH): " + d.SoTietTH + " tiết", null, false, true));
            sb.Append(P("- Số giờ tự học: " + d.SoGioTuHoc + " giờ", null, false, true));
            sb.Append(P("Điều kiện tham gia học tập học phần:"));
            sb.Append(P("- Học phần tiên quyết: " + OrNull(d.HocPhanTienQuyet) + ";", null, false, true));
            sb.Append(P("- Học phần học trước: " + OrNull(d.HocPhanHocTruoc) + ";", null, false, true));
            sb.Append(P("- Học phần song hành: " + OrNull(d.HocPhanSongHanh) + ".", null, false, true));
            sb.Append(P("Hình thức giảng dạy: " +
                        (htgd.Equals("TrucTiep", StringComparison.OrdinalIgnoreCase) ? "☒" : "☐") + " Trực tiếp   " +
                        (htgd.Equals("TrucTuyen", StringComparison.OrdinalIgnoreCase) ? "☒" : "☐") + " Trực tuyến (online)   " +
                        (htgd.Equals("ThayDoiTheoHK", StringComparison.OrdinalIgnoreCase) ? "☒" : "☐") + " Thay đổi theo HK"));

            sb.Append(P("2. THÔNG TIN GIẢNG VIÊN", "Heading1"));
            var rowsGV = new List<List<string>> { new List<string> { "STT", "Họ và tên", "Email", "Đơn vị công tác" } };
            int sttGV = 1;
            foreach (var g in d.GiangViens) rowsGV.Add(new List<string> { (sttGV++).ToString() + ".", g.HoTen, g.Email, g.DonVi });
            sb.Append(Table(rowsGV, new[] { 700, 3000, 2800, 2500 }));

            sb.Append(P("3. MÔ TẢ HỌC PHẦN", "Heading1"));
            sb.Append(P(string.IsNullOrWhiteSpace(d.MoTaHocPhan) ? "(chưa cập nhật)" : d.MoTaHocPhan));

            sb.Append(P("4. CHUẨN ĐẦU RA HỌC PHẦN", "Heading1"));
            sb.Append(P("Chuẩn đầu ra (CĐR) chi tiết của học phần như sau:"));
            var rowsCLO = new List<List<string>> { new List<string> { "CĐR của CTĐT [1]", "CĐR học phần [2]", "Mô tả CĐR\n(Sau khi học xong học phần này, người học có khả năng) [3]", "Mức độ năng lực [4]" } };
            foreach (var c in d.CLOs) rowsCLO.Add(new List<string> { c.MaPLOs ?? "", c.MaCLO, c.MoTa, c.MucDoPLO ?? "" });
            sb.Append(Table(rowsCLO, new[] { 1400, 1400, 5000, 1200 }));

            sb.Append(P("5. NỘI DUNG HỌC PHẦN", "Heading1"));
            sb.Append(P("5.1. Phân bố thời gian tổng quát", "Heading2"));
            var rowsCH = new List<List<string>> { new List<string> { "STT", "Tên chương/bài", "CĐR đáp ứng", "Lý thuyết", "TN/TH", "Tự học" } };
            int iCH = 1;
            foreach (var c in d.Chuongs) rowsCH.Add(new List<string> { (iCH++).ToString() + ".", c.TenChuong, c.CLODapUng, c.SoTietLyThuyet.HasValue ? c.SoTietLyThuyet.Value.ToString() : "0", c.SoTietTH.HasValue ? c.SoTietTH.Value.ToString() : "0", c.SoGioTuHoc.HasValue ? c.SoGioTuHoc.Value.ToString() : "0" });
            rowsCH.Add(new List<string> { "Tổng", "Tổng", "Tổng",
                Fmt(d.Chuongs.Sum(x => (decimal)(x.SoTietLyThuyet ?? 0))), Fmt(d.Chuongs.Sum(x => (decimal)(x.SoTietTH ?? 0))), Fmt(d.Chuongs.Sum(x => (decimal)(x.SoGioTuHoc ?? 0))) });
            sb.Append(Table(rowsCH, new[] { 700, 3100, 2200, 1000, 1000, 1000 }, new HashSet<int> { rowsCH.Count - 1 }));

            sb.Append(P("5.2. Nội dung chi tiết", "Heading2"));
            int chIdx2 = 1;
            foreach (var c in d.Chuongs)
            {
                sb.Append(P("Chương " + (chIdx2++) + ". " + c.TenChuong, null, true));
                if (!string.IsNullOrWhiteSpace(c.NoiDungChiTiet))
                    foreach (var line in c.NoiDungChiTiet.Split('\n'))
                        if (!string.IsNullOrWhiteSpace(line)) sb.Append(P(line.Trim(), null, false, true));
            }

            sb.Append(P("6. PHƯƠNG PHÁP DẠY VÀ HỌC", "Heading1"));
            var rowsPP = new List<List<string>> { new List<string> { "Phương pháp giảng dạy", "Phương pháp học tập", "Kiến thức", "Kỹ năng cá nhân", "Kỹ năng tương tác/nhóm", "Năng lực thực hành nghề nghiệp" } };
            foreach (var p in d.PhuongPhaps) rowsPP.Add(new List<string> { p.TenPhuongPhap, p.TenCachHoc, p.CloKienThuc, p.CloKyNangCaNhan, p.CloNhom, p.CloTuChu });
            sb.Append(Table(rowsPP, new[] { 2200, 2600, 1100, 1100, 1100, 900 }));

            sb.Append(P("7. ĐÁNH GIÁ HỌC PHẦN", "Heading1"));
            sb.Append(P("- Thang điểm đánh giá: 10/10", null, false, true));
            sb.Append(P("- Kế hoạch đánh giá học phần cụ thể như sau:", null, false, true));
            var rowsDG = new List<List<string>> { new List<string> { "Hoạt động đánh giá", "Thời điểm", "Chuẩn đầu ra", "Tỉ lệ (%)", "Thang điểm/Ru-brics" } };
            var groupIdx = new HashSet<int>();
            ThemHangDanhGia(rowsDG, groupIdx, d.BaiKiemTraMau);
            groupIdx.Add(rowsDG.Count);
            rowsDG.Add(new List<string> { "TỔNG CỘNG HỌC PHẦN", "", "", "100", "" });
            sb.Append(Table(rowsDG, new[] { 3300, 1900, 2600, 700, 700 }, groupIdx));

            sb.Append(P("8. NGUỒN HỌC LIỆU", "Heading1"));
            sb.Append(P("8.1. Sách, giáo trình chính:", "Heading2"));
            int so = 1; foreach (var t in d.TaiLieus) if (t.LoaiTaiLieu == "GiaoTrinh") sb.Append(P("[" + (so++) + "] " + t.TenTaiLieu));
            sb.Append(P("8.2. Tài liệu tham khảo:", "Heading2"));
            so = 1; foreach (var t in d.TaiLieus) if (t.LoaiTaiLieu == "ThamKhao") sb.Append(P("[" + (so++) + "] " + t.TenTaiLieu));
            sb.Append(P("8.3. Phần mềm:", "Heading2"));
            so = 1; foreach (var t in d.TaiLieus) if (t.LoaiTaiLieu == "PhanMem") sb.Append(P("[" + (so++) + "] " + t.TenTaiLieu));

            sb.Append(P("9. QUY ĐỊNH CỦA HỌC PHẦN", "Heading1"));
            sb.Append(P("Người học có nhiệm vụ:"));
            sb.Append(P("- Tham dự trên 75% giờ học lý thuyết;", null, false, true));
            sb.Append(P("- Chủ động lên kế hoạch học tập, đọc tài liệu trước, ôn tập và tự kiểm tra kiến thức;", null, false, true));
            sb.Append(P("- Tích cực tham gia thảo luận, trình bày, vấn đáp và hoạt động nhóm;", null, false, true));
            sb.Append(P("- Hoàn thành đầy đủ, trung thực các bài tập cá nhân, bài tập nhóm theo yêu cầu;", null, false, true));
            sb.Append(P("- Dự kiểm tra trên lớp (nếu có) và thi cuối học phần.", null, false, true));

            sb.Append(P("10. HƯỚNG DẪN THỰC HIỆN", "Heading1"));
            sb.Append(P("- Phạm vi áp dụng: Đề cương này được áp dụng cho chương trình đại học " + d.TenNganh + " từ " + d.KhoaHoc + ";", null, false, true));
            sb.Append(P("- Áp dụng từ học kỳ: " + (string.IsNullOrWhiteSpace(d.HocKyApDung) ? "theo quyết định phê duyệt của TBM" : d.HocKyApDung) + ";", null, false, true));
            sb.Append(P("- Giảng viên: sử dụng đề cương này làm cơ sở chuẩn bị bài giảng, lên kế hoạch giảng dạy và đánh giá kết quả học tập;", null, false, true));
            sb.Append(P("- Người học: dùng đề cương làm cơ sở nắm thông tin chi tiết và xác định phương pháp học tập phù hợp.", null, false, true));

            sb.Append(P("11. PHÊ DUYỆT", "Heading1"));
            int lan = d.LanPheDuyet > 0 ? d.LanPheDuyet : 1;
            sb.Append(P(lan > 1
                ? "☐ Phê duyệt lần đầu    ☒ Bản cập nhật lần thứ: " + (lan - 1)
                : "☒ Phê duyệt lần đầu    ☐ Bản cập nhật lần thứ:"));
            sb.Append(P("Ngày phê duyệt: " + (d.NgayDuyet.HasValue ? d.NgayDuyet.Value.ToString("dd/MM/yyyy") : "") +
                        "    Ngày cập nhật: " + (d.NgayCapNhat.HasValue ? d.NgayCapNhat.Value.ToString("dd/MM/yyyy") : "")));
            sb.Append(Table(new List<List<string>> {
                new List<string> { "Trưởng khoa", "Trưởng bộ môn", "Chủ nhiệm học phần" },
                new List<string> { string.IsNullOrWhiteSpace(d.TenTruongKhoa) ? "(ký, ghi họ tên)" : d.TenTruongKhoa,
                                   string.IsNullOrWhiteSpace(d.TenTBM) ? "(ký, ghi họ tên)" : d.TenTBM,
                                   string.IsNullOrWhiteSpace(d.TenCNHP) ? "(ký, ghi họ tên)" : d.TenCNHP }
            }, new[] { 3000, 3000, 3000 }, null, new HashSet<int> { 0, 1 }));

            var baiCoRubric = d.BaiKiemTraMau.Where(b => b.TieuChi != null && b.TieuChi.Count > 0).ToList();
            if (baiCoRubric.Count > 0)
            {
                sb.Append(PageBreak());
                sb.Append(P("PHỤ LỤC ĐỀ CƯƠNG", "Heading1"));
                int pl = 1;
                foreach (var b in baiCoRubric)
                {
                    sb.Append(P(pl + ". Rubric đánh giá " + b.TenBaiKiemTra + " (Ký hiệu: " + b.MaRubric + ")", "Heading2"));
                    sb.Append(RubricTable(b));
                    pl++;
                }
            }

            return DongGoiDocx(sb.ToString());
        }

        /* ---------- TIỆN ÍCH ---------- */
        static string OrNull(string s) { return string.IsNullOrWhiteSpace(s) ? "Không" : s; }
        static string Fmt(decimal v) { return v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture); }
        static string Esc(string s) { return (s ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;"); }
        static string PageBreak() { return "<w:p><w:r><w:br w:type=\"page\"/></w:r></w:p>"; }

        static string P(string text, string style = null, bool bold = false, bool indent = false, string align = null)
        {
            return "<w:p>" +
                   ((style != null || indent || align != null)
                      ? "<w:pPr>" + (style != null ? "<w:pStyle w:val=\"" + style + "\"/>" : "") +
                        (indent ? "<w:ind w:left=\"360\"/>" : "") +
                        (align != null ? "<w:jc w:val=\"" + align + "\"/>" : "") + "</w:pPr>" : "") +
                   "<w:r>" + (bold ? "<w:rPr><w:b/></w:rPr>" : "") +
                   "<w:t xml:space=\"preserve\">" + Esc(text) + "</w:t></w:r></w:p>";
        }

        /* Ô có nội dung GOP được gộp vào ô bên trái (gridSpan) */
        const string GOP = "\u0001GOP";

        static string Table(List<List<string>> allRows, int[] widths = null,
                            HashSet<int> boldShadeRows = null, HashSet<int> centerRows = null,
                            HashSet<int> centerCols = null)
        {
            if (allRows == null || allRows.Count == 0) return "";
            int cols = allRows[0].Count;
            var sb = new StringBuilder("<w:tbl><w:tblPr><w:tblStyle w:val=\"TableGrid\"/><w:tblW w:w=\"5000\" w:type=\"pct\"/></w:tblPr><w:tblGrid>");
            if (widths != null && widths.Length == cols)
                foreach (var w in widths) sb.Append("<w:gridCol w:w=\"" + w + "\"/>");
            else
                for (int c = 0; c < cols; c++) sb.Append("<w:gridCol w:w=\"1800\"/>");
            sb.Append("</w:tblGrid>");
            for (int i = 0; i < allRows.Count; i++)
            {
                bool header = (i == 0);
                bool group = boldShadeRows != null && boldShadeRows.Contains(i);
                bool center = header || (centerRows != null && centerRows.Contains(i));
                sb.Append("<w:tr>");
                sb.Append(header ? "<w:trPr><w:cantSplit/><w:tblHeader/></w:trPr>" : "<w:trPr><w:cantSplit/></w:trPr>");
                var row = allRows[i];
                for (int c = 0; c < row.Count; c++)
                {
                    if (row[c] == GOP) continue;
                    var txt = row[c];
                    int span = 1;
                    while (c + span < row.Count && row[c + span] == GOP) span++;
                    sb.Append("<w:tc><w:tcPr>");
                    if (widths != null && widths.Length == cols)
                        sb.Append("<w:tcW w:w=\"" + widths.Skip(c).Take(span).Sum() + "\" w:type=\"dxa\"/>");
                    if (span > 1) sb.Append("<w:gridSpan w:val=\"" + span + "\"/>");
                    sb.Append("<w:vAlign w:val=\"center\"/></w:tcPr>");
                    bool giua = center || span > 1 || (centerCols != null && centerCols.Contains(c));
                    foreach (var line in (txt ?? "").Split('\n'))
                    {
                        sb.Append("<w:p><w:pPr><w:spacing w:before=\"40\" w:after=\"40\" w:line=\"264\" w:lineRule=\"auto\"/>");
                        sb.Append(giua ? "<w:jc w:val=\"center\"/>" : "<w:jc w:val=\"left\"/>");
                        sb.Append("</w:pPr><w:r><w:rPr>");
                        if (header || group) sb.Append("<w:b/>");
                        sb.Append("<w:sz w:val=\"24\"/><w:szCs w:val=\"24\"/></w:rPr>");
                        sb.Append("<w:t xml:space=\"preserve\">" + Esc(line) + "</w:t></w:r></w:p>");
                    }
                    sb.Append("</w:tc>");
                }
                sb.Append("</w:tr>");
            }
            sb.Append("</w:tbl>");
            return sb.ToString();
        }

        static byte[] DongGoiDocx(string bodyXml)
        {
            string document = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:body>" + bodyXml +
                "<w:sectPr><w:pgSz w:w=\"11906\" w:h=\"16838\"/><w:pgMar w:top=\"1134\" w:right=\"1134\" w:bottom=\"1134\" w:left=\"1440\" w:header=\"708\" w:footer=\"708\" w:gutter=\"0\"/></w:sectPr>" +
                "</w:body></w:document>";
            const string contentTypes = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/><Override PartName=\"/word/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml\"/></Types>";
            const string rels = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/></Relationships>";
            const string docRels = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/></Relationships>";
            const string styles = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<w:styles xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
                "<w:docDefaults><w:rPrDefault><w:rPr>" +
                "<w:rFonts w:ascii=\"Times New Roman\" w:hAnsi=\"Times New Roman\" w:cs=\"Times New Roman\"/>" +
                "<w:sz w:val=\"26\"/><w:szCs w:val=\"26\"/></w:rPr></w:rPrDefault>" +
                "<w:pPrDefault><w:pPr><w:spacing w:after=\"120\" w:line=\"276\" w:lineRule=\"auto\"/></w:pPr></w:pPrDefault>" +
                "</w:docDefaults>" +
                "<w:style w:type=\"paragraph\" w:default=\"1\" w:styleId=\"Normal\"><w:name w:val=\"Normal\"/></w:style>" +
                "<w:style w:type=\"paragraph\" w:styleId=\"Title\"><w:name w:val=\"Title\"/><w:basedOn w:val=\"Normal\"/>" +
                "<w:pPr><w:jc w:val=\"center\"/><w:spacing w:after=\"60\"/></w:pPr><w:rPr><w:b/><w:sz w:val=\"28\"/></w:rPr></w:style>" +
                "<w:style w:type=\"paragraph\" w:styleId=\"Heading1\"><w:name w:val=\"heading 1\"/><w:basedOn w:val=\"Normal\"/>" +
                "<w:pPr><w:keepNext/><w:spacing w:before=\"240\" w:after=\"120\"/><w:outlineLvl w:val=\"0\"/></w:pPr><w:rPr><w:b/><w:sz w:val=\"26\"/></w:rPr></w:style>" +
                "<w:style w:type=\"paragraph\" w:styleId=\"Heading2\"><w:name w:val=\"heading 2\"/><w:basedOn w:val=\"Normal\"/>" +
                "<w:pPr><w:keepNext/><w:spacing w:before=\"180\" w:after=\"100\"/><w:outlineLvl w:val=\"1\"/></w:pPr><w:rPr><w:b/><w:sz w:val=\"26\"/></w:rPr></w:style>" +
                "<w:style w:type=\"table\" w:styleId=\"TableGrid\"><w:name w:val=\"Table Grid\"/><w:tblPr><w:tblBorders>" +
                "<w:top w:val=\"single\" w:sz=\"4\"/><w:left w:val=\"single\" w:sz=\"4\"/><w:bottom w:val=\"single\" w:sz=\"4\"/><w:right w:val=\"single\" w:sz=\"4\"/>" +
                "<w:insideH w:val=\"single\" w:sz=\"4\"/><w:insideV w:val=\"single\" w:sz=\"4\"/></w:tblBorders></w:tblPr></w:style>" +
                "</w:styles>";

            using (var ms = new MemoryStream())
            {
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
                {
                    Them(zip, "[Content_Types].xml", contentTypes);
                    Them(zip, "_rels/.rels", rels);
                    Them(zip, "word/document.xml", document);
                    Them(zip, "word/_rels/document.xml.rels", docRels);
                    Them(zip, "word/styles.xml", styles);
                }
                return ms.ToArray();
            }
        }

        static void Them(ZipArchive zip, string ten, string xml)
        {
            var e = zip.CreateEntry(ten, CompressionLevel.Optimal);
            using (var s = e.Open())
            using (var w = new StreamWriter(s, new UTF8Encoding(false))) w.Write(xml);
        }
    }
}