using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Data;
namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories
{
    public class LopHocPhanImportRepository
    {
        private static SqlConnection MoKetNoi()
        {
            // Thay bằng đúng tên hàm trong DBConnection.cs của bạn
            return new SqlConnection(DbHelper.ConnStr);
        }

        /* Quyền + bộ môn của người đăng nhập */
        public ImportQuyenDto LayQuyen(int nguoiDungId)
        {
            var q = new ImportQuyenDto();

            using (var cn = MoKetNoi())
            {
                cn.Open();

                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "SELECT TOP 1 BoMonId FROM GiangVien WHERE NguoiDungId = @NguoiDungId";
                    cmd.Parameters.Add("@NguoiDungId", SqlDbType.Int).Value = nguoiDungId;
                    var o = cmd.ExecuteScalar();
                    if (o != null && o != DBNull.Value) q.BoMonId = Convert.ToInt32(o);
                }

                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT CASE WHEN vt.TenVaiTro IN ('Admin','BCNKhoa') THEN 1 ELSE 0 END
                                        FROM NguoiDung nd
                                        JOIN VaiTro vt ON vt.VaiTroId = nd.VaiTroId
                                        WHERE nd.NguoiDungId = @NguoiDungId";
                    cmd.Parameters.Add("@NguoiDungId", SqlDbType.Int).Value = nguoiDungId;
                    var o = cmd.ExecuteScalar();
                    q.AdminOrBCN = o != null && o != DBNull.Value && Convert.ToInt32(o) == 1;
                }
            }

            return q;
        }


        /* CTĐT được phân công cho bộ môn: CTĐT có ít nhất 1 học phần thuộc bộ môn của TBM.
           Admin/BCN thấy tất cả CTĐT. */
        public List<ImportCTDTDto> LayCTDTCuaBoMon(int? boMonId, bool adminOrBCN)
        {
            var list = new List<ImportCTDTDto>();

            using (var cn = MoKetNoi())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT c.MaCTDT, c.TenCTDT, ISNULL(c.NamBanHanh, 0) AS NamBanHanh,
                           (SELECT COUNT(*) FROM HocPhan h
                            WHERE h.CTDTId = c.CTDTId AND (@Admin = 1 OR h.BoMonId = @BoMonId)) AS SoMon
                    FROM ChuongTrinhDaoTao c
                    WHERE @Admin = 1
                       OR EXISTS (SELECT 1 FROM HocPhan h WHERE h.CTDTId = c.CTDTId AND h.BoMonId = @BoMonId)
                    ORDER BY c.NamBanHanh DESC, c.MaCTDT";
                cmd.Parameters.Add("@Admin", SqlDbType.Bit).Value = adminOrBCN ? 1 : 0;
                cmd.Parameters.Add("@BoMonId", SqlDbType.Int).Value =
                    boMonId.HasValue ? (object)boMonId.Value : DBNull.Value;

                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new ImportCTDTDto
                        {
                            MaCTDT = rd.GetString(0).Trim(),
                            TenCTDT = rd.IsDBNull(1) ? "" : rd.GetString(1).Trim(),
                            NamBanHanh = rd.GetInt32(2),
                            SoMon = rd.GetInt32(3)
                        });
                    }
                }
            }

            return list;
        }

        /* 12 học kỳ của CTĐT theo thứ tự Học kỳ 1, 2, hè năm 1, 3, 4, hè năm 2 ... (thủ tục tự tạo học kỳ còn thiếu) */
        public List<ImportHocKyDto> LayHocKyTheoCTDT(string maCTDT)
        {
            var list = new List<ImportHocKyDto>();
            foreach (DataRow r in DbHelper.Proc("sp_HocKy_DanhSachTheoCTDT", new SqlParameter("@MaCTDT", (object)maCTDT ?? DBNull.Value)).Rows)
                list.Add(new ImportHocKyDto { HocKyId = Convert.ToInt32(r["HocKyId"]), TenHocKy = r["TenHocKy"].ToString() });
            return list;
        }

        /* Gọi thủ tục import theo CTĐT; xemTruoc = true: chỉ kiểm tra rồi hoàn tác (hocKyId có thể null) */
        public ImportKetQuaDto ImportBangProc(int nguoiDungId, int? hocKyId, string maCTDT, string json, bool xemTruoc)
        {
            var kq = new ImportKetQuaDto { Details = new List<ImportKetQuaChiTietDto>() };
            var ds = DbHelper.ProcDataSet("sp_TBM_ImportLopHocPhanTuExcel",
                new SqlParameter("@NguoiDungId", nguoiDungId),
                new SqlParameter("@HocKyId", (object)hocKyId ?? DBNull.Value),
                new SqlParameter("@Json", json),
                new SqlParameter("@MaCTDT", maCTDT),
                new SqlParameter("@XemTruoc", xemTruoc));
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                var t = ds.Tables[0].Rows[0];
                kq.TongDongTrongFile = Convert.ToInt32(t["TongDongTrongFile"]);
                kq.SoDongHopLe = Convert.ToInt32(t["SoDongHopLe"]);
                kq.SoDongBoQua = Convert.ToInt32(t["SoDongBoQua"]);
                kq.SoLopDaTao = Convert.ToInt32(t["SoLopDaTao"]);
                kq.SoGVPhanCong = Convert.ToInt32(t["SoGVPhanCong"]);
                kq.SoLoi = Convert.ToInt32(t["SoLoi"]);
            }
            if (ds.Tables.Count > 1)
                foreach (DataRow r in ds.Tables[1].Rows)
                    kq.Details.Add(new ImportKetQuaChiTietDto
                    {
                        MaLopHP = DbHelper.S(r["MaLopHP"]),
                        MaHocPhan = DbHelper.S(r["MaHocPhan"]),
                        TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                        TenGV = DbHelper.S(r["TenGV"]),
                        TrangThai = DbHelper.S(r["TrangThai"]),
                        GhiChu = DbHelper.S(r["GhiChu"]),
                        TenGVHeThong = DbHelper.S(r["TenGVHeThong"])
                    });
            return kq;
        }
    }
}
