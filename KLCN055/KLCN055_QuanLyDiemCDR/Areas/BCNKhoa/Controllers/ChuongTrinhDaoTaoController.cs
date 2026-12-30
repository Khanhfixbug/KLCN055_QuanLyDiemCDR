// Areas/BCNKhoa/Controllers/ChuongTrinhDaoTaoController.cs
using System.Linq;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Models;

namespace KLCN055_QuanLyDiemCDR.Areas.BCNKhoa.Controllers
{
    public class ChuongTrinhDaoTaoController : Controller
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

        // GET: BCNKhoa/ChuongTrinhDaoTao
        public ActionResult QuanLyCTDT()
        {
            using (var db = new KLCN055_QuanLyDiemCDREntities())
            {
                var danhSach = db.ChuongTrinhDaoTaos.ToList();
                return View(danhSach);
            }
        }

        // GET: BCNKhoa/ChuongTrinhDaoTao/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: BCNKhoa/ChuongTrinhDaoTao/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ChuongTrinhDaoTao model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (var db = new KLCN055_QuanLyDiemCDREntities())
            {
                bool trung = db.ChuongTrinhDaoTaos.Any(x => x.MaCTDT == model.MaCTDT);
                if (trung)
                {
                    ModelState.AddModelError("", "Mã CTĐT đã tồn tại");
                    return View(model);
                }

                db.ChuongTrinhDaoTaos.Add(model);
                db.SaveChanges();
            }

            TempData["ThongBao"] = "Thêm chương trình đào tạo thành công!";
            return RedirectToAction("QuanLyCTDT");
        }

        // GET: BCNKhoa/ChuongTrinhDaoTao/Edit/5
        public ActionResult Edit(int id)
        {
            using (var db = new KLCN055_QuanLyDiemCDREntities())
            {
                var ctdt = db.ChuongTrinhDaoTaos.Find(id);
                if (ctdt == null) return HttpNotFound();
                return View(ctdt);
            }
        }

        // POST: BCNKhoa/ChuongTrinhDaoTao/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ChuongTrinhDaoTao model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (var db = new KLCN055_QuanLyDiemCDREntities())
            {
                var ctdt = db.ChuongTrinhDaoTaos.Find(model.CTDTId);
                if (ctdt == null) return HttpNotFound();

                ctdt.MaCTDT = model.MaCTDT;
                ctdt.TenCTDT = model.TenCTDT;
                ctdt.KhoaApDung = model.KhoaApDung;

                db.SaveChanges();
            }

            TempData["ThongBao"] = "Cập nhật thành công!";
            return RedirectToAction("QuanLyCTDT");
        }

        // POST: BCNKhoa/ChuongTrinhDaoTao/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            using (var db = new KLCN055_QuanLyDiemCDREntities())
            {
                var ctdt = db.ChuongTrinhDaoTaos.Find(id);
                if (ctdt != null)
                {
                    db.ChuongTrinhDaoTaos.Remove(ctdt);
                    db.SaveChanges();
                    TempData["ThongBao"] = "Đã xóa chương trình đào tạo.";
                }
            }
            return RedirectToAction("QuanLyCTDT");
        }
    }
}