using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Areas.BCN.Data;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;

namespace KLCN055_QuanLyDiemCDR.Areas.BCN.Data.Repositories
{
    public class BCNRepository
    {
        private static object LayCot(DataRow r, params string[] tenCot)
        {
            foreach (var t in tenCot) if (r.Table.Columns.Contains(t)) return r[t];
            return DBNull.Value;
        }

        /* ================= CTĐT ================= */
        public List<CTDTDto> LayCTDT_CuaKhoa(int nd)
        {
            var kq = new List<CTDTDto>();
            foreach (DataRow r in DbHelper.Proc("sp_BCN_DanhSachCTDT", new SqlParameter("@NguoiDungId", nd)).Rows)
                kq.Add(new CTDTDto
                {
                    CTDTId = Convert.ToInt32(r["CTDTId"]),
                    MaCTDT = DbHelper.S(r["MaCTDT"]),
                    TenCTDT = DbHelper.S(r["TenCTDT"]),
                    KhoaApDung = DbHelper.S(r["KhoaApDung"]),
                    NamBanHanh = Convert.ToInt32(r["NamBanHanh"]),
                    KhoaQuanLy = DbHelper.S(r["KhoaQuanLy"]),
                    SoPLO = Convert.ToInt32(r["SoPLO"]),
                    SoHocPhan = Convert.ToInt32(r["SoHocPhan"]),
                    DaKhoa = DbHelper.B(LayCot(r, "DaKhoa"))
                });
            return kq;
        }

        public void ThemCTDT(int nd, string ma, string ten, string khoaApDung, int nam, string maKhoa, int soPLO)
        {
            DbHelper.Exec("sp_BCN_ThemCTDT",
                new SqlParameter("@NguoiDungId", nd), new SqlParameter("@MaCTDT", ma),
                new SqlParameter("@TenCTDT", ten), new SqlParameter("@KhoaApDung", khoaApDung),
                new SqlParameter("@NamBanHanh", nam), new SqlParameter("@MaKhoaQuanLy", maKhoa),
                new SqlParameter("@SoPLO", soPLO));
        }

        public void XoaCTDT(int nd, string ma)
        {
            DbHelper.Exec("sp_BCN_XoaCTDT",
                new SqlParameter("@NguoiDungId", nd), new SqlParameter("@MaCTDT", ma));
        }

        /// <summary>Khóa/mở khóa CTĐT — khóa rồi thì không ai thêm/sửa/xóa học phần, ma trận PLO, phân bộ môn trong CTĐT đó được nữa.</summary>
        public void KhoaMoCTDT(int nd, string maCTDT, bool khoa)
        {
            DbHelper.Exec("sp_BCN_KhoaMoCTDT",
                new SqlParameter("@NguoiDungId", nd), new SqlParameter("@MaCTDT", maCTDT), new SqlParameter("@Khoa", khoa));
        }

        public string LayMaKhoa(int nd)
        {
            var dt = DbHelper.Sql("SELECT MaKhoa FROM Khoa WHERE KhoaId=(SELECT KhoaId FROM NguoiDung WHERE NguoiDungId=@nd)",
                new SqlParameter("@nd", nd));
            return dt.Rows.Count > 0 ? dt.Rows[0][0].ToString() : "KHCNTT";
        }

        /* ================= HỌC PHẦN ================= */
        public void ThemHocPhan(int nd, string maCTDT, int thuTu, string maHP, string maTQ, string ten,
            string khoi, int tc, string loai, bool cotLoi, int? boMonId, int? lt, int? th, string maKhoa)
        {
            DbHelper.Exec("sp_TBM_ThemHocPhan",
                new SqlParameter("@NguoiDungId", nd), new SqlParameter("@MaCTDT", maCTDT),
                new SqlParameter("@ThuTu", thuTu), new SqlParameter("@MaHocPhan", maHP),
                new SqlParameter("@MaTuQuan", maTQ), new SqlParameter("@TenMonHoc", ten),
                new SqlParameter("@KhoiKienThuc", khoi), new SqlParameter("@SoTinChi", tc),
                new SqlParameter("@LoaiHP", loai), new SqlParameter("@LaHocPhanCotLoi", cotLoi),
                new SqlParameter("@BoMonId", DbHelper.O(boMonId)), new SqlParameter("@MaKhoaQuanLy", maKhoa),
                new SqlParameter("@SoTinChiLyThuyet", DbHelper.O(lt)), new SqlParameter("@SoTinChiThucHanh", DbHelper.O(th)));
        }

        public void SuaHocPhan(int nd, string maHP, string ten, string khoi, int? tc, int? lt, int? th,
            string loai, bool? cotLoi, int? boMonId, string maCTDT = null)
        {
            DbHelper.Exec("sp_TBM_SuaHocPhan",
                new SqlParameter("@NguoiDungId", nd), new SqlParameter("@MaHocPhan", maHP),
                new SqlParameter("@TenMonHoc", DbHelper.O(ten)), new SqlParameter("@KhoiKienThuc", DbHelper.O(khoi)),
                new SqlParameter("@SoTinChi", DbHelper.O(tc)), new SqlParameter("@LoaiHP", DbHelper.O(loai)),
                new SqlParameter("@LaHocPhanCotLoi", cotLoi), new SqlParameter("@BoMonId", DbHelper.O(boMonId)),
                new SqlParameter("@SoTinChiLyThuyet", DbHelper.O(lt)), new SqlParameter("@SoTinChiThucHanh", DbHelper.O(th)),
                new SqlParameter("@MaCTDT", DbHelper.O(maCTDT)));
        }

        public void XoaHocPhan(int nd, string maHP, string maCTDT = null)
        {
            DbHelper.Exec("sp_TBM_XoaHocPhan",
                new SqlParameter("@NguoiDungId", nd), new SqlParameter("@MaHocPhan", maHP), new SqlParameter("@MaCTDT", DbHelper.O(maCTDT)));
        }

        public void PhanBoMon(int nd, string maHP, int? boMonId, string maCTDT = null)
        {
            DbHelper.Exec("sp_BCN_PhanBoMonHocPhan",
                new SqlParameter("@NguoiDungId", nd), new SqlParameter("@MaHocPhan", maHP),
                new SqlParameter("@BoMonId", DbHelper.O(boMonId)), new SqlParameter("@MaCTDT", DbHelper.O(maCTDT)));
        }

        public void LuuCellPLO(int nd, string maHP, string maPLO, string kyHieu, string maCTDT = null)
        {
            DbHelper.Exec("sp_BCN_LuuCellPLO",
                new SqlParameter("@NguoiDungId", nd), new SqlParameter("@MaHocPhan", maHP),
                new SqlParameter("@MaPLO", maPLO), new SqlParameter("@KyHieu", DbHelper.O(kyHieu)), new SqlParameter("@MaCTDT", DbHelper.O(maCTDT)));
        }

        public DataTable NhapJson(int nd, string maCTDT, string json)
        {
            return DbHelper.Proc("sp_TBM_NhapHocPhanHangLoat",
                new SqlParameter("@NguoiDungId", nd), new SqlParameter("@MaCTDT", maCTDT),
                new SqlParameter("@Json", json));
        }

        /* ================= CLO ================= */
        public List<CLOMaTranDto> LayCLO_CuaHocPhan(string maHP, string maCTDT = null)
        {
            var kq = new List<CLOMaTranDto>();
            foreach (DataRow r in DbHelper.Proc("sp_BCN_CLO_CuaHocPhan", new SqlParameter("@MaHocPhan", maHP), new SqlParameter("@MaCTDT", DbHelper.O(maCTDT))).Rows)
                kq.Add(new CLOMaTranDto
                {
                    CLOId = Convert.ToInt32(r["CLOId"]),
                    MaCLO = DbHelper.S(r["MaCLO"]),
                    MoTa = DbHelper.S(r["MoTa"]),
                    MucNangLuc = DbHelper.I(r["MucNangLuc"]),
                    KyHieuMaTran = DbHelper.S(r["KyHieuMaTran"]),
                    NguongDatPhanTram = DbHelper.I(r["NguongDatPhanTram"]),
                    AnhXaPLO = DbHelper.S(r["AnhXaPLO"]),
                    SoTieuChiDangDung = Convert.ToInt32(r["SoTieuChiDangDung"])
                });
            return kq;
        }

        public void SinhCLOTuMaTran(int nd, string maHP, string maCTDT = null)
        {
            DbHelper.Exec("sp_BCN_SinhCLOTuMaTran",
                new SqlParameter("@NguoiDungId", nd), new SqlParameter("@MaHocPhan", maHP), new SqlParameter("@MaCTDT", DbHelper.O(maCTDT)));
        }

        /* ================= YÊU CẦU PHÊ DUYỆT ================= */
        public List<YeCauDto> LayYeCauChoDuyet(int nd, bool chiChoDuyet)
        {
            var kq = new List<YeCauDto>();
            foreach (DataRow r in DbHelper.Proc("sp_BCN_DanhSachYeCauChoDuyet",
                new SqlParameter("@NguoiDungId", nd), new SqlParameter("@ChiChoDuyet", chiChoDuyet)).Rows)
                kq.Add(new YeCauDto
                {
                    YeCauId = Convert.ToInt32(r["YeCauId"]),
                    HocPhanId = Convert.ToInt32(r["HocPhanId"]),
                    MaHocPhan = DbHelper.S(r["MaHocPhan"]),
                    TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                    TenBoMon = DbHelper.S(LayCot(r, "TenBoMon")),
                    NguoiYeCau = DbHelper.S(r["NguoiYeCau"]),
                    MoTaYeCau = DbHelper.S(r["MoTaYeCau"]),
                    TrangThai = DbHelper.S(r["TrangThai"]),
                    JsonDeXuat = DbHelper.S(LayCot(r, "JsonDeXuat")),
                    JsonMaTranPLO = DbHelper.S(LayCot(r, "JsonMaTranPLO")),
                    LyDoTuChoi = DbHelper.S(LayCot(r, "LyDoTuChoi")),
                    NguoiXuLy = DbHelper.S(LayCot(r, "NguoiXuLy")),
                    NgayTao = r["NgayTao"] as DateTime?,
                    NgayXuLy = LayCot(r, "NgayXuLy") as DateTime?
                });
            return kq;
        }

        public void PheDuyet(int yeCauId, int nd, string ghiChu)
        {
            DbHelper.Exec("sp_BCN_PheDuyetYeCauSuaHocPhan",
                new SqlParameter("@YeCauId", yeCauId), new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@GhiChu", DbHelper.O(ghiChu)));
        }

        public void TuChoi(int yeCauId, int nd, string lyDo)
        {
            DbHelper.Exec("sp_BCN_TuChoiYeCauSuaHocPhan",
                new SqlParameter("@YeCauId", yeCauId), new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@LyDo", lyDo));
        }
        public List<DeCuongBCNDto> LayDanhSachDeCuong(int nd, string trangThai)
        {
            var kq = new List<DeCuongBCNDto>();
            foreach (DataRow r in DbHelper.Proc("sp_BCN_DanhSachDeCuong",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@TrangThai", DbHelper.O(trangThai))).Rows)
                kq.Add(new DeCuongBCNDto
                {
                    DeCuongId = Convert.ToInt32(r["DeCuongId"]),
                    MaHocPhan = DbHelper.S(r["MaHocPhan"]),
                    TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                    TrangThai = DbHelper.S(r["TrangThai"]),
                    LanPheDuyet = DbHelper.I(r["LanPheDuyet"]),
                    NguoiLap = DbHelper.S(r["NguoiLap"]),
                    TBMDuyet = DbHelper.S(r["TBMDuyet"]),
                    NgayDuyet = r["NgayDuyet"] as DateTime?,
                    GhiChuTuChoi = DbHelper.S(r["GhiChuTuChoi"])
                });
            return kq;
        }
        public void DuyetDeCuong(int nd, int deCuongId, string ghiChu)
        {
            DbHelper.Exec("sp_BCN_DuyetDeCuong", new SqlParameter("@DeCuongId", deCuongId),
            new SqlParameter("@NguoiDungId", nd), new SqlParameter("@GhiChu", DbHelper.O(ghiChu)));
        }
        public void TuChoiDeCuong(int nd, int deCuongId, string lyDo)
        {
            DbHelper.Exec("sp_BCN_TuChoiDeCuong", new SqlParameter("@DeCuongId", deCuongId),
            new SqlParameter("@NguoiDungId", nd), new SqlParameter("@LyDo", lyDo));
        }
        // 1) Danh sách lớp HP của khoa (lọc theo trạng thái)
        public List<LopCongBoDto> LayDanhSachLopChoCongBo(int nd, int? trangThai)
        {
            var ds = new List<LopCongBoDto>();
            var dt = DbHelper.Sql(@"
                SELECT lhp.LopHocPhanId, lhp.MaLopHP, hp.TenMonHoc, lhp.TrangThaiDuyetDiem,
                       (SELECT TOP 1 n1.HoTen FROM LichSuDuyetDiem l1 JOIN NguoiDung n1 ON n1.NguoiDungId = l1.NguoiDungId
                        WHERE l1.LopHocPhanId = lhp.LopHocPhanId AND l1.Buoc = 1 ORDER BY l1.DuyetId DESC) AS GVGui,
                       (SELECT TOP 1 n2.HoTen FROM LichSuDuyetDiem l2 JOIN NguoiDung n2 ON n2.NguoiDungId = l2.NguoiDungId
                        WHERE l2.LopHocPhanId = lhp.LopHocPhanId AND l2.Buoc = 3 ORDER BY l2.DuyetId DESC) AS TBMKy
                FROM LopHocPhan lhp
                JOIN HocPhan hp ON hp.HocPhanId = lhp.HocPhanId
                WHERE ( (SELECT vt.TenVaiTro FROM NguoiDung n0 JOIN VaiTro vt ON vt.VaiTroId = n0.VaiTroId WHERE n0.NguoiDungId = @nd) = N'Admin'
                        OR hp.KhoaQuanLyMonHocId = (SELECT KhoaId FROM NguoiDung WHERE NguoiDungId = @nd) )
                  AND (@tt IS NULL OR lhp.TrangThaiDuyetDiem = @tt)
                ORDER BY CASE WHEN lhp.TrangThaiDuyetDiem = 3 THEN 0 ELSE 1 END, lhp.MaLopHP",
                new SqlParameter("@nd", nd),
                new SqlParameter("@tt", (object)trangThai ?? DBNull.Value));

            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new LopCongBoDto
                {
                    LopHocPhanId = Convert.ToInt32(r["LopHocPhanId"]),
                    MaLopHP = DbHelper.S(r["MaLopHP"]),
                    TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                    TrangThaiDuyetDiem = Convert.ToInt32(r["TrangThaiDuyetDiem"]),
                    GVGui = DbHelper.S(r["GVGui"]),
                    TBMKy = DbHelper.S(r["TBMKy"])
                });
            }
            return ds;
        }

        // 2) Trạng thái duyệt điểm của 1 lớp
        public int? LayTrangThaiDiem(int lopHocPhanId)
        {
            var dt = DbHelper.Sql("SELECT TrangThaiDuyetDiem FROM LopHocPhan WHERE LopHocPhanId = @lop",
                new SqlParameter("@lop", lopHocPhanId));
            if (dt.Rows.Count == 0) { return null; }
            return Convert.ToInt32(dt.Rows[0]["TrangThaiDuyetDiem"]);
        }

        // 3) Bảng điểm chi tiết (dùng chung view với bên TBM)
        public List<DiemChiTietDto> LayBangDiemChiTiet(int lopHocPhanId)
        {
            var ds = new List<DiemChiTietDto>();
            var dt = DbHelper.Sql(@"
                SELECT MaSV, HoLot, Ten, DiemQuaTrinh, DiemCuoiKy, DiemGPATongKet AS DiemTongKet,
                       GPATichLuy, KetQuaDatCDR,
                       CASE WHEN ISNULL(DiemGPATongKet, 0) >= 4.0 THEN N'Đạt' ELSE N'Không đạt' END AS KetQua
                FROM v_BangDiemGPA_LopHP
                WHERE LopHocPhanId = @lop
                ORDER BY MaSV",
                new SqlParameter("@lop", lopHocPhanId));

            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new DiemChiTietDto
                {
                    MaSV = DbHelper.S(r["MaSV"]),
                    HoLot = DbHelper.S(r["HoLot"]),
                    Ten = DbHelper.S(r["Ten"]),
                    DiemQuaTrinh = r["DiemQuaTrinh"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["DiemQuaTrinh"]),
                    DiemCuoiKy = r["DiemCuoiKy"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["DiemCuoiKy"]),
                    DiemTongKet = r["DiemTongKet"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["DiemTongKet"]),
                    GPATichLuy = r["GPATichLuy"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["GPATichLuy"]),
                    KetQuaDatCDR = DbHelper.S(r["KetQuaDatCDR"]),
                    KetQua = DbHelper.S(r["KetQua"])
                });
            }
            return ds;
        }

        // 4) Lịch sử duyệt điểm
        public List<LichSuKyDuyetDto> LayLichSuDuyetDiem(int lopHocPhanId)
        {
            var ds = new List<LichSuKyDuyetDto>();
            var dt = DbHelper.Sql(@"
                SELECT ls.Buoc, ls.HanhDong, ISNULL(ls.GhiChu, N'') AS GhiChu, ls.NgayThucHien, nd.HoTen
                FROM LichSuDuyetDiem ls
                LEFT JOIN NguoiDung nd ON nd.NguoiDungId = ls.NguoiDungId
                WHERE ls.LopHocPhanId = @lop
                ORDER BY ls.DuyetId",
                new SqlParameter("@lop", lopHocPhanId));

            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new LichSuKyDuyetDto
                {
                    Buoc = Convert.ToInt32(r["Buoc"]),
                    HanhDong = DbHelper.S(r["HanhDong"]),
                    GhiChu = DbHelper.S(r["GhiChu"]),
                    NgayThucHien = r["NgayThucHien"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["NgayThucHien"]),
                    HoTen = DbHelper.S(r["HoTen"])
                });
            }
            return ds;
        }

        // 5) Công bố / Từ chối công bố
        public void CongBoDiem(int nd, int lopHocPhanId, string ghiChu)
        {
            DbHelper.Exec("sp_BCN_CongBoDiem",
                new SqlParameter("@LopHocPhanId", lopHocPhanId),
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@GhiChu", (object)ghiChu ?? DBNull.Value));
        }

        public void TuChoiCongBoDiem(int nd, int lopHocPhanId, string lyDo)
        {
            DbHelper.Exec("sp_BCN_TuChoiCongBoDiem",
                new SqlParameter("@LopHocPhanId", lopHocPhanId),
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@LyDo", lyDo));
        }

        /* ================= PLO (chuẩn đầu ra CTĐT) ================= */
        public List<PLOBCNDto> LayDanhSachPLO(int nd, int? ctdtId)
        {
            var kq = new List<PLOBCNDto>();
            var ids = LayCTDT_CuaKhoa(nd).Select(c => c.CTDTId).ToList();
            if (ctdtId.HasValue) ids = ids.Where(i => i == ctdtId.Value).ToList();
            if (ids.Count == 0) return kq;

            string inList = string.Join(",", ids);
            var dt = DbHelper.Sql(@"
                SELECT p.PLOId, p.CTDTId, c.TenCTDT, p.MaPLO, p.NoiDungPLO,
                       p.MucDoNangLuc_CuNhan, p.MucDoNangLuc_KySu, p.ThuTu
                FROM PLO p
                JOIN ChuongTrinhDaoTao c ON c.CTDTId = p.CTDTId
                WHERE p.CTDTId IN (" + inList + @")
                ORDER BY c.NamBanHanh DESC, c.TenCTDT, p.ThuTu, p.MaPLO");

            foreach (DataRow r in dt.Rows)
                kq.Add(new PLOBCNDto
                {
                    PLOId = Convert.ToInt32(r["PLOId"]),
                    CTDTId = Convert.ToInt32(r["CTDTId"]),
                    TenCTDT = DbHelper.S(r["TenCTDT"]),
                    MaPLO = DbHelper.S(r["MaPLO"]),
                    NoiDungPLO = DbHelper.S(r["NoiDungPLO"]),
                    MucDoNangLuc_CuNhan = DbHelper.S(r["MucDoNangLuc_CuNhan"]),
                    MucDoNangLuc_KySu = DbHelper.S(r["MucDoNangLuc_KySu"]),
                    ThuTu = r["ThuTu"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["ThuTu"])
                });
            return kq;
        }

        public void CapNhatPLO(int ploId, string noiDung, string mucCN, string mucKS, int? thuTu)
        {
            DbHelper.Sql(@"UPDATE PLO
                           SET NoiDungPLO = @nd, MucDoNangLuc_CuNhan = @cn, MucDoNangLuc_KySu = @ks, ThuTu = @tt
                           WHERE PLOId = @id",
                new SqlParameter("@id", ploId),
                new SqlParameter("@nd", DbHelper.O(noiDung)),
                new SqlParameter("@cn", DbHelper.O(mucCN)),
                new SqlParameter("@ks", DbHelper.O(mucKS)),
                new SqlParameter("@tt", DbHelper.O(thuTu)));
        }


        /// <summary>Thông tin hiện tại của học phần (so với đề xuất trong yêu cầu sửa).</summary>
        public DataTable LayHocPhanHienTai(int hocPhanId)
        {
            return DbHelper.Sql(@"SELECT hp.MaHocPhan, hp.TenMonHoc, hp.MaTuQuan, hp.KhoiKienThuc, hp.SoTinChi, hp.SoTinChiLyThuyet,
                                         hp.SoTinChiThucHanh, hp.LoaiHP, hp.LaHocPhanCotLoi, c.MaCTDT
                                  FROM HocPhan hp JOIN ChuongTrinhDaoTao c ON c.CTDTId = hp.CTDTId WHERE hp.HocPhanId = @hp",
                new SqlParameter("@hp", hocPhanId));
        }

        /// <summary>Ma trận PLO hiện tại (MaPLO, KyHieu) của học phần.</summary>
        public DataTable LayMaTranPLOHienTai(int hocPhanId)
        {
            return DbHelper.Sql(@"SELECT p.MaPLO, m.KyHieu
                                  FROM PLO p JOIN HocPhan hp ON hp.CTDTId = p.CTDTId
                                  LEFT JOIN MaTran_HocPhan_PLO m ON m.PLOId = p.PLOId AND m.HocPhanId = hp.HocPhanId
                                  WHERE hp.HocPhanId = @hp ORDER BY p.ThuTu, p.MaPLO",
                new SqlParameter("@hp", hocPhanId));
        }

        /// <summary>Số việc đang chờ BCN Khoa của khoa mình: đề cương chờ duyệt, yêu cầu sửa học phần chờ duyệt,
        /// lớp TBM đã duyệt chờ công bố điểm (TrangThaiDuyetDiem = 3).</summary>
        public CanhBaoDuyetDto LayCanhBaoDuyet(int nd)
        {
            const string dkKhoa = "dbo.ufn_LaBCNKhoaCuaKhoa(@nd, hp.KhoaQuanLyMonHocId) = 1";
            Func<string, int> dem = sql => Convert.ToInt32(DbHelper.Sql(sql, new SqlParameter("@nd", nd)).Rows[0][0]);
            return new CanhBaoDuyetDto
            {
                SoDeCuong = dem(@"SELECT COUNT(*) FROM DeCuongHocPhan dc JOIN HocPhan hp ON hp.HocPhanId = dc.HocPhanId
                                  WHERE dc.TrangThai = N'ChoDuyetBCN' AND " + dkKhoa),
                SoYeuCauSua = dem(@"SELECT COUNT(*) FROM YeCauPheDuyetHocPhan yc JOIN HocPhan hp ON hp.HocPhanId = yc.HocPhanId
                                    WHERE yc.TrangThai = N'ChoPheDuyet' AND " + dkKhoa),
                SoLopDiem = dem(@"SELECT COUNT(*) FROM LopHocPhan lhp JOIN HocPhan hp ON hp.HocPhanId = lhp.HocPhanId
                                  WHERE lhp.TrangThaiDuyetDiem = 3 AND " + dkKhoa)
            };
        }
    }
}
