using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using KLCN055_QuanLyDiemCDR.Helpers;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.Repositories
{
    public class DongSinhVienImport
    {
        public int SoDong { get; set; }
        public string MaSV { get; set; }
        public string HoLot { get; set; }
        public string Ten { get; set; }
        public string Lop { get; set; }
    }

    public class SinhVienTrongLop
    {
        public string MaSV { get; set; }
        public string HoLot { get; set; }
        public string Ten { get; set; }
        public string Lop { get; set; }
    }

    public class KetQuaImportSinhVien
    {
        public int TongDong { get; set; }
        public int SinhVienMoi { get; set; }      // SV chưa có trong hệ thống, được tạo mới
        public int DaCoSinhVien { get; set; }     // SV đã có sẵn trong hệ thống
        public int DangKyMoi { get; set; }        // SV được thêm vào lớp
        public int DaCoTrongLop { get; set; }     // SV đã ở trong lớp từ trước (bỏ qua, không thêm lại)
        public int TaiKhoanMoi { get; set; }      // Tài khoản đăng nhập được tạo tự động (mật khẩu ban đầu = MSSV)
        public List<string> CanhBao { get; set; } = new List<string>();
    }

    /// <summary>Danh sách sinh viên của lớp học phần: lấy ra để xuất mẫu, và import (một transaction, tất cả hoặc không gì cả).</summary>
    public class DanhSachSinhVienRepository : BaseRepository
    {
        /// <summary>Sinh viên đang có trong lớp, xếp theo Tên rồi Họ đệm.</summary>
        public List<SinhVienTrongLop> LaySinhVienCuaLop(int lopHocPhanId)
        {
            var ds = new List<SinhVienTrongLop>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT sv.MaSV, sv.HoLot, sv.Ten, sv.Lop
                  FROM DangKyHocPhan dk
                  JOIN SinhVien sv ON sv.SinhVienId = dk.SinhVienId
                  WHERE dk.LopHocPhanId = @l
                  ORDER BY sv.Ten, sv.HoLot, sv.MaSV", conn))
            {
                cmd.Parameters.AddWithValue("@l", lopHocPhanId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        ds.Add(new SinhVienTrongLop
                        {
                            MaSV = r["MaSV"] as string ?? "",
                            HoLot = r["HoLot"] as string ?? "",
                            Ten = r["Ten"] as string ?? "",
                            Lop = r["Lop"] as string ?? ""
                        });
            }
            return ds;
        }

        public KetQuaImportSinhVien ImportVaoLop(int lopHocPhanId, List<DongSinhVienImport> dong)
        {
            var kq = new KetQuaImportSinhVien { TongDong = dong.Count };

            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    // Khoá lớp để tránh hai lần import chạy song song; kiểm tra điểm chưa chốt.
                    int trangThai;
                    using (var c = new SqlCommand(
                        "SELECT TrangThaiDuyetDiem FROM LopHocPhan WITH (UPDLOCK) WHERE LopHocPhanId = @l", conn, tran))
                    {
                        c.Parameters.AddWithValue("@l", lopHocPhanId);
                        var o = c.ExecuteScalar();
                        if (o == null) throw new BusinessException("Không tìm thấy lớp học phần.");
                        trangThai = o == DBNull.Value ? 0 : Convert.ToInt32(o);
                    }
                    if (trangThai > 0)
                        throw new BusinessException("Bảng điểm của lớp đã chốt gửi duyệt, không thể thay đổi danh sách sinh viên.");

                    // Vai trò "SinhVien" để tạo tài khoản
                    int vaiTroSv;
                    using (var c = new SqlCommand("SELECT VaiTroId FROM VaiTro WHERE TenVaiTro = N'SinhVien'", conn, tran))
                    {
                        var o = c.ExecuteScalar();
                        if (o == null) throw new BusinessException("Chưa có vai trò 'SinhVien' trong hệ thống.");
                        vaiTroSv = Convert.ToInt32(o);
                    }

                    // Khóa đào tạo của lớp: lấy 2 số cuối mã lớp (VD ...16) so với 2 ký tự cuối MaKhoa
                    // trong CHÍNH CTĐT của học phần. Chỉ dùng khi tìm được đúng 1 khóa.
                    int? khoaDaoTaoId = null;
                    using (var c = new SqlCommand(
                        @"SELECT kd.KhoaDaoTaoId
                          FROM LopHocPhan l
                          JOIN HocPhan hp ON hp.HocPhanId = l.HocPhanId
                          JOIN KhoaDaoTao kd ON kd.CTDTId = hp.CTDTId
                                            AND RIGHT(RTRIM(kd.MaKhoa), 2) = RIGHT(RTRIM(l.MaLopHP), 2)
                          WHERE l.LopHocPhanId = @l", conn, tran))
                    {
                        c.Parameters.AddWithValue("@l", lopHocPhanId);
                        var dsKhoa = new List<int>();
                        using (var r = c.ExecuteReader())
                            while (r.Read()) dsKhoa.Add(Convert.ToInt32(r[0]));
                        if (dsKhoa.Count == 1) khoaDaoTaoId = dsKhoa[0];
                    }

                    // Sinh viên đã có trong hệ thống (theo MaSV), tài khoản đã gắn chưa, và sinh viên đã ở trong lớp
                    var svTonTai = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                    var svDaCoTaiKhoan = new HashSet<int>();
                    var svHoTen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);   // MaSV -> họ tên đang lưu
                    using (var c = new SqlCommand("SELECT MaSV, SinhVienId, NguoiDungId, HoLot, Ten FROM SinhVien", conn, tran))
                    using (var r = c.ExecuteReader())
                        while (r.Read())
                        {
                            int id = Convert.ToInt32(r["SinhVienId"]);
                            string ma = ((string)r["MaSV"]).Trim();
                            svTonTai[ma] = id;
                            svHoTen[ma] = ((r["HoLot"] as string ?? "") + " " + (r["Ten"] as string ?? "")).Trim();
                            if (r["NguoiDungId"] != DBNull.Value) svDaCoTaiKhoan.Add(id);
                        }

                    // Đối chiếu họ tên: MSSV đã có trong hệ thống mà họ tên trong file khác hẳn -> nhiều khả năng gõ nhầm MSSV.
                    // Phát hiện trước khi ghi bất cứ thứ gì; có lỗi thì chặn cả file.
                    var loiTen = new List<string>();
                    foreach (var d in dong)
                    {
                        string tenLuu;
                        if (!svHoTen.TryGetValue(d.MaSV, out tenLuu)) continue;
                        string tenFile = ((d.HoLot ?? "") + " " + (d.Ten ?? "")).Trim();
                        if (ChuanHoaTen(tenLuu) != ChuanHoaTen(tenFile))
                            loiTen.Add("Dòng " + d.SoDong + ": MSSV " + d.MaSV + " đang là \"" + tenLuu
                                + "\" trong hệ thống nhưng file ghi \"" + tenFile + "\". Vui lòng kiểm tra lại MSSV hoặc họ tên.");
                    }
                    if (loiTen.Count > 0)
                        throw new BusinessException("Không import được vì MSSV không khớp họ tên:\n" + string.Join("\n", loiTen));

                    // (1) Một sinh viên chỉ học một lớp của cùng học phần (cùng mã HP) trong một học kỳ
                    var lopKhac = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);   // MaSV -> mã lớp đang học
                    using (var c = new SqlCommand(
                        @"SELECT sv.MaSV, l2.MaLopHP
                          FROM LopHocPhan l
                          JOIN HocPhan hp  ON hp.HocPhanId = l.HocPhanId
                          JOIN HocPhan hp2 ON hp2.MaHocPhan = hp.MaHocPhan
                          JOIN LopHocPhan l2 ON l2.HocPhanId = hp2.HocPhanId AND l2.HocKyId = l.HocKyId
                                            AND l2.LopHocPhanId <> l.LopHocPhanId
                          JOIN DangKyHocPhan dk ON dk.LopHocPhanId = l2.LopHocPhanId
                          JOIN SinhVien sv ON sv.SinhVienId = dk.SinhVienId
                          WHERE l.LopHocPhanId = @l", conn, tran))
                    {
                        c.Parameters.AddWithValue("@l", lopHocPhanId);
                        using (var r = c.ExecuteReader())
                            while (r.Read()) lopKhac[((string)r[0]).Trim()] = (string)r[1];
                    }
                    var loiLop = dong.Where(d => lopKhac.ContainsKey(d.MaSV))
                        .Select(d => "Dòng " + d.SoDong + ": MSSV " + d.MaSV + " đã học lớp " + lopKhac[d.MaSV]
                                     + " của cùng học phần trong học kỳ này.")
                        .ToList();
                    if (loiLop.Count > 0)
                        throw new BusinessException("Không import được vì sinh viên đã thuộc lớp khác của cùng học phần trong học kỳ:\n"
                                                    + string.Join("\n", loiLop.Take(15)) + (loiLop.Count > 15 ? "\n…" : ""));

                    // (2) Cảnh báo (vẫn import): sinh viên thuộc CTĐT khác, hoặc khóa ở cột "Lớp" nhỏ hơn khóa áp dụng của CTĐT
                    int ctdtLop = 0, khoaTu = 0;
                    string maCtdtLop = "";
                    using (var c = new SqlCommand(
                        @"SELECT c.CTDTId, c.MaCTDT, c.KhoaApDung FROM LopHocPhan l
                          JOIN HocPhan hp ON hp.HocPhanId = l.HocPhanId
                          JOIN ChuongTrinhDaoTao c ON c.CTDTId = hp.CTDTId WHERE l.LopHocPhanId = @l", conn, tran))
                    {
                        c.Parameters.AddWithValue("@l", lopHocPhanId);
                        using (var r = c.ExecuteReader())
                            if (r.Read())
                            {
                                ctdtLop = Convert.ToInt32(r[0]);
                                maCtdtLop = r[1] as string ?? "";
                                var m = Regex.Match(r[2] as string ?? "", @"\d+");   // "Khoa 16+" -> 16
                                if (m.Success) khoaTu = int.Parse(m.Value);
                            }
                    }
                    var ctdtCuaSv = new Dictionary<string, Tuple<int, string, string>>(StringComparer.OrdinalIgnoreCase);
                    using (var c = new SqlCommand(
                        @"SELECT sv.MaSV, kd.CTDTId, kd.MaKhoa, c.MaCTDT FROM SinhVien sv
                          JOIN KhoaDaoTao kd ON kd.KhoaDaoTaoId = sv.KhoaDaoTaoId
                          JOIN ChuongTrinhDaoTao c ON c.CTDTId = kd.CTDTId", conn, tran))
                    using (var r = c.ExecuteReader())
                        while (r.Read())
                            ctdtCuaSv[((string)r[0]).Trim()] = Tuple.Create(Convert.ToInt32(r[1]), r[2] as string ?? "", r[3] as string ?? "");
                    var maTrongLop = new HashSet<string>(StringComparer.OrdinalIgnoreCase);   // đã ở trong lớp: bỏ qua, không cảnh báo
                    using (var c = new SqlCommand(
                        "SELECT sv.MaSV FROM DangKyHocPhan dk JOIN SinhVien sv ON sv.SinhVienId = dk.SinhVienId WHERE dk.LopHocPhanId = @l", conn, tran))
                    {
                        c.Parameters.AddWithValue("@l", lopHocPhanId);
                        using (var r = c.ExecuteReader())
                            while (r.Read()) maTrongLop.Add(((string)r[0]).Trim());
                    }
                    foreach (var d in dong.Where(x => !maTrongLop.Contains(x.MaSV)))
                    {
                        Tuple<int, string, string> t;
                        if (ctdtCuaSv.TryGetValue(d.MaSV, out t) && ctdtLop > 0 && t.Item1 != ctdtLop)
                            kq.CanhBao.Add("MSSV " + d.MaSV + " thuộc khóa " + t.Item2 + " (" + t.Item3
                                           + "), khác CTĐT " + maCtdtLop + " của học phần.");
                        else
                        {
                            var m = Regex.Match(d.Lop ?? "", @"^(\d{2})");   // "15DHTH01" -> khóa 15
                            if (m.Success && khoaTu > 0 && int.Parse(m.Value) < khoaTu)
                                kq.CanhBao.Add("MSSV " + d.MaSV + " lớp " + d.Lop + " (khóa " + int.Parse(m.Value)
                                               + "), CTĐT " + maCtdtLop + " áp dụng từ khóa " + khoaTu + ".");
                        }
                    }

                    var trongLop = new HashSet<int>();
                    using (var c = new SqlCommand("SELECT SinhVienId FROM DangKyHocPhan WHERE LopHocPhanId = @l", conn, tran))
                    {
                        c.Parameters.AddWithValue("@l", lopHocPhanId);
                        using (var r = c.ExecuteReader())
                            while (r.Read()) trongLop.Add(Convert.ToInt32(r[0]));
                    }

                    foreach (var d in dong)
                    {
                        int svId;
                        if (svTonTai.TryGetValue(d.MaSV, out svId))
                        {
                            // Sinh viên cũ chưa có tài khoản (tạo trước khi có tính năng này) thì tạo bù
                            if (!svDaCoTaiKhoan.Contains(svId))
                            {
                                if (TaoTaiKhoanSinhVien(conn, tran, svId, d, vaiTroSv, kq)) kq.TaiKhoanMoi++;
                                svDaCoTaiKhoan.Add(svId);
                            }

                            // Sinh viên cũ chưa có khóa thì bổ sung, không ghi đè khóa đã có
                            if (khoaDaoTaoId.HasValue)
                                using (var c = new SqlCommand(
                                    "UPDATE SinhVien SET KhoaDaoTaoId = @kd WHERE SinhVienId = @sv AND KhoaDaoTaoId IS NULL", conn, tran))
                                {
                                    c.Parameters.AddWithValue("@kd", khoaDaoTaoId.Value);
                                    c.Parameters.AddWithValue("@sv", svId);
                                    c.ExecuteNonQuery();
                                }

                            // Đã có trong lớp → bỏ qua hẳn, không thêm lại
                            if (trongLop.Contains(svId)) { kq.DaCoTrongLop++; continue; }
                            kq.DaCoSinhVien++;
                        }
                        else
                        {
                            using (var c = new SqlCommand(
                                @"INSERT INTO SinhVien (MaSV, HoLot, Ten, Lop, KhoaDaoTaoId)
                                  VALUES (@ma, @hl, @ten, @lop, @kd);
                                  SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tran))
                            {
                                c.Parameters.AddWithValue("@ma", d.MaSV);
                                c.Parameters.AddWithValue("@hl", (object)d.HoLot ?? DBNull.Value);
                                c.Parameters.AddWithValue("@ten", (object)d.Ten ?? DBNull.Value);
                                c.Parameters.AddWithValue("@lop", (object)d.Lop ?? DBNull.Value);
                                c.Parameters.AddWithValue("@kd", (object)khoaDaoTaoId ?? DBNull.Value);
                                svId = (int)c.ExecuteScalar();
                            }
                            svTonTai[d.MaSV] = svId;
                            kq.SinhVienMoi++;

                            // Tạo tài khoản đăng nhập: tên đăng nhập = MSSV, mật khẩu ban đầu = MSSV (bắt buộc đổi khi đăng nhập lần đầu)
                            if (TaoTaiKhoanSinhVien(conn, tran, svId, d, vaiTroSv, kq)) kq.TaiKhoanMoi++;
                            svDaCoTaiKhoan.Add(svId);
                        }

                        using (var c = new SqlCommand(
                            "INSERT INTO DangKyHocPhan (SinhVienId, LopHocPhanId) VALUES (@sv, @l)", conn, tran))
                        {
                            c.Parameters.AddWithValue("@sv", svId);
                            c.Parameters.AddWithValue("@l", lopHocPhanId);
                            c.ExecuteNonQuery();
                        }
                        trongLop.Add(svId);
                        kq.DangKyMoi++;
                    }

                    tran.Commit();
                    return kq;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        /// <summary>Chuẩn hóa họ tên để so sánh: bỏ dấu, bỏ hoa/thường, gộp khoảng trắng.</summary>
        private static string ChuanHoaTen(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            var sb = new StringBuilder();
            foreach (char ch in s.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark) continue;
                sb.Append(ch == 'đ' || ch == 'Đ' ? 'd' : char.ToLowerInvariant(ch));
            }
            return string.Join(" ", sb.ToString().Split(new[] { ' ', '\t', '\u00A0' }, StringSplitOptions.RemoveEmptyEntries));
        }

        /// <summary>
        /// Tạo tài khoản NguoiDung (TaiKhoan = MSSV, mật khẩu = MSSV, bắt buộc đổi mật khẩu) rồi gắn vào SinhVien.
        /// Nếu TaiKhoan đã tồn tại: chỉ gắn khi đó là tài khoản vai trò SinhVien chưa gắn ai, ngược lại ghi cảnh báo.
        /// Trả về true nếu tạo tài khoản mới.
        /// </summary>
        private bool TaoTaiKhoanSinhVien(SqlConnection conn, SqlTransaction tran, int svId,
            DongSinhVienImport d, int vaiTroSv, KetQuaImportSinhVien kq)
        {
            int? ndId = null;
            int? vaiTroCu = null;
            using (var c = new SqlCommand("SELECT NguoiDungId, VaiTroId FROM NguoiDung WHERE TaiKhoan = @tk", conn, tran))
            {
                c.Parameters.AddWithValue("@tk", d.MaSV);
                using (var r = c.ExecuteReader())
                    if (r.Read()) { ndId = Convert.ToInt32(r[0]); vaiTroCu = Convert.ToInt32(r[1]); }
            }

            if (ndId.HasValue)
            {
                bool daGan;
                using (var c = new SqlCommand("SELECT COUNT(*) FROM SinhVien WHERE NguoiDungId = @nd", conn, tran))
                {
                    c.Parameters.AddWithValue("@nd", ndId.Value);
                    daGan = Convert.ToInt32(c.ExecuteScalar()) > 0;
                }
                if (vaiTroCu == vaiTroSv && !daGan)
                {
                    using (var c = new SqlCommand("UPDATE SinhVien SET NguoiDungId = @nd WHERE SinhVienId = @sv", conn, tran))
                    {
                        c.Parameters.AddWithValue("@nd", ndId.Value);
                        c.Parameters.AddWithValue("@sv", svId);
                        c.ExecuteNonQuery();
                    }
                }
                else
                {
                    kq.CanhBao.Add("MSSV " + d.MaSV + ": tên đăng nhập đã tồn tại cho tài khoản khác nên không tạo tài khoản mới.");
                }
                return false;
            }

            string hoTen = ((d.HoLot ?? "") + " " + (d.Ten ?? "")).Trim();
            if (hoTen.Length == 0) hoTen = d.MaSV;

            int moiId;
            using (var c = new SqlCommand(
                @"INSERT INTO NguoiDung (TaiKhoan, MatKhauHash, HoTen, VaiTroId, TrangThai, BatBuocDoiMatKhau)
                  VALUES (@tk, @mk, @ten, @vt, 1, 1);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tran))
            {
                c.Parameters.AddWithValue("@tk", d.MaSV);
                c.Parameters.AddWithValue("@mk", PasswordHasher.Hash(d.MaSV));
                c.Parameters.AddWithValue("@ten", hoTen);
                c.Parameters.AddWithValue("@vt", vaiTroSv);
                moiId = (int)c.ExecuteScalar();
            }
            using (var c = new SqlCommand("UPDATE SinhVien SET NguoiDungId = @nd WHERE SinhVienId = @sv", conn, tran))
            {
                c.Parameters.AddWithValue("@nd", moiId);
                c.Parameters.AddWithValue("@sv", svId);
                c.ExecuteNonQuery();
            }
            return true;
        }
    }
}