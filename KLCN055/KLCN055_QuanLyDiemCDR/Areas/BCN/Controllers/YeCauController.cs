using System;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Data;
using System.Collections.Generic;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.BCN.Services;

namespace KLCN055_QuanLyDiemCDR.Areas.BCN.Controllers
{
    public class YeCauController : BCNBaseController
    {
        private readonly BCNService _svc = new BCNService();
        private readonly KLCN055_QuanLyDiemCDR.Areas.BCN.Data.Repositories.BCNRepository _r = new KLCN055_QuanLyDiemCDR.Areas.BCN.Data.Repositories.BCNRepository();

        public ActionResult Index(bool chiChoDuyet = true)
        {
            ViewBag.ChiChoDuyet = chiChoDuyet;
            return View(_svc.LayYeCauChoDuyet(NguoiDungId, chiChoDuyet));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PheDuyet(int YeCauId, string GhiChu, bool chiChoDuyet = true)
        {
            try
            {
                _svc.PheDuyet(YeCauId, NguoiDungId, GhiChu);
                TempData["ThongBao"] = "Đã DUYỆT yêu cầu #" + YeCauId + ".";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index", new { chiChoDuyet = chiChoDuyet });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TuChoi(int YeCauId, string LyDo, bool chiChoDuyet = true)
        {
            try
            {
                _svc.TuChoi(YeCauId, NguoiDungId, LyDo);
                TempData["ThongBao"] = "Đã từ chối yêu cầu #" + YeCauId + ".";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index", new { chiChoDuyet = chiChoDuyet });
        }

        /// <summary>Chi tiết một yêu cầu: so thông tin đề xuất với học phần hiện tại và ma trận PLO cũ/mới.</summary>
        public ActionResult ChiTiet(int id)
        {
            var y = _svc.LayYeCauChoDuyet(NguoiDungId, false).FirstOrDefault(x => x.YeCauId == id);
            if (y == null)
            {
                TempData["Loi"] = "Không tìm thấy yêu cầu hoặc yêu cầu không thuộc khoa của bạn.";
                return RedirectToAction("Index");
            }

            var hp = _r.LayHocPhanHienTai(y.HocPhanId);
            DataRow cu = hp.Rows.Count > 0 ? hp.Rows[0] : null;
            JObject moi = null;
            try { if (!string.IsNullOrWhiteSpace(y.JsonDeXuat)) moi = JObject.Parse(y.JsonDeXuat); } catch { }

            var truong = new[]
            {
                new[] { "TenMonHoc", "Tên học phần" }, new[] { "MaTuQuan", "Mã tự quản" }, new[] { "KhoiKienThuc", "Khối kiến thức" },
                new[] { "SoTinChi", "Số tín chỉ" }, new[] { "SoTinChiLyThuyet", "Tín chỉ lý thuyết" }, new[] { "SoTinChiThucHanh", "Tín chỉ thực hành" },
                new[] { "LoaiHP", "Loại học phần" }, new[] { "LaHocPhanCotLoi", "Học phần cốt lõi" }
            };
            var dongSoSanh = new List<string[]>();
            foreach (var t in truong)
            {
                string hienTai = cu == null || cu[t[0]] == DBNull.Value ? "" : Convert.ToString(cu[t[0]]);
                var tok = moi?[t[0]];
                string deXuat = tok == null || tok.Type == JTokenType.Null ? null : tok.ToString();
                if (t[0] == "LaHocPhanCotLoi")
                {
                    hienTai = hienTai == "" ? "" : (Convert.ToBoolean(cu[t[0]]) ? "Có" : "Không");
                    if (deXuat != null) deXuat = (deXuat == "1" || deXuat.Equals("true", StringComparison.OrdinalIgnoreCase)) ? "Có" : "Không";
                }
                dongSoSanh.Add(new[] { t[1], hienTai, deXuat });
            }

            var maTranMoi = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            bool coMaTranMoi = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(y.JsonMaTranPLO))
                {
                    foreach (var o in JArray.Parse(y.JsonMaTranPLO))
                    {
                        string ma = (string)o["MaPLO"];
                        if (!string.IsNullOrWhiteSpace(ma)) maTranMoi[ma.Trim()] = ((string)o["KyHieu"] ?? "").Trim();
                    }
                    coMaTranMoi = true;
                }
            }
            catch { }

            var maTran = new List<string[]>();
            foreach (DataRow r in _r.LayMaTranPLOHienTai(y.HocPhanId).Rows)
            {
                string ma = Convert.ToString(r["MaPLO"]).Trim();
                string kyHieuMoi;
                maTranMoi.TryGetValue(ma, out kyHieuMoi);
                maTran.Add(new[] { ma, r["KyHieu"] == DBNull.Value ? "" : Convert.ToString(r["KyHieu"]).Trim(), kyHieuMoi ?? "" });
            }

            ViewBag.MaCTDT = cu == null ? "" : Convert.ToString(cu["MaCTDT"]);
            ViewBag.SoSanh = dongSoSanh;
            ViewBag.CoDeXuat = moi != null;
            ViewBag.MaTran = maTran;
            ViewBag.CoMaTranMoi = coMaTranMoi;
            return View(y);
        }
    }
}
