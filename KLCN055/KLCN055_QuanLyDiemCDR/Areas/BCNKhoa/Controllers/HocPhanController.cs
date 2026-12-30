// Areas/BCNKhoa/Controllers/HocPhanController.cs
using System.Linq;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Models;

namespace KLCN055_QuanLyDiemCDR.Areas.BCNKhoa.Controllers
{
    public class HocPhanController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["VaiTro"] == null || Session["VaiTro"].ToString() != "BCNKhoa")
            {
                filterContext.Result = new RedirectResult("~/Account/DangNhap");
                return;
            }
            base.OnActionExecuting(filterContext);
        }

        // GET: BCNKhoa/HocPhan
        public ActionResult DanhSachHocPhan()
        {
            using (var db = new KLCN055_QuanLyDiemCDREntities())
            {
                var danhSach = db.HocPhans
                    .OrderByDescending(h => h.HocPhanId)
                    .ToList();
                return View(danhSach);
            }
        }

        // GET: BCNKhoa/HocPhan/Create
        public ActionResult Create()
        {
            using (var db = new KLCN055_QuanLyDiemCDREntities())
            {
                ViewBag.DanhSachCTDT = db.ChuongTrinhDaoTaos.ToList();
            }
            return View();
        }

        // POST: BCNKhoa/HocPhan/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(HocPhan model)
        {
            using (var db = new KLCN055_QuanLyDiemCDREntities())
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.DanhSachCTDT = db.ChuongTrinhDaoTaos.ToList();
                    return View(model);
                }

                bool trung = db.HocPhans.Any(x => x.MaLopHP == model.MaLopHP);
                if (trung)
                {
                    ModelState.AddModelError("", "Mã lớp học phần đã tồn tại");
                    ViewBag.DanhSachCTDT = db.ChuongTrinhDaoTaos.ToList();
                    return View(model);
                }

                db.HocPhans.Add(model);
                db.SaveChanges();
            }

            TempData["ThongBao"] = "Thêm học phần thành công!";
            return RedirectToAction("DanhSachHocPhan");
        }

        // GET: BCNKhoa/HocPhan/Edit/5
        public ActionResult Edit(int id)
        {
            using (var db = new KLCN055_QuanLyDiemCDREntities())
            {
                var hp = db.HocPhans.Find(id);
                if (hp == null) return HttpNotFound();

                ViewBag.DanhSachCTDT = db.ChuongTrinhDaoTaos.ToList();
                return View(hp);
            }
        }

        // POST: BCNKhoa/HocPhan/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(HocPhan model)
        {
            using (var db = new KLCN055_QuanLyDiemCDREntities())
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.DanhSachCTDT = db.ChuongTrinhDaoTaos.ToList();
                    return View(model);
                }

                var hp = db.HocPhans.Find(model.HocPhanId);
                if (hp == null) return HttpNotFound();

                hp.MaLopHP = model.MaLopHP;
                hp.TenMonHoc = model.TenMonHoc;
                hp.SoTinChi = model.SoTinChi;
                hp.HocKy = model.HocKy;
                hp.NamHoc = model.NamHoc;
                hp.CanBoGiangDay = model.CanBoGiangDay;
                hp.Phong = model.Phong;
                hp.CTDTId = model.CTDTId;
                hp.LaHocPhanCotLoi = model.LaHocPhanCotLoi;

                db.SaveChanges();
            }

            TempData["ThongBao"] = "Cập nhật học phần thành công!";
            return RedirectToAction("DanhSachHocPhan");
        }

        // POST: BCNKhoa/HocPhan/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            using (var db = new KLCN055_QuanLyDiemCDREntities())
            {
                var hp = db.HocPhans.Find(id);
                if (hp != null)
                {
                    db.HocPhans.Remove(hp);
                    db.SaveChanges();
                    TempData["ThongBao"] = "Đã xóa học phần.";
                }
            }
            return RedirectToAction("DanhSachHocPhan");
        }
    }
}