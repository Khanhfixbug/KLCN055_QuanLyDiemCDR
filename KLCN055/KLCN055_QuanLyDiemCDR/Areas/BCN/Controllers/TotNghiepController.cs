using System;
using System.Linq;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.BCN.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.BCN.Controllers
{
    /// <summary>BCN Khoa xem, lọc theo CTĐT và khóa, xuất Excel danh sách sinh viên dự kiến tốt nghiệp (đủ điểm mọi PLO).</summary>
    public class TotNghiepController : BCNBaseController
    {
        private readonly TotNghiepRepository _repo = new TotNghiepRepository();
        private readonly PLOBaoCaoRepository _plo = new PLOBaoCaoRepository();

        public ActionResult Index(string maCTDT, string maKhoa)
        {
            var dsCTDT = _plo.LayDanhSachCTDT(NguoiDungId);
            if (string.IsNullOrEmpty(maCTDT) && dsCTDT.Count > 0) maCTDT = dsCTDT[0].MaCTDT;
            if (!string.IsNullOrEmpty(maCTDT) && !dsCTDT.Any(c => c.MaCTDT == maCTDT)) return new HttpStatusCodeResult(403);
            ViewBag.DsCTDT = dsCTDT;
            ViewBag.DsKhoa = _plo.LayDanhSachKhoa(maCTDT);
            ViewBag.MaCTDT = maCTDT;
            ViewBag.MaKhoa = maKhoa ?? "";
            System.Data.DataSet kq = null;
            if (!string.IsNullOrEmpty(maCTDT))
            {
                try { kq = _repo.LayDanhSach(maCTDT, maKhoa); }
                catch (Exception ex) { ViewBag.Loi = ex.Message; }
            }
            return View(kq);
        }

        public ActionResult XuatExcel(string maCTDT, string maKhoa)
        {
            if (!_plo.LayDanhSachCTDT(NguoiDungId).Any(c => c.MaCTDT == maCTDT)) return new HttpStatusCodeResult(403);
            var ds = _repo.LayDanhSach(maCTDT, maKhoa);
            string ten = "DuKienTotNghiep_" + maCTDT + (string.IsNullOrEmpty(maKhoa) ? "" : "_" + maKhoa) + ".xlsx";
            return File(_repo.TaoExcel(ds, maCTDT, maKhoa),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", ten);
        }
    }
}
