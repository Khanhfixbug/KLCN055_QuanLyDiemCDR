using System;
using System.Linq;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.BCN.Controllers
{
    /// <summary>BCN Khoa xem kết quả đạt PLO theo CTĐT và khóa (cùng số liệu với màn hình của TBM).</summary>
    public class BaoCaoPLOController : BCNBaseController
    {
        private readonly PLOBaoCaoRepository _repo = new PLOBaoCaoRepository();

        public ActionResult Index(string maCTDT, string maKhoa)
        {
            var dsCTDT = _repo.LayDanhSachCTDT(NguoiDungId);
            if (string.IsNullOrEmpty(maCTDT) && dsCTDT.Count > 0) maCTDT = dsCTDT[0].MaCTDT;
            if (!string.IsNullOrEmpty(maCTDT) && !dsCTDT.Any(c => c.MaCTDT == maCTDT)) return new HttpStatusCodeResult(403);
            ViewBag.DsCTDT = dsCTDT;
            ViewBag.DsKhoa = _repo.LayDanhSachKhoa(maCTDT);
            ViewBag.MaCTDT = maCTDT;
            ViewBag.MaKhoa = maKhoa ?? "";
            System.Data.DataSet kq = null;
            if (!string.IsNullOrEmpty(maCTDT))
            {
                try { kq = _repo.LayBaoCao(maCTDT, maKhoa); }
                catch (Exception ex) { ViewBag.Loi = ex.Message; }
            }
            return View(kq);
        }

        public ActionResult XuatExcel(string maCTDT, string maKhoa)
        {
            if (!_repo.LayDanhSachCTDT(NguoiDungId).Any(c => c.MaCTDT == maCTDT)) return new HttpStatusCodeResult(403);
            var ds = _repo.LayBaoCao(maCTDT, maKhoa);
            string ten = "KetQuaPLO_" + maCTDT + (string.IsNullOrEmpty(maKhoa) ? "" : "_" + maKhoa) + ".xlsx";
            return File(_repo.TaoExcel(ds, maCTDT, maKhoa),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", ten);
        }
    }
}
