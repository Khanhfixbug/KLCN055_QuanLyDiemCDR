using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories
{
    public class DuyetRepository
    {
        // Hàm đọc cột an toàn (tránh lỗi Column not found nếu DB thiếu cột)
        private static object LayCot(DataRow r, params string[] tenCot)
        {
            foreach (var t in tenCot)
            {
                if (r.Table.Columns.Contains(t)) return r[t];
            }
            return DBNull.Value;
        }

        // Mã HP và CTĐT của đề cương (mã học phần chỉ duy nhất trong một CTĐT nên trang chọn đề cương theo DeCuongId)
        private static void LayMaCuaDeCuong(int deCuongId, out string maHP, out string maCTDT)
        {
            var dt = DbHelper.Sql(@"SELECT hp.MaHocPhan, c.MaCTDT FROM DeCuongHocPhan dc
                                    JOIN HocPhan hp ON hp.HocPhanId = dc.HocPhanId
                                    JOIN ChuongTrinhDaoTao c ON c.CTDTId = hp.CTDTId
                                    WHERE dc.DeCuongId = @dc", new SqlParameter("@dc", deCuongId));
            if (dt.Rows.Count == 0) throw new Exception("Không tìm thấy đề cương.");
            maHP = dt.Rows[0]["MaHocPhan"].ToString();
            maCTDT = dt.Rows[0]["MaCTDT"].ToString();
        }

        /* ================= 1. DUYỆT ĐỀ CƯƠNG ================= */
        public List<DeCuongDuyetDto> LayDanhSachDeCuong(int nd, string trangThai)
        {
            var kq = new List<DeCuongDuyetDto>();
            foreach (DataRow r in DbHelper.Proc("sp_TBM_DanhSachDeCuongDuyet",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@TrangThai", DbHelper.O(trangThai))).Rows)
            {
                kq.Add(new DeCuongDuyetDto
                {
                    MaHocPhan = DbHelper.S(r["MaHocPhan"]),
                    TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                    TrangThai = DbHelper.S(r["TrangThai"]),
                    LanPheDuyet = DbHelper.I(LayCot(r, "LanPheDuyet")),
                    CNHPLap = DbHelper.S(LayCot(r, "CNHPLap")),
                    NguoiDuyet = DbHelper.S(LayCot(r, "NguoiDuyet")),
                    NgayDuyet = LayCot(r, "NgayDuyet") as DateTime?,
                    // Đọc an toàn cả 2 tên cột lý do từ chối
                    LyDoTuChoi = DbHelper.S(LayCot(r, "LyDoTuChoi", "GhiChuTuChoi")),
                    DeCuongId = Convert.ToInt32(r["DeCuongId"]),
                    MaCTDT = DbHelper.S(LayCot(r, "MaCTDT")),
                    TenCTDT = DbHelper.S(LayCot(r, "TenCTDT"))
                });
            }
            return kq;
        }

        public void DuyetDeCuong(int nd, int deCuongId, string ghiChu)
        {
            DbHelper.Exec("sp_TBM_DuyetDeCuong",
                new SqlParameter("@DeCuongId", deCuongId),
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@GhiChu", DbHelper.O(ghiChu)),
                new SqlParameter("@ApDungTuHocKy", DBNull.Value));
        }

        public void TuChoiDeCuong(int nd, int deCuongId, string lyDo)
        {
            DbHelper.Exec("sp_TBM_TuChoiDeCuong",
                new SqlParameter("@DeCuongId", deCuongId),
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@LyDo", lyDo));
        }

        public DeCuongChiTietDto LayChiTietDeCuong(int nd, int deCuongId)
        {
            string maHP, maCTDT;
            LayMaCuaDeCuong(deCuongId, out maHP, out maCTDT);
            var ds = DbHelper.ProcDataSet("sp_TBM_ChiTietDeCuongDuyet",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@MaHocPhan", maHP),
                new SqlParameter("@MaCTDT", maCTDT));

            return new DeCuongChiTietDto
            {
                ThongTin = ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable(),
                MucTieu = ds.Tables.Count > 1 ? ds.Tables[1] : new DataTable(),
                CLO = ds.Tables.Count > 2 ? ds.Tables[2] : new DataTable(),
                Chuong = ds.Tables.Count > 3 ? ds.Tables[3] : new DataTable(),
                PhuongPhap = ds.Tables.Count > 4 ? ds.Tables[4] : new DataTable(),
                TaiLieu = ds.Tables.Count > 5 ? ds.Tables[5] : new DataTable(),
                DanhGia = ds.Tables.Count > 6 ? ds.Tables[6] : new DataTable(),
                LichSu = ds.Tables.Count > 7 ? ds.Tables[7] : new DataTable()
            };
        }

        /* ================= 2. KÝ DUYỆT ĐIỂM ================= */
        public List<LopKyDuyetDto> LayDanhSachLop(int nd)
        {
            var kq = new List<LopKyDuyetDto>();
            foreach (DataRow r in DbHelper.Proc("sp_TBM_DanhSachLopKyDuyet",
                new SqlParameter("@NguoiDungId", nd)).Rows)
            {
                kq.Add(new LopKyDuyetDto
                {
                    LopHocPhanId = Convert.ToInt32(r["LopHocPhanId"]),
                    MaLopHP = DbHelper.S(r["MaLopHP"]),
                    TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                    // Đọc an toàn: ưu tiên TrangThaiDuyetDiem (gốc), fallback TrangThaiDiem
                    TrangThaiDuyetDiem = Convert.ToInt32(LayCot(r, "TrangThaiDuyetDiem", "TrangThaiDiem"))
                });
            }
            return kq;
        }

        public List<LichSuKyDuyetDto> LayLichSu(int lopId)
        {
            var kq = new List<LichSuKyDuyetDto>();
            foreach (DataRow r in DbHelper.Proc("sp_TBM_LichSuKyDuyet",
                new SqlParameter("@LopHocPhanId", lopId)).Rows)
            {
                kq.Add(new LichSuKyDuyetDto
                {
                    Buoc = Convert.ToInt32(r["Buoc"]),
                    HanhDong = DbHelper.S(r["HanhDong"]),
                    GhiChu = DbHelper.S(r["GhiChu"]),
                    NgayThucHien = r["NgayThucHien"] as DateTime?,
                    HoTen = DbHelper.S(r["HoTen"])
                });
            }
            return kq;
        }

        public void KyDuyetDiem(int nd, int lopId, string ghiChu)
        {
            // Khớp với sp_TBM_KyDuyetDiem trong SQL (tham số @LopHocPhanId đứng trước)
            DbHelper.Exec("sp_TBM_KyDuyetDiem",
                new SqlParameter("@LopHocPhanId", lopId),
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@GhiChu", DbHelper.O(ghiChu)));
        }

        public void TuChoiDiem(int nd, int lopId, string lyDo)
        {
            // 👈 KHỚP VỚI SQL MỚI: Tên SP là sp_TuChoiDuyetDiem (không có TBM_)
            DbHelper.Exec("sp_TuChoiDuyetDiem",
                new SqlParameter("@LopHocPhanId", lopId),
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@LyDo", lyDo));
        }
        public void GuiDeCuongLenBCN(int nd, int deCuongId, string ghiChu)
        {
            DbHelper.Exec("sp_TBM_GuiDeCuongLenBCN",
                new SqlParameter("@DeCuongId", deCuongId),
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@GhiChu", DbHelper.O(ghiChu)));
        }

        public void GuiVeCNHP(int nd, int deCuongId, string ghiChu)
        {
            DbHelper.Exec("sp_TBM_GuiVeCNHP_KhiBCNTuChoi",
                new SqlParameter("@DeCuongId", deCuongId),
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@GhiChu", DbHelper.O(ghiChu)));
        }
    }
}