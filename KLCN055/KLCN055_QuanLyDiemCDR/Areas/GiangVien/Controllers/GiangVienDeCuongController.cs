using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Repositories;
using System;
using System.Linq;
using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Controllers
{
    public class GiangVienDeCuongController : GiangVienBaseController
    {
        private readonly GiangVienDeCuongRepository _repo = new GiangVienDeCuongRepository();

        public ActionResult DanhSach() => View(_repo.DanhSachMonToiThamGia(NguoiDungIdHienTai));

        public ActionResult TaiWord(int hocPhanId)
        {
            try
            {
                int dcId = _repo.LayDeCuongIdDaDuyet(hocPhanId, NguoiDungIdHienTai);
                var dl = WordExportRepository.LayDuLieuXuat(dcId);
                return File(WordExportRepository.TaoBytes(dl),
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    "DeCuong_" + dl.MaHocPhan + "_Lan" + dl.LanPheDuyet + ".docx");
            }
            catch (BusinessException ex)
            {
                TempData["Loi"] = ex.Message;
                return RedirectToAction("DanhSach");
            }
            catch (Exception ex)                  // lỗi kỹ thuật khác
            {
                TempData["Loi"] = "Không xuất được file Word: " + ex.Message;
                return RedirectToAction("DanhSach");
            }
        }

        public ActionResult MoTuThongBao(int thongBaoId)
        {
            var hpId = _repo.MoThongBaoVaLayHocPhan(thongBaoId, NguoiDungIdHienTai);
            return hpId == null ? RedirectToAction("DanhSach")
                                : RedirectToAction("TaiWord", new { hocPhanId = hpId.Value });
        }

        public JsonResult ThongBaoChuaDoc()
        {
            var ds = _repo.LayThongBaoChuaDoc(NguoiDungIdHienTai);
            return Json(new
            {
                success = true,
                data = ds.Select(t => new
                {
                    t.ThongBaoId,
                    t.NoiDung,
                    NgayGui = t.NgayGui.ToString("dd/MM/yyyy HH:mm"),
                    Url = Url.Action("MoTuThongBao", "GiangVienDeCuong",
                                     new { area = "GiangVien", thongBaoId = t.ThongBaoId })
                })
            }, JsonRequestBehavior.AllowGet);
        }
    }
}