using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories
{
    /// <summary>Đợt thi tập trung trắc nghiệm. Logic nằm ở các sp_DotThi_*; lớp này chỉ gọi thủ tục.</summary>
    public class DotThiRepository : BaseRepository
    {
        private DataSet Doc(string sp, params SqlParameter[] ps)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(sp, conn) { CommandType = CommandType.StoredProcedure, CommandTimeout = 120 })
            {
                cmd.Parameters.AddRange(ps);
                var ds = new DataSet();
                try { new SqlDataAdapter(cmd).Fill(ds); }
                catch (SqlException ex) when (ex.Number >= 50000) { throw new BusinessException(ex.Message); }
                return ds;
            }
        }

        public DataTable DanhSach(int nguoiDungId, int trangThaiTu)
            => Doc("sp_DotThi_DanhSach", new SqlParameter("@NguoiDungId", nguoiDungId), new SqlParameter("@TrangThaiTu", trangThaiTu)).Tables[0];

        public DataTable DanhSachHinhThuc(int nguoiDungId)
            => Doc("sp_HocPhan_DanhSachHinhThucThi", new SqlParameter("@NguoiDungId", nguoiDungId)).Tables[0];

        public DataTable UngVien(int nguoiDungId)
            => Doc("sp_DotThi_UngVien", new SqlParameter("@NguoiDungId", nguoiDungId)).Tables[0];

        public int Tao(int nguoiDungId, int hocPhanId, int hocKyId, string tenDot)
        {
            var t = Doc("sp_DotThi_Tao", new SqlParameter("@NguoiDungId", nguoiDungId), new SqlParameter("@HocPhanId", hocPhanId),
                new SqlParameter("@HocKyId", hocKyId), new SqlParameter("@TenDot", (object)tenDot ?? ""));
            return System.Convert.ToInt32(t.Tables[0].Rows[0][0]);
        }

        /// <summary>6 bảng: Dau, ThangDiem, Lop, ThongKeCLO, LichSu, CamThi.</summary>
        public DataSet ChiTiet(int dotThiId, int nguoiDungId)
            => Doc("sp_DotThi_ChiTiet", new SqlParameter("@DotThiId", dotThiId), new SqlParameter("@NguoiDungId", nguoiDungId));

        /// <summary>2 bảng: theo sinh viên, theo sinh viên x CLO.</summary>
        public DataSet KetQuaTongHop(int dotThiId, int nguoiDungId)
            => Doc("sp_DotThi_KetQuaTongHop", new SqlParameter("@DotThiId", dotThiId), new SqlParameter("@NguoiDungId", nguoiDungId));

        public void LuuThangDiem(int dotThiId, int nguoiDungId, string json)
            => Doc("sp_DotThi_LuuThangDiem", P(dotThiId, nguoiDungId, new SqlParameter("@Json", json)));

        public int NhapDiem(int dotThiId, int nguoiDungId, string json)
            => System.Convert.ToInt32(Doc("sp_DotThi_NhapDiem", P(dotThiId, nguoiDungId, new SqlParameter("@Json", json))).Tables[0].Rows[0][0]);

        /// <summary>3 bảng (không cần đợt): thông tin học phần/học kỳ, CLO, sinh viên các lớp — dùng kiểm tra cột Lớp học phần trước khi tạo đợt.</summary>
        public DataSet MauHocPhan(int nguoiDungId, int hocPhanId, int hocKyId)
            => Doc("sp_DotThi_MauHocPhan", new SqlParameter("@NguoiDungId", nguoiDungId),
                new SqlParameter("@HocPhanId", hocPhanId), new SqlParameter("@HocKyId", hocKyId));

        public DataTable DanhSachSV(int dotThiId, int nguoiDungId)
            => Doc("sp_DotThi_DanhSachSV", P(dotThiId, nguoiDungId)).Tables[0];

        public void LuuCamThi(int dotThiId, int nguoiDungId, string json)
            => Doc("sp_DotThi_LuuCamThi", P(dotThiId, nguoiDungId, new SqlParameter("@Json", json)));

        public void GuiTBM(int dotThiId, int nguoiDungId, string ghiChu)
            => Doc("sp_DotThi_GuiTBM", P(dotThiId, nguoiDungId, new SqlParameter("@GhiChu", (object)ghiChu ?? System.DBNull.Value)));

        public void RutLai(int dotThiId, int nguoiDungId) => Doc("sp_DotThi_RutLai", P(dotThiId, nguoiDungId));

        public void Xoa(int dotThiId, int nguoiDungId) => Doc("sp_DotThi_Xoa", P(dotThiId, nguoiDungId));

        public void TBMDuyet(int dotThiId, int nguoiDungId, string ghiChu)
            => Doc("sp_DotThi_TBM_Duyet", P(dotThiId, nguoiDungId, new SqlParameter("@GhiChu", (object)ghiChu ?? System.DBNull.Value)));

        public void TBMTuChoi(int dotThiId, int nguoiDungId, string lyDo)
            => Doc("sp_DotThi_TBM_TuChoi", P(dotThiId, nguoiDungId, new SqlParameter("@LyDo", (object)lyDo ?? "")));

        public void BCNCongBo(int dotThiId, int nguoiDungId, string ghiChu)
            => Doc("sp_DotThi_BCN_CongBo", P(dotThiId, nguoiDungId, new SqlParameter("@GhiChu", (object)ghiChu ?? System.DBNull.Value)));

        public void BCNTuChoi(int dotThiId, int nguoiDungId, string lyDo)
            => Doc("sp_DotThi_BCN_TuChoi", P(dotThiId, nguoiDungId, new SqlParameter("@LyDo", (object)lyDo ?? "")));

        private static SqlParameter[] P(int dotThiId, int nguoiDungId, params SqlParameter[] them)
        {
            var ds = new System.Collections.Generic.List<SqlParameter> { new SqlParameter("@DotThiId", dotThiId), new SqlParameter("@NguoiDungId", nguoiDungId) };
            ds.AddRange(them);
            return ds.ToArray();
        }
    }
}
