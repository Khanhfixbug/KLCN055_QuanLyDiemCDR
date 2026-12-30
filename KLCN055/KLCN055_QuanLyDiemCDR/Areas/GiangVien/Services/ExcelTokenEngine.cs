using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Services
{
    public class ExcelTokenEngine : IDisposable
    {
        private ExcelPackage _pkg;

        public ExcelTokenEngine(string templatePath)
        {
            _pkg = new ExcelPackage(new FileInfo(templatePath));
        }

        // HELPER: chuẩn hóa tên sheet (bỏ dấu, lowercase, đ→d, bỏ space)
        // Dùng để tìm sheet chịu lỗi khi template dùng "CDR" mà code gọi "CĐR"
        private static string ChuanTenSheet(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Trim().ToLowerInvariant().Replace('đ', 'd').Replace('Đ', 'd');
            var norm = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in norm)
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            return sb.ToString().Replace(" ", "");
        }

        // Tìm worksheet theo tên — thử đúng tên trước, rồi thử theo tên chuẩn hóa
        private ExcelWorksheet FindSheet(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;

            // (1) Thử khớp chính xác
            var ws = _pkg.Workbook.Worksheets[name];
            if (ws != null) return ws;

            // (2) Chuẩn hóa và tìm tương đối
            var muon = ChuanTenSheet(name);
            foreach (var w in _pkg.Workbook.Worksheets)
            {
                if (w == null) continue;
                if (ChuanTenSheet(w.Name) == muon) return w;
            }
            return null;
        }

        /// <summary>Lấy worksheet theo tên (chịu lỗi dấu tiếng Việt)</summary>
        public ExcelWorksheet GetWorksheet(string name) => FindSheet(name);

        /// <summary>Tất cả worksheet</summary>
        public IEnumerable<ExcelWorksheet> AllWorksheets => _pkg.Workbook.Worksheets;

        /// <summary>Workbook (cho thao tác nâng cao)</summary>
        public ExcelWorkbook Workbook => _pkg.Workbook;

        /// <summary>Thêm worksheet mới (copy từ khuôn) — source cũng tìm chịu lỗi</summary>
        public ExcelWorksheet CopySheet(string sourceName, string newName)
        {
            var src = FindSheet(sourceName);
            if (src == null) return null;
            return _pkg.Workbook.Worksheets.Copy(src.Name, newName);
        }

        /// <summary>Ẩn worksheet</summary>
        public void HideSheet(string name, bool veryHidden = false)
        {
            var ws = FindSheet(name);
            if (ws != null)
                ws.Hidden = veryHidden ? eWorkSheetHidden.VeryHidden : eWorkSheetHidden.Hidden;
        }

        /// <summary>Hiện worksheet</summary>
        public void ShowSheet(string name)
        {
            var ws = FindSheet(name);
            if (ws != null) ws.Hidden = eWorkSheetHidden.Visible;
        }

        /// <summary>
        /// Chèn dòng mới sau dòng chỉ định, copy định dạng từ dòng khuôn
        /// (xử lý đúng ô merge dọc)
        /// </summary>
        public void InsertRowWithFormat(string sheetName, int insertAfterRow, int sourceRow)
        {
            var ws = FindSheet(sheetName);
            if (ws == null) return;

            int colCount = ws.Dimension?.End.Column ?? 20;

            // 1. Snapshot vùng merge TRƯỚC khi chèn (để so sánh đúng)
            var mergedRanges = (ws.MergedCells ?? Enumerable.Empty<string>())
                .Where(a => a != null)
                .Select(a => ws.Cells[a])
                .ToList();

            // 2. Chèn dòng trống
            ws.InsertRow(insertAfterRow + 1, 1);

            // 3. Copy cell-by-cell, bỏ qua ô thuộc vùng merge dọc
            for (int c = 1; c <= colCount; c++)
            {
                var sourceCell = ws.Cells[sourceRow, c];
                var targetCell = ws.Cells[insertAfterRow + 1, c];

                bool isVerticalMerged = false;
                foreach (var mr in mergedRanges)
                {
                    if (c >= mr.Start.Column && c <= mr.End.Column &&
                        sourceRow >= mr.Start.Row && sourceRow <= mr.End.Row &&
                        mr.Start.Row != mr.End.Row)
                    {
                        isVerticalMerged = true;
                        break;
                    }
                }

                if (!isVerticalMerged)
                {
                    targetCell.Value = sourceCell.Value;
                    CopyCellStyle(ws, sourceRow, c, insertAfterRow + 1, c);
                }
            }
        }

        /// <summary>
        /// Chèn cột mới bên phải cột chỉ định, copy định dạng từ cột khuôn
        /// (xử lý đúng ô merge ngang — không copy ô thuộc vùng merge nhiều cột)
        /// </summary>
        public void InsertColumnWithFormat(string sheetName, int insertAfterCol, int sourceCol)
        {
            var ws = FindSheet(sheetName);
            if (ws == null) return;

            int rowCount = ws.Dimension?.End.Row ?? 50;

            // 1. Snapshot vùng merge TRƯỚC khi chèn
            var mergedRanges = (ws.MergedCells ?? Enumerable.Empty<string>())
                .Where(a => a != null)
                .Select(a => ws.Cells[a])
                .ToList();

            // 2. Chèn cột trống
            ws.InsertColumn(insertAfterCol + 1, 1);

            // 3. Copy cell-by-cell, bỏ qua ô thuộc vùng merge ngang
            for (int r = 1; r <= rowCount; r++)
            {
                var sourceCell = ws.Cells[r, sourceCol];
                var targetCell = ws.Cells[r, insertAfterCol + 1];

                bool isHorizontalMerged = false;
                foreach (var mr in mergedRanges)
                {
                    if (r >= mr.Start.Row && r <= mr.End.Row &&
                        sourceCol >= mr.Start.Column && sourceCol <= mr.End.Column &&
                        mr.Start.Column != mr.End.Column)
                    {
                        isHorizontalMerged = true;
                        break;
                    }
                }

                if (!isHorizontalMerged)
                {
                    targetCell.Value = sourceCell.Value;
                    CopyCellStyle(ws, r, sourceCol, r, insertAfterCol + 1);
                }
            }
        }

        /// <summary>Xóa nội dung một vùng (giữ định dạng)</summary>
        public void ClearRange(string sheetName, int fromRow, int fromCol, int toRow, int toCol)
        {
            var ws = FindSheet(sheetName);
            if (ws == null) return;
            ws.Cells[fromRow, fromCol, toRow, toCol].Clear();
        }

        /// <summary>Thay token đơn {{...}} bằng giá trị thật trên TOÀN BỘ workbook</summary>
        public void ReplaceSimpleTokens(Dictionary<string, string> values)
        {
            if (values == null || values.Count == 0) return;

            foreach (var ws in _pkg.Workbook.Worksheets)
            {
                if (ws == null || ws.Dimension == null) continue;
                for (int r = 1; r <= ws.Dimension.End.Row; r++)
                {
                    for (int c = 1; c <= ws.Dimension.End.Column; c++)
                    {
                        var cell = ws.Cells[r, c];
                        var text = cell.Value?.ToString()?.Trim();
                        if (string.IsNullOrEmpty(text) || !text.Contains("{{")) continue;

                        string newText = text;
                        foreach (var kv in values)
                        {
                            newText = Regex.Replace(
                                newText,
                                @"\{\{" + Regex.Escape(kv.Key) + @"\}\}",
                                kv.Value ?? "");
                        }
                        if (newText != text) cell.Value = newText;
                    }
                }
            }
        }

        /// <summary>Đổi tên sheet (giữ nguyên nội dung) — tìm theo tên chịu lỗi</summary>
        public void RenameSheet(string oldName, string newName)
        {
            var ws = FindSheet(oldName);
            if (ws != null) ws.Name = newName;
        }

        /// <summary>Lưu ra byte[]</summary>
        public byte[] Save() => _pkg.GetAsByteArray();

        public void Dispose() => _pkg?.Dispose();

        /// <summary>
        /// Copy style từ ô nguồn sang ô đích (font, border, fill, alignment, number format)
        /// </summary>
        private void CopyCellStyle(ExcelWorksheet ws, int sourceRow, int sourceCol, int targetRow, int targetCol)
        {
            ws.Cells[targetRow, targetCol].StyleID = ws.Cells[sourceRow, sourceCol].StyleID;
        }
    }
}