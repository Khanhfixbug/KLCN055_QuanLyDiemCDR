using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;   // ← BẮT BUỘC: sửa CS0246 DeCuongXuatDTO + CS1503 ở Controller

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Helpers
{
    /// <summary>
    /// Sinh đề cương .docx chuẩn Office Open XML KHÔNG cần thư viện ngoài:
    /// tự viết word/document.xml rồi đóng gói zip ([Content_Types].xml + _rels/.rels).
    /// </summary>
    public static class DeCuongWordBuilder
    {
        /* ================= TIỆN ÍCH XML ================= */
        private static string Safe(string s) { return s ?? ""; }

        private static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
                    .Replace("\"", "&quot;").Replace("'", "&apos;");
        }

        /* Đoạn văn; sz tính bằng nửa điểm (26 = 13pt) */
        private static string P(string text, bool bold = false, int sz = 26)
        {
            var rpr = (bold ? "<w:b/>" : "") + $"<w:sz w:val=\"{sz}\"/><w:szCs w:val=\"{sz}\"/>";
            return $"<w:p><w:r><w:rPr>{rpr}</w:rPr><w:t xml:space=\"preserve\">{Esc(text)}</w:t></w:r></w:p>";
        }

        private static string TieuDe(string text) { return P(text, true, 28); }

        /* Ô bảng: xuống dòng trong nội dung → <w:br/> */
        private static string Cell(string text, bool bold)
        {
            var t = Esc(text).Replace("\r\n", "\n")
                             .Replace("\n", "</w:t><w:br/><w:t xml:space=\"preserve\">");
            return "<w:tc><w:p><w:r><w:rPr>" + (bold ? "<w:b/>" : "") + "</w:rPr>" +
                   "<w:t xml:space=\"preserve\">" + t + "</w:t></w:r></w:p></w:tc>";
        }

        private static string Row(string[] cells, bool bold)
        {
            var sb = new StringBuilder("<w:tr>");
            foreach (var c in cells) sb.Append(Cell(c, bold));
            sb.Append("</w:tr>");
            return sb.ToString();
        }

        private static string Bang(string[] head, IEnumerable<string[]> rows)
        {
            var sb = new StringBuilder();
            sb.Append("<w:tbl><w:tblPr><w:tblW w:w=\"5000\" w:type=\"pct\"/><w:tblBorders>" +
                      "<w:top w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"000000\"/>" +
                      "<w:left w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"000000\"/>" +
                      "<w:bottom w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"000000\"/>" +
                      "<w:right w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"000000\"/>" +
                      "<w:insideH w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"000000\"/>" +
                      "<w:insideV w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"000000\"/>" +
                      "</w:tblBorders></w:tblPr><w:tblGrid>");
            for (int i = 0; i < head.Length; i++) sb.Append("<w:gridCol w:w=\"1800\"/>");
            sb.Append("</w:tblGrid>");
            sb.Append(Row(head, true));
            foreach (var r in rows) sb.Append(Row(r, false));
            sb.Append("</w:tbl>");
            return sb.ToString();
        }

        /* ================= NỘI DUNG 12 MỤC + PHỤ LỤC ================= */
        public static byte[] Dung(DeCuongXuatDTO dl)
        {
            var b = new StringBuilder();
            b.Append(P("ĐỀ CƯƠNG CHI TIẾT", true, 32));
            b.Append(P("HỌC PHẦN " + Safe(dl.TenMonHoc).ToUpper(), true, 30));

            b.Append(TieuDe("1. THÔNG TIN TỔNG QUÁT"));
            b.Append(P($"Tên học phần (tiếng Việt): {dl.TenMonHoc}"));
            b.Append(P($"Tên học phần (tiếng Anh): {dl.TenTiengAnh}"));
            b.Append(P("Trình độ: Đại học"));
            b.Append(P($"Mã học phần: {dl.MaHocPhan}   Mã tự quản: {dl.MaTuQuan}"));
            b.Append(P($"Thuộc khối kiến thức: {dl.KhoiKienThuc}   Loại học phần: {dl.LoaiHP}"));
            b.Append(P($"Đơn vị phụ trách: {dl.DonViPhuTrach}"));
            b.Append(P($"Số tín chỉ: {dl.SoTinChi} ({dl.SoTietLyThuyet},{dl.SoTietTH})"));
            b.Append(P($"Số giờ tự học: {dl.SoGioTuHoc}"));
            b.Append(P($"Tiên quyết: {dl.HocPhanTienQuyet}; Học trước: {dl.HocPhanHocTruoc}; Song hành: {dl.HocPhanSongHanh}"));

            b.Append(TieuDe("2. THÔNG TIN GIẢNG VIÊN"));
            b.Append(Bang(new[] { "STT", "Họ và tên", "Email", "Đơn vị công tác" },
                          dl.GiangViens.Select((g, i) => new[] { (i + 1) + ".", g.HoTen, g.Email, g.DonVi })));

            b.Append(TieuDe("3. MÔ TẢ HỌC PHẦN"));
            b.Append(P(dl.MoTaHocPhan));

            b.Append(TieuDe("4. MỤC TIÊU HỌC PHẦN"));
            b.Append(Bang(new[] { "Mục tiêu", "Mô tả mục tiêu", "Chuẩn đầu ra của CTĐT", "Trình độ năng lực" },
                          dl.MucTieus.Select(m => new[] { m.MaMucTieu, m.MoTa, m.PLOLienQuan, (m.MucNangLuc ?? 0).ToString() })));

            b.Append(TieuDe("5. CHUẨN ĐẦU RA HỌC PHẦN"));
            b.Append(P("Chuẩn đầu ra (CĐR) chi tiết của học phần (*) như sau:"));
            b.Append(Bang(new[] { "Mục tiêu học phần", "CĐR học phần", "Mô tả CĐR", "Trình độ năng lực" },
                          dl.CLOs.Select(c => new[] { c.MaMucTieu ?? "", c.MaCLO + " *", c.MoTa, c.MucNangLuc.ToString() })));

            b.Append(TieuDe("6. NỘI DUNG HỌC PHẦN"));
            b.Append(P("6.1. Phân bố thời gian tổng quát", true));
            var chuongRows = dl.Chuongs.Select((c, i) => new[] {
                (i + 1) + ".", c.TenChuong, c.CLODapUng ?? "",
                (c.SoTietLyThuyet ?? 0).ToString(), (c.SoTietTH ?? 0).ToString(), (c.SoGioTuHoc ?? 0).ToString()
            }).ToList();
            chuongRows.Add(new[] { "Tổng", "Tổng", "Tổng",
                dl.Chuongs.Sum(c => c.SoTietLyThuyet ?? 0).ToString(),
                dl.Chuongs.Sum(c => c.SoTietTH ?? 0).ToString(),
                dl.Chuongs.Sum(c => c.SoGioTuHoc ?? 0).ToString() });
            b.Append(Bang(new[] { "STT", "Tên chương/bài", "CĐR đáp ứng", "Lý thuyết", "TN/TH", "Tự học" }, chuongRows));

            b.Append(P("6.2. Nội dung chi tiết", true));
            int ic = 1;
            foreach (var c in dl.Chuongs)
            {
                b.Append(P($"Chương {ic++}. {c.TenChuong}", true));
                foreach (var line in Safe(c.NoiDungChiTiet).Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
                    b.Append(P(line.Trim()));
            }

            b.Append(TieuDe("7. PHƯƠNG PHÁP DẠY VÀ HỌC"));
            b.Append(Bang(new[] { "PP giảng dạy", "PP học tập", "Kiến thức", "Kỹ năng cá nhân", "Kỹ năng nhóm", "Năng lực tự chủ" },
                          dl.PhuongPhaps.Select(p => new[] { p.TenPhuongPhap, p.TenCachHoc, p.CloKienThuc, p.CloKyNangCaNhan, p.CloNhom, p.CloTuChu })));

            b.Append(TieuDe("8. ĐÁNH GIÁ HỌC PHẦN"));
            b.Append(P("Thang điểm đánh giá: 10/10"));
            var kh = new List<string[]> { new[] { "QUÁ TRÌNH", "", "", dl.TyLeQT.ToString("0.##"), "" } };
            kh.AddRange(dl.BaiKiemTraMau.Where(x => x.LaQuaTrinh).Select(x => new[] {
                x.TenBaiKiemTra, x.ThoiDiem ?? "Suốt quá trình học",
                string.IsNullOrEmpty(x.CLOs) ? "Không đánh giá CĐR" : x.CLOs,
                x.TiLePhanTram.ToString("0.##"), x.MaRubric }));
            kh.Add(new[] { "THI CUỐI KỲ", "", "", dl.TyLeCK.ToString("0.##"), "" });
            kh.AddRange(dl.BaiKiemTraMau.Where(x => !x.LaQuaTrinh).Select(x => new[] {
                x.TenBaiKiemTra, x.ThoiDiem ?? "Sau khi kết thúc học phần",
                string.IsNullOrEmpty(x.CLOs) ? dl.CLOAll : x.CLOs,
                x.TiLePhanTram.ToString("0.##"), x.MaRubric }));
            b.Append(Bang(new[] { "Nội dung đánh giá", "Thời điểm", "Chuẩn đầu ra", "Tỉ lệ (%)", "Rubric" }, kh));

            b.Append(TieuDe("9. NGUỒN HỌC LIỆU"));
            foreach (var nhom in dl.TaiLieus.GroupBy(t => t.LoaiTaiLieu))
            {
                b.Append(P(nhom.Key == "GiaoTrinh" ? "Sách, giáo trình chính:"
                         : nhom.Key == "ThamKhao" ? "Tài liệu tham khảo:" : "Phần mềm:", true));
                int i = 1;
                foreach (var t in nhom) b.Append(P($"[{i++}] {t.TenTaiLieu}"));
            }

            b.Append(TieuDe("10. QUY ĐỊNH CỦA HỌC PHẦN"));
            b.Append(P("Người học có nhiệm vụ:"));
            b.Append(P("1. Tham dự trên 75% giờ học lý thuyết;"));
            b.Append(P("2. Chủ động lên kế hoạch học tập, đọc tài liệu trước, ôn tập và tự kiểm tra kiến thức;"));
            b.Append(P("3. Tích cực tham gia thảo luận, trình bày, vấn đáp và hoạt động nhóm;"));
            b.Append(P("4. Hoàn thành đầy đủ, trung thực các bài tập cá nhân, bài tập nhóm theo yêu cầu;"));
            b.Append(P("5. Dự kiểm tra trên lớp (nếu có) và thi cuối học phần."));

            b.Append(TieuDe("11. HƯỚNG DẪN THỰC HIỆN"));
            b.Append(P($"- Phạm vi áp dụng: chương trình đại học ngành {dl.TenNganh} từ khóa {dl.KhoaHoc};"));
            b.Append(P("- Giảng viên: dùng đề cương làm cơ sở chuẩn bị bài giảng, lên kế hoạch giảng dạy và đánh giá kết quả học tập;"));
            b.Append(P("- Người học: dùng đề cương làm cơ sở nắm thông tin chi tiết và xác định phương pháp học tập phù hợp."));

            b.Append(TieuDe("12. PHÊ DUYỆT"));
            b.Append(P($"Ngày phê duyệt: {(dl.NgayDuyet.HasValue ? dl.NgayDuyet.Value.ToString("dd/MM/yyyy") : "")}   Lần: {dl.LanPheDuyet}"));
            b.Append(Bang(new[] { "Trưởng khoa", "Trưởng bộ môn", "Chủ nhiệm học phần" },
                          new[] { new[] { dl.TenKhoa, dl.TenTBM, dl.TenCNHP } }));

            int pl = 1;
            foreach (var x in dl.BaiKiemTraMau.Where(t => t.TieuChi.Count > 0))
            {
                b.Append(P($"Phụ lục {pl++}. Rubric: {x.TenBaiKiemTra} ({x.TiLePhanTram:0.##}%)", true));
                b.Append(Bang(new[] { "Tiêu chí", "CLO", "Mức NL", "Điểm tối đa" },
                              x.TieuChi.Select(t => new[] { t.TenTieuChi, t.MaCLO ?? "", (t.MucNangLuc ?? 0).ToString(), t.DiemToiDa.ToString("0.##") })));
            }

            var documentXml =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
                "<w:body>" + b +
                "<w:sectPr><w:pgSz w:w=\"11906\" w:h=\"16838\"/>" +
                "<w:pgMar w:top=\"1134\" w:right=\"1134\" w:bottom=\"1134\" w:left=\"1440\" w:header=\"708\" w:footer=\"708\" w:gutter=\"0\"/>" +
                "</w:sectPr></w:body></w:document>";

            return DongGoiDocx(documentXml);
        }

        /* ================= ĐÓNG GÓI .DOCX (zip 3 thành phần tối thiểu) ================= */
        private static byte[] DongGoiDocx(string documentXml)
        {
            const string contentTypes =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                "<Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/>" +
                "</Types>";
            const string rels =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/>" +
                "</Relationships>";

            using (var ms = new MemoryStream())
            {
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
                {
                    ThemEntry(zip, "[Content_Types].xml", contentTypes);
                    ThemEntry(zip, "_rels/.rels", rels);
                    ThemEntry(zip, "word/document.xml", documentXml);
                }
                return ms.ToArray();
            }
        }

        private static void ThemEntry(ZipArchive zip, string name, string content)
        {
            var e = zip.CreateEntry(name, CompressionLevel.Optimal);
            using (var s = e.Open())
            using (var w = new StreamWriter(s, new UTF8Encoding(false)))
                w.Write(content);
        }
    }
}