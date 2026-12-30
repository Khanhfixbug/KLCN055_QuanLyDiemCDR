using System.Net.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;
using System.IO;
using System.Diagnostics;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.IO.Font;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace QuanLyCDR.Forms.CTDT
{
    public partial class frmMaTranCTDT : Form
    {
        private static readonly string[] PLO_COLS =
            { "PLO1","PLO2","PLO3","PLO4","PLO5","PLO6","PLO7","PLO8","PLO9" };

        private static readonly Dictionary<string, string> MIEN_KY_HIEU = new Dictionary<string, string>
        {
            { "PLO1", "C" }, { "PLO2", "C" },
            { "PLO3", "P" }, { "PLO4", "P" },
            { "PLO5", "A" },
            { "PLO6", "P" }, { "PLO7", "P" },
            { "PLO8", "R" },
            { "PLO9", "P" }
        };

        private readonly List<string> _tatCaKyHieu = new List<string>();
        private readonly Dictionary<string, DataTable> _bangKyHieuTheoCot = new Dictionary<string, DataTable>();
        private readonly Dictionary<string, int> _ploByCol = new Dictionary<string, int>();
        private bool _dangLoad = false;

        // ===== BỘ LỌC NHANH =====
        private DataTable _dtGocMT = null;
        private bool _dangNapLocMT = false;

        public frmMaTranCTDT()
        {
            InitializeComponent();
            if (AppSession.LaTBM) this.Text += " (chỉ xem – TBM không sửa ma trận, gửi yêu cầu qua BCN Khoa)";
            LoadTatCaKyHieu();
            LoadCTDTCombo();
            if (cboCTDT.Items.Count > 0) cboCTDT.SelectedIndex = 0;
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            TaiLaiDuLieu();
        }

        private void LoadCTDTCombo()
        {
            UIHelper.FillCombo(cboCTDT,
                ApiClient.LayBang("api/ctdt/combo"),
                "TenCTDT", "CTDTId");
        }

        private void LoadTatCaKyHieu()
        {
            _tatCaKyHieu.Clear();
            // Bảng DanhMucMucDoNangLuc không có trong CSDL nên trước đây luôn rơi vào danh sách mặc định này.
            _tatCaKyHieu.AddRange(new[] { "C1","C2","C3","C4","C5","C6","P1","P2","P3","P4","P5",
                                          "A1","A2","A3","A4","A5","R1","R2","R3","R4","R5" });
        }

        private DataTable BangKyHieuCuaCot(string colName)
        {
            if (_bangKyHieuTheoCot.TryGetValue(colName, out DataTable dt)) return dt;
            string mien = MIEN_KY_HIEU.ContainsKey(colName) ? MIEN_KY_HIEU[colName] : "";
            dt = new DataTable();
            dt.Columns.Add("MaMucDo", typeof(string));
            dt.Rows.Add("");
            foreach (var ma in _tatCaKyHieu)
                if (string.IsNullOrEmpty(mien) || ma.StartsWith(mien)) dt.Rows.Add(ma);
            _bangKyHieuTheoCot[colName] = dt;
            return dt;
        }

        private void cboCTDT_SelectedIndexChanged(object sender, EventArgs e) { TaiLaiDuLieu(); }

        private void TaiLaiDuLieu()
        {
            var ct = UIHelper.LayGiaTriCombo(cboCTDT);
            if (ct == null) return;

            _ploByCol.Clear();
            var dtPlo = ApiClient.LayBang("api/ctdt/" + Convert.ToInt32(ct) + "/plo");
            foreach (DataRow r in dtPlo.Rows)
                _ploByCol[r["MaPLO"].ToString()] = Convert.ToInt32(r["PLOId"]);

            LoadData();
        }

        private void LoadData()
        {
            var ct = UIHelper.LayGiaTriCombo(cboCTDT);
            if (ct == null) { dgvMain.DataSource = null; return; }

            _dangLoad = true;
            dgvMain.DataSource = ApiClient.LayBang("api/ctdt/" + Convert.ToInt32(ct) + "/matran");

            dgvMain.Columns["HocPhanId"].Visible = false;

            foreach (DataGridViewColumn c in dgvMain.Columns)
                c.ReadOnly = AppSession.LaTBM || Array.IndexOf(PLO_COLS, c.Name) < 0;   // TBM chỉ xem

            foreach (var colName in PLO_COLS)
            {
                if (dgvMain.Columns[colName] is DataGridViewComboBoxColumn) continue;
                var cb = new DataGridViewComboBoxColumn
                {
                    Name = colName,
                    HeaderText = colName,
                    DataPropertyName = colName,
                    DataSource = BangKyHieuCuaCot(colName),
                    ValueMember = "MaMucDo",
                    DisplayMember = "MaMucDo",
                    DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    FlatStyle = FlatStyle.Flat,
                    ReadOnly = AppSession.LaTBM
                };
                int idx = dgvMain.Columns[colName].Index;
                dgvMain.Columns.Remove(colName);
                dgvMain.Columns.Insert(idx, cb);
            }
            _dangLoad = false;
        }

        // BỘ LỌC: KHỐI KT + LOẠI HP + TÌM TÊN/MÃ
        private void dgvMain_DataSourceChanged(object sender, EventArgs e)
        {
            if (_dangNapLocMT) return;
            if (dgvMain.DataSource is DataTable dt && !ReferenceEquals(dt, _dtGocMT))
            {
                _dtGocMT = dt;
                NapComboLocMT();
                ApDungLocMT();
            }
        }

        private void NapComboLocMT()
        {
            _dangNapLocMT = true;
            try
            {
                string k = cboLocKhoi.SelectedIndex > 0 ? cboLocKhoi.Text : null;
                string l = cboLocLoai.SelectedIndex > 0 ? cboLocLoai.Text : null;
                cboLocKhoi.Items.Clear(); cboLocKhoi.Items.Add("-- Tất cả khối --");
                cboLocLoai.Items.Clear(); cboLocLoai.Items.Add("-- Tất cả loại --");
                if (_dtGocMT != null)
                    foreach (DataRow r in _dtGocMT.Rows)
                    {
                        string kk = r["KhoiKienThuc"]?.ToString() ?? "";
                        if (kk.Length > 0 && !cboLocKhoi.Items.Contains(kk)) cboLocKhoi.Items.Add(kk);
                        string ll = r["LoaiHP"]?.ToString() ?? "";
                        if (ll.Length > 0 && !cboLocLoai.Items.Contains(ll)) cboLocLoai.Items.Add(ll);
                    }
                cboLocKhoi.SelectedIndex = (k == null || cboLocKhoi.Items.IndexOf(k) < 0) ? 0 : cboLocKhoi.Items.IndexOf(k);
                cboLocLoai.SelectedIndex = (l == null || cboLocLoai.Items.IndexOf(l) < 0) ? 0 : cboLocLoai.Items.IndexOf(l);
            }
            finally { _dangNapLocMT = false; }
        }

        private void ApDungLocMT()
        {
            if (_dtGocMT == null) return;
            var dk = new List<string>();
            if (cboLocKhoi.SelectedIndex > 0)
                dk.Add($"KhoiKienThuc = '{cboLocKhoi.Text.Replace("'", "''")}'");
            if (cboLocLoai.SelectedIndex > 0)
                dk.Add($"LoaiHP = '{cboLocLoai.Text.Replace("'", "''")}'");
            string kw = (txtLocTen.Text ?? "").Trim();
            if (kw.Length > 0)
            {
                string esc = kw.Replace("'", "''").Replace("[", "[[]]").Replace("%", "[%]").Replace("_", "[_]");
                dk.Add($"(TenMonHoc LIKE '%{esc}%' OR MaHocPhan LIKE '%{esc}%' OR MaTuQuan LIKE '%{esc}%')");
            }
            object moi = (dk.Count == 0)
                ? (object)_dtGocMT
                : new DataView(_dtGocMT, string.Join(" AND ", dk), "", DataViewRowState.CurrentRows);
            if (!ReferenceEquals(dgvMain.DataSource, moi))
            {
                _dangNapLocMT = true;
                dgvMain.DataSource = moi;
                _dangNapLocMT = false;
            }
        }

        private void cboLocKhoi_SelectedIndexChanged(object sender, EventArgs e) { if (!_dangNapLocMT) ApDungLocMT(); }
        private void cboLocLoai_SelectedIndexChanged(object sender, EventArgs e) { if (!_dangNapLocMT) ApDungLocMT(); }
        private void txtLocTen_TextChanged(object sender, EventArgs e) => ApDungLocMT();
        private void btnXoaLoc_Click(object sender, EventArgs e)
        {
            cboLocKhoi.SelectedIndex = 0; cboLocLoai.SelectedIndex = 0; txtLocTen.Text = "";
        }

        // SỰ KIỆN LƯỚI (GIỮ NGUYÊN)
        private void dgvMain_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvMain.IsCurrentCellDirty)
                dgvMain.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvMain_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_dangLoad || e.RowIndex < 0 || AppSession.LaTBM) return;
            string colName = dgvMain.Columns[e.ColumnIndex].Name;
            if (Array.IndexOf(PLO_COLS, colName) < 0) return;

            var row = dgvMain.Rows[e.RowIndex];
            if (row.Cells["HocPhanId"].Value == null || row.Cells["HocPhanId"].Value == DBNull.Value) return;
            int hpId = Convert.ToInt32(row.Cells["HocPhanId"].Value);
            if (!_ploByCol.TryGetValue(colName, out int ploId)) return;

            string kh = row.Cells[e.ColumnIndex].Value?.ToString() ?? "";
            try
            {
                ApiClient.Gui<object>(HttpMethod.Put, "api/ctdt/matran/o", new { hp = hpId, p = ploId, kh });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu ô ma trận:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadData();
            }
        }

        private void dgvMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete || dgvMain.CurrentCell == null || AppSession.LaTBM) return;
            string colName = dgvMain.Columns[dgvMain.CurrentCell.ColumnIndex].Name;
            if (Array.IndexOf(PLO_COLS, colName) < 0) return;
            dgvMain.CurrentCell.Value = "";
            e.Handled = true;
        }

        private void dgvMain_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void btnThemHP_Click(object sender, EventArgs e)
        {
            var f = new frmHocPhan();
            f.MdiParent = this.MdiParent;
            f.FormClosed += (s2, e2) => TaiLaiDuLieu();
            f.Show();
        }

        // ===== XUẤT PDF: GIỮ NGUYÊN TOÀN BỘ NHƯ BẢN HIỆN TẠI CỦA BẠN =====
        private void btnXuatPdf_Click(object sender, EventArgs e)
        {
            var ct = UIHelper.LayGiaTriCombo(cboCTDT);
            if (ct == null || dgvMain.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenCTDT = cboCTDT.Text.Replace(" ", "_").Replace("-", "");
            string tenFileMacDinh = $"MaTran_{tenCTDT}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Files (*.pdf)|*.pdf";
                sfd.FileName = tenFileMacDinh;
                sfd.Title = "Chọn vị trí lưu file ma trận PDF";

                if (sfd.ShowDialog() != DialogResult.OK) return;
                string duongDan = sfd.FileName;

                try
                {
                    string thuMucFont = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
                    PdfFont fontThuong = PdfFontFactory.CreateFont(
                        Path.Combine(thuMucFont, "arial.ttf"), PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);
                    PdfFont fontDam = PdfFontFactory.CreateFont(
                        Path.Combine(thuMucFont, "arialbd.ttf"), PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);
                    PdfFont fontNghieng = PdfFontFactory.CreateFont(
                        Path.Combine(thuMucFont, "ariali.ttf"), PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);

                    Paragraph Chu(string text, float coChu, bool dam = false, bool nghieng = false, Color mau = null)
                    {
                        PdfFont f = dam ? fontDam : (nghieng ? fontNghieng : fontThuong);
                        var p = new Paragraph(text).SetFont(f).SetFontSize(coChu);
                        if (mau != null) p.SetFontColor(mau);
                        return p;
                    }

                    Color mauXanh = new DeviceRgb(22, 73, 126);
                    Color mauXamNhat = new DeviceRgb(80, 80, 80);
                    Color mauXamChanTrang = ColorConstants.DARK_GRAY;

                    using (FileStream fs = new FileStream(duongDan, FileMode.Create))
                    using (PdfWriter writer = new PdfWriter(fs))
                    using (PdfDocument pdfDoc = new PdfDocument(writer))
                    {
                        pdfDoc.SetDefaultPageSize(iText.Kernel.Geom.PageSize.A4.Rotate());
                        using (Document doc = new Document(pdfDoc))
                        {
                            doc.SetMargins(20f, 15f, 20f, 15f);

                            var tieuDe = Chu("MA TRẬN HỌC PHẦN – CHUẨN ĐẦU RA (PLO)", 15, dam: true, mau: mauXanh)
                                .SetTextAlignment(TextAlignment.CENTER).SetMarginBottom(4f);
                            doc.Add(tieuDe);

                            var phuDe = Chu(
                                $"Chương trình đào tạo: {cboCTDT.Text}\n" +
                                $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}     |     Người xuất: {AppSession.HoTen ?? ""}",
                                9, nghieng: true, mau: mauXamNhat)
                                .SetTextAlignment(TextAlignment.CENTER).SetMarginBottom(10f);
                            doc.Add(phuDe);

                            float[] widths = { 20f, 65f, 60f, 180f, 75f, 30f, 55f,
                                       28f, 28f, 28f, 28f, 28f, 28f, 28f, 28f, 28f };
                            Table table = new Table(UnitValue.CreatePointArray(widths));

                            string[] headers = { "STT", "Mã HP", "Mã tự quản", "Tên môn học", "Khối kiến thức",
                                         "Số TC", "Loại HP",
                                         "PLO1","PLO2","PLO3","PLO4","PLO5","PLO6","PLO7","PLO8","PLO9" };
                            foreach (string h in headers)
                            {
                                Cell cell = new Cell()
                                    .Add(Chu(h, 8.5f, dam: true, mau: ColorConstants.WHITE))
                                    .SetBackgroundColor(mauXanh)
                                    .SetTextAlignment(TextAlignment.CENTER)
                                    .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                                    .SetPadding(3f).SetMinHeight(20f);
                                table.AddHeaderCell(cell);
                            }

                            string[] cols = headers;
                            foreach (DataGridViewRow row in dgvMain.Rows)
                            {
                                if (row.IsNewRow) continue;
                                foreach (string col in cols)
                                {
                                    if (!dgvMain.Columns.Contains(col)) continue;
                                    object val = row.Cells[col].Value;
                                    string valStr = val != null ? val.ToString().Trim() : "";

                                    bool dam = col.StartsWith("PLO") && !string.IsNullOrEmpty(valStr);
                                    float coChu = dam ? 8.5f : 8f;

                                    Cell cell = new Cell()
                                        .Add(Chu(valStr, coChu, dam: dam, mau: ColorConstants.BLACK))
                                        .SetPadding(2.5f).SetVerticalAlignment(VerticalAlignment.MIDDLE);

                                    if (col == "STT" || col == "SoTinChi" || col.StartsWith("PLO"))
                                        cell.SetTextAlignment(TextAlignment.CENTER);

                                    if (col.StartsWith("PLO") && !string.IsNullOrEmpty(valStr))
                                    {
                                        if (valStr.StartsWith("C4") || valStr.StartsWith("C5") || valStr.StartsWith("C6"))
                                            cell.SetBackgroundColor(new DeviceRgb(200, 230, 201));
                                        else if (valStr.StartsWith("C3") || valStr.StartsWith("P3") || valStr.StartsWith("A3"))
                                            cell.SetBackgroundColor(new DeviceRgb(255, 249, 196));
                                        else
                                            cell.SetBackgroundColor(new DeviceRgb(255, 224, 178));
                                    }
                                    table.AddCell(cell);
                                }
                            }

                            doc.Add(table);

                            var ghiChu = Chu(
                                "\nGhi chú mức năng lực:\n" +
                                "• C (Nhận thức): C1 Nhớ – C2 Hiểu – C3 Vận dụng – C4 Phân tích – C5 Đánh giá – C6 Sáng tạo\n" +
                                "• P (Kỹ năng): P1 Bắt chước – P2 Thao tác – P3 Chính xác – P4 Phối hợp – P5 Thuần thục\n" +
                                "• A (Thái độ): A1 Tiếp nhận – A2 Đáp ứng – A3 Đánh giá – A4 Tổ chức – A5 Phẩm chất\n" +
                                "• R (Trách nhiệm): R1 – R5",
                                7.5f, nghieng: true, mau: mauXamChanTrang).SetMarginTop(6f);
                            doc.Add(ghiChu);

                            var chanTrang = Chu($"Hệ thống Quản lý Điểm CDR (OBE) – {AppSession.HoTen ?? ""}",
                                7.5f, nghieng: true, mau: mauXamChanTrang)
                                .SetTextAlignment(TextAlignment.CENTER).SetMarginTop(10f);
                            doc.Add(chanTrang);
                        }
                    }

                    var kq = MessageBox.Show(
                        $"Xuất ma trận PDF thành công \n\n{Path.GetFileName(duongDan)}\n\nBạn có muốn mở file ngay không?",
                        "Hoàn tất", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (kq == DialogResult.Yes)
                        Process.Start(new ProcessStartInfo(duongDan) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất PDF:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}