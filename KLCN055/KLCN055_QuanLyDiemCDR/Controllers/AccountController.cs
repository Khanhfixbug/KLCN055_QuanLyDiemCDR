using KLCN055_QuanLyDiemCDR.Models;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Controllers
{
    public class AccountController : Controller
    {
        /// <summary>Trang chủ của một vai trò (dùng cho cả đăng nhập và nút chuyển vai trò).</summary>
        private ActionResult DieuHuongTheoVaiTro(string vaiTro)
        {
            switch (vaiTro)
            {
                case "BCNKhoa": return RedirectToAction("Index", "CTDT", new { area = "BCN" });
                case "Admin": return RedirectToAction("Index", "TaiKhoan", new { area = "Admin" });
                case "TBM": return RedirectToAction("TrangChu", "HocPhan", new { area = "TBM" });
                case "CNHP": return RedirectToAction("Index", "Home", new { area = "CNHP" });
                case "GiangVien": return RedirectToAction("Index", "GiangVien", new { area = "GiangVien" });
                case "SinhVien": return RedirectToAction("Index", "SinhVien", new { area = "SinhVien" });
                default:
                    Session.Clear();
                    return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        /// <summary>
        /// Lưu vai trò gốc + danh sách vai trò khả dụng (vai trò chính + vai trò phụ do Admin gán +
        /// Giảng viên mặc định, trừ Admin) để dựng nút "Chuyển vai trò". Gọi một lần sau khi đăng nhập.
        /// </summary>
        private void NapVaiTroKhaDung(int nguoiDungId, string vaiTroChinh)
        {
            Session["VaiTroGoc"] = vaiTroChinh;
            Session["VaiTroKhaDung"] = vaiTroChinh;
            KLCN055_QuanLyDiemCDR.Filters.LamMoiVaiTroAttribute.Nap(Session, nguoiDungId);
        }

        // GET: Account/DangNhap
        public ActionResult DangNhap()
        {
            // Nếu đã đăng nhập rồi thì điều hướng thẳng về trang chủ tương ứng với vai trò
            if (Session["VaiTro"] != null)
                return DieuHuongTheoVaiTro(Session["VaiTro"].ToString());
            return View();
        }

        // POST: Account/DangNhap
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangNhap(string taiKhoan, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(taiKhoan) || string.IsNullOrWhiteSpace(matKhau))
            {
                ModelState.AddModelError("", "Vui lòng nhập đầy đủ tài khoản và mật khẩu");
                return View();
            }

            System.Data.DataTable dt;
            bool batBuocDoiMK;
            try
            {
                dt = KLCN055_QuanLyDiemCDR.Helpers.MatKhauHelper.DangNhap(taiKhoan, matKhau, null, out batBuocDoiMK);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View();
            }

            if (dt.Rows.Count == 0)
            {
                ModelState.AddModelError("", "Sai tài khoản hoặc mật khẩu");
                return View();
            }

            var r = dt.Rows[0];
            int nguoiDungId = Convert.ToInt32(r["NguoiDungId"]);
            string hoTen = r["HoTen"].ToString();
            string taiKhoanDung = r["TaiKhoan"].ToString();
            string tenVaiTro = r["TenVaiTro"].ToString();

            // Lưu thông tin vào Session
            Session["NguoiDungId"] = nguoiDungId;
            Session["HoTen"] = hoTen;
            Session["TaiKhoan"] = taiKhoanDung;
            Session["VaiTro"] = tenVaiTro;
            NapVaiTroKhaDung(nguoiDungId, tenVaiTro);

            if (batBuocDoiMK)
            {
                // Sinh viên đăng nhập lần đầu (hoặc vừa được đặt lại mật khẩu): đổi mật khẩu trước khi vào hệ thống
                Session["BatBuocDoiMK"] = true;
                return RedirectToAction("ThongTin");
            }
            return DieuHuongTheoVaiTro(tenVaiTro);
        }

        /// <summary>
        /// Chuyển sang một vai trò khác mà tài khoản đang giữ (vai trò chính, vai trò phụ do Admin
        /// gán, CNHP khi được phân chủ nhiệm học phần, Giảng viên mặc định trừ Admin/Sinh viên). Không đổi vai trò gốc.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChuyenVaiTro(string vaiTro)
        {
            if (Session["NguoiDungId"] == null) return RedirectToAction("DangNhap");
            // tính lại ngay: vai trò có thể vừa được gán/thu hồi (vd vừa được phân làm CNHP)
            KLCN055_QuanLyDiemCDR.Filters.LamMoiVaiTroAttribute.Nap(Session, Convert.ToInt32(Session["NguoiDungId"]));
            var khaDung = (Session["VaiTroKhaDung"] as string ?? "").Split(',');
            if (string.IsNullOrWhiteSpace(vaiTro) || !khaDung.Contains(vaiTro))
            {
                TempData["Loi"] = "Bạn không giữ vai trò này.";
                return DieuHuongTheoVaiTro(Session["VaiTro"] as string ?? "");
            }
            Session["VaiTro"] = vaiTro;
            return DieuHuongTheoVaiTro(vaiTro);
        }

        // GET: Account/DangXuat
        public ActionResult DangXuat()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("DangNhap", "Account", new { area = "" });
        }


        // GET: Account/ThongTin
        public ActionResult ThongTin()
        {
            if (Session["NguoiDungId"] == null) return RedirectToAction("DangNhap");
            int ndId = Convert.ToInt32(Session["NguoiDungId"]);

            var m = new KLCN055_QuanLyDiemCDR.Models.ThongTinCaNhanViewModel();
            using (var conn = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
            SELECT nd.TaiKhoan, nd.HoTen, nd.Email, vt.TenVaiTro, gv.BoMon,
                sv.MaSV, sv.Lop, sv.SinhVienId, gv.GiangVienId
            FROM NguoiDung nd
            JOIN VaiTro vt ON vt.VaiTroId = nd.VaiTroId
            LEFT JOIN GiangVien gv ON gv.NguoiDungId = nd.NguoiDungId
            LEFT JOIN SinhVien  sv ON sv.NguoiDungId = nd.NguoiDungId
            WHERE nd.NguoiDungId = @nd", conn))
                {
                    cmd.Parameters.AddWithValue("@nd", ndId);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read())
                        {
                            m.TaiKhoan = r["TaiKhoan"].ToString(); m.HoTen = r["HoTen"].ToString();
                            m.Email = r["Email"].ToString(); m.VaiTro = r["TenVaiTro"].ToString();
                            m.BoMon = r["BoMon"] as string; m.MaSV = r["MaSV"] as string;
                            m.Lop = r["Lop"] as string;
                            if (r["SinhVienId"] != DBNull.Value)
                            {
                                using (var c2 = new SqlCommand(@"SELECT COUNT(*), 
                            SUM(CASE WHEN KetQuaDatCDR=N'ĐẠT' THEN 1 ELSE 0 END), AVG(GPATichLuy)
                            FROM KetQuaCDRHocPhan WHERE SinhVienId=@sv", conn))
                                {
                                    c2.Parameters.AddWithValue("@sv", r["SinhVienId"]);
                                    using (var r2 = c2.ExecuteReader())
                                        if (r2.Read())
                                        {
                                            m.SoMon = r2.GetInt32(0); m.SoMonDat = r2.GetInt32(1);
                                            m.GPA = r2.IsDBNull(2) ? 0 : r2.GetDecimal(2);
                                        }
                                }
                            }
                            if (r["GiangVienId"] != DBNull.Value)
                            {
                                using (var c3 = new SqlCommand(@"
                                    SELECT (SELECT COUNT(*)
                                    FROM PhanCongGiangDay pc
                                    WHERE pc.GiangVienId = @gv) AS SoLopDay,
                                    (SELECT COUNT(*)
                                    FROM LopHocPhan l
                                    JOIN HocPhan hp ON hp.HocPhanId = l.HocPhanId
                                    WHERE hp.GiangVienChuNhiemId = @gv) AS SoLopChuNhiem", conn))
                                {
                                    c3.Parameters.AddWithValue("@gv", r["GiangVienId"]);
                                    using (var r3 = c3.ExecuteReader())
                                        if (r3.Read())
                                        {
                                            m.SoLopDay = r3.IsDBNull(0) ? 0 : r3.GetInt32(0);
                                            m.SoLopChuNhiem = r3.IsDBNull(1) ? 0 : r3.GetInt32(1);
                                        }
                                }
                            }
                        }
                }
            }
            return View(m);
        }

        // POST: Account/DoiMatKhau
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DoiMatKhau(string matKhauHienTai, string matKhauMoi, string xacNhan)
        {
            if (Session["NguoiDungId"] == null) return RedirectToAction("DangNhap");
            int ndId = Convert.ToInt32(Session["NguoiDungId"]);
            if (matKhauMoi != xacNhan) { TempData["LoiMK"] = "Xác nhận không khớp!"; return RedirectToAction("ThongTin"); }
            var loi = KLCN055_QuanLyDiemCDR.Helpers.MatKhauHelper.DoiMatKhau(ndId, matKhauHienTai, matKhauMoi);
            if (loi != null) { TempData["LoiMK"] = loi; return RedirectToAction("ThongTin"); }
            TempData["ThongBao"] = "Đổi mật khẩu thành công!";
            if (Session["BatBuocDoiMK"] != null)
            {
                Session.Remove("BatBuocDoiMK");
                return DieuHuongTheoVaiTro(Session["VaiTro"] as string ?? "");
            }
            return RedirectToAction("ThongTin");
        }
    }
}