using System.Net.Http;
using ClosedXML.Excel;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.OBE
{
    public partial class frmTBM_ImportLopHocPhan : Form
    {
        private DataTable _dtPreview;
        private string _duongDanFile;
        private List<string> _dsMonThuocBoMon = new List<string>();
        

        public frmTBM_ImportLopHocPhan()
        {
            InitializeComponent();
            LoadComboCTDT();
            LoadHocKyCombo();
            LoadDanhSachMonThuocBoMon();
            dgvPreview.AutoGenerateColumns = true;
        }

        // Combo CTĐT tạo bằng code, đặt bên trái combo Học kỳ (chỉnh Left/Width nếu chồng lên control khác)

        private void LoadComboCTDT()
        {
            var dt = ApiClient.LayBang("api/hocphan/combo-ctdt");

            cboCTDT.DataSource = null;
            cboCTDT.DisplayMember = "Ten";
            cboCTDT.ValueMember = "MaCTDT";
            cboCTDT.DataSource = dt;

            cboCTDT.SelectedIndexChanged -= cboCTDT_SelectedIndexChanged;
            cboCTDT.SelectedIndexChanged += cboCTDT_SelectedIndexChanged;

            if (dt.Rows.Count > 0)
                cboCTDT.SelectedIndex = 0;
        }

        private void cboCTDT_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHocKyCombo();
            DocVaHienThiPreview();   // ràng buộc phụ thuộc CTĐT (mã HP trong CTĐT, khóa của lớp)
        }


        private void LoadHocKyCombo()
        {
            string ma = cboCTDT?.SelectedValue?.ToString();
            var dt = ApiClient.LayBang("api/import-lophocphan/combo-hocky" + ApiClient.Q(new { maCTDT = (object)ma }));
            cboHocKy.DataSource = dt;
            cboHocKy.DisplayMember = "Ten";
            cboHocKy.ValueMember = "HocKyId";
        }

        private void LoadDanhSachMonThuocBoMon()
        {
            try
            {
                var dt = ApiClient.LayBang("api/import-lophocphan/hocphan-cuatoi");

                _dsMonThuocBoMon = dt.AsEnumerable()
                    .Select(r => r["MaHocPhan"].ToString())
                    .Distinct()
                    .ToList();

                lblBoMonHienTai.Text = "Bộ môn: " +
                    (dt.Rows.Count > 0 ? dt.Rows[0]["TenBoMon"] : "(chưa gán)") +
                    $" — {_dsMonThuocBoMon.Count} học phần";
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private void btnChonFile_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog
            {
                Filter = "Excel Workbook (*.xlsx;*.xlsm;*.xltx;*.xltm)|*.xlsx;*.xlsm;*.xltx;*.xltm",
                Title = "Chọn file danh sách lớp học phần"
            })
            {
                if (ofd.ShowDialog() != DialogResult.OK) return;
                _duongDanFile = ofd.FileName;
                lblTenFile.Text = Path.GetFileName(_duongDanFile);
                DocVaHienThiPreview();
            }
        }

        /* Đọc file theo dòng tiêu đề (như web): Mã LHP, Mã HP, Tên môn học, Mã GV, GV dự kiến, Sĩ số, Phòng,
           tên lớp (Lớp dự kiến / Tên lớp, VD 16DHTH12) và các cột phụ Số TC, Số tiết LT, Số tiết TH, Khoa chủ quản.
           Xem trước = gọi API import ở chế độ xemTruoc: server chạy đủ ràng buộc rồi hoàn tác, không ghi gì. */
        private List<Dictionary<string, object>> _dsDong = new List<Dictionary<string, object>>();

        private static int TimCot(List<string> tieuDe, params Func<string, bool>[] dieuKien)
        {
            foreach (var dk in dieuKien)
            {
                int i = tieuDe.FindIndex(x => dk(x));
                if (i >= 0) return i;
            }
            return -1;
        }

        private List<Dictionary<string, object>> DocFile()
        {
            var ds = new List<Dictionary<string, object>>();
            using (var wb = new XLWorkbook(_duongDanFile))
            {
                var ws = wb.Worksheet(1);
                var dong = ws.RowsUsed().ToList();
                int iTieuDe = -1, soCot = 0;
                var cot = new Dictionary<string, int>();
                for (int i = 0; i < dong.Count && iTieuDe < 0; i++)
                {
                    soCot = dong[i].LastCellUsed()?.Address.ColumnNumber ?? 0;
                    var td = Enumerable.Range(1, soCot).Select(c => dong[i].Cell(c).GetString().Trim().ToLower()).ToList();
                    int maLhp = TimCot(td, x => x.Contains("mã lhp") || x.Contains("mã lớp học phần") || x.Contains("mã lớp hp"));
                    int maHp = TimCot(td, x => x.Contains("mã hp") || x == "mã học phần");
                    if (maLhp < 0 || maHp < 0) continue;
                    iTieuDe = i;
                    cot["MaLopHP"] = maLhp; cot["MaHocPhan"] = maHp;
                    cot["TenMonHoc"] = TimCot(td, x => x.Contains("tên môn học"));
                    cot["MaGVDuKien"] = TimCot(td, x => x.Contains("mã gv"));
                    cot["TenGVDuKien"] = TimCot(td, x => x.Contains("giảng viên dự kiến"), x => x.Contains("gv dự kiến"));
                    cot["SiSo"] = TimCot(td, x => x.Contains("sĩ số"));
                    cot["Phong"] = TimCot(td, x => x.Contains("phòng"));
                    cot["LopDuKien"] = TimCot(td, x => x.Contains("lớp dự kiến"), x => x.Contains("tên lớp") && !x.Contains("học phần"),
                                                  x => x.Contains("lớp sinh viên"), x => x == "lớp");
                    cot["SoTinChi"] = TimCot(td, x => x == "số tc" || x == "stc" || x == "số tín chỉ" || x == "tín chỉ");
                    cot["SoTietLT"] = TimCot(td, x => x.Contains("tiết lt") || x.Contains("tiết lý thuyết") || x == "lt");
                    cot["SoTietTH"] = TimCot(td, x => x.Contains("tiết th") || x.Contains("tiết thực hành") || x == "th");
                    cot["KhoaChuQuan"] = TimCot(td, x => x.Contains("khoa chủ quản") || x.Contains("khoa quản lý"), x => x == "khoa");
                }
                if (iTieuDe < 0) throw new Exception("Không tìm thấy dòng tiêu đề chứa \"Mã LHP\" (hoặc \"Mã lớp học phần\") và \"Mã HP\".");

                for (int i = iTieuDe + 1; i < dong.Count; i++)
                {
                    Func<string, string> g = k => cot[k] < 0 ? "" : dong[i].Cell(cot[k] + 1).GetString().Trim();
                    if (g("MaLopHP") == "" && g("MaHocPhan") == "") continue;
                    var d = new Dictionary<string, object>();
                    foreach (var k in cot.Keys) d[k] = g(k);
                    d["SiSo"] = int.TryParse(g("SiSo"), out int s) ? (object)s : null;
                    ds.Add(d);
                }
            }
            return ds;
        }

        private void DocVaHienThiPreview()
        {
            if (string.IsNullOrEmpty(_duongDanFile)) return;
            try
            {
                if (cboCTDT?.SelectedValue == null) { MessageBox.Show("Vui lòng chọn Chương trình đào tạo trước."); return; }
                _dsDong = DocFile();
                if (_dsDong.Count == 0) { MessageBox.Show("File Excel không có dòng dữ liệu."); return; }

                DataSet ds = ApiClient.GuiDataSet(HttpMethod.Post, "api/import-lophocphan/import",
                    new { maCTDT = cboCTDT.SelectedValue.ToString(), xemTruoc = true, json = Newtonsoft.Json.JsonConvert.SerializeObject(_dsDong) });
                var ct = ds.Tables.Count > 1 ? ds.Tables[1] : new DataTable();

                _dtPreview = new DataTable();
                foreach (var c in new[] { "MaLopHP", "MaHocPhan", "TenMonHoc", "LopDuKien", "MaGVDuKien", "TenGVDuKien", "GVHeThong", "TrangThai", "GhiChu" })
                    _dtPreview.Columns.Add(c, typeof(string));
                _dtPreview.Columns.Add("STT", typeof(int)).SetOrdinal(0);
                int hopLe = 0, thieuGV = 0, khongHopLe = 0, trungMa = 0;
                for (int i = 0; i < _dsDong.Count; i++)
                {
                    var d = _dsDong[i];
                    DataRow k = i < ct.Rows.Count ? ct.Rows[i] : null;
                    string tt = k == null ? "" : k["TrangThai"].ToString(), ghiChu = k == null ? "" : k["GhiChu"].ToString();
                    switch (tt)
                    {
                        case "OK": tt = "Hợp lệ"; ghiChu = ghiChu.Replace("Đã tạo lớp", "Sẽ tạo lớp"); hopLe++; break;
                        case "CHƯA PHÂN CÔNG": tt = "Thiếu GV"; ghiChu = ghiChu.Replace("Đã tạo lớp", "Sẽ tạo lớp"); hopLe++; thieuGV++; break;
                        case "LỖI MÃ LỚP": tt = "Trùng mã lớp"; trungMa++; break;
                        default: tt = "Không hợp lệ"; khongHopLe++; break;
                    }
                    _dtPreview.Rows.Add(i + 1, d["MaLopHP"], d["MaHocPhan"], d["TenMonHoc"], d["LopDuKien"], d["MaGVDuKien"], d["TenGVDuKien"],
                        k != null && ct.Columns.Contains("TenGVHeThong") ? k["TenGVHeThong"].ToString() : "", tt, ghiChu);
                }

                dgvPreview.DataSource = _dtPreview;
                FormatGrid();
                lblThongKe.Text = $"Tổng dòng: {_dsDong.Count}  |  Hợp lệ (sẽ tạo lớp): {hopLe}  |  Trong đó chưa khớp GV: {thieuGV}  |  " +
                                  $"Không hợp lệ: {khongHopLe}  |  Trùng mã lớp: {trungMa}";
                btnImport.Enabled = hopLe > 0;
            }
            catch (ApiException ex) when (ex.Ma != 0)
            {
                MessageBox.Show("Lỗi nghiệp vụ:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file Excel:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            void Dat(string c, string ten, int rong) { if (dgvPreview.Columns.Contains(c)) { dgvPreview.Columns[c].HeaderText = ten; dgvPreview.Columns[c].Width = rong; } }
            Dat("STT", "STT", 45); Dat("MaLopHP", "Mã lớp HP", 110); Dat("MaHocPhan", "Mã HP", 90); Dat("TenMonHoc", "Tên môn học", 200);
            Dat("LopDuKien", "Lớp", 85); Dat("MaGVDuKien", "Mã GV dự kiến", 100); Dat("TenGVDuKien", "GV dự kiến", 150);
            Dat("GVHeThong", "GV hệ thống", 150); Dat("TrangThai", "Trạng thái", 95); Dat("GhiChu", "Ghi chú", 320);
            // Bảng kết quả trả về sau khi import
            Dat("TenGV", "GV dự kiến", 150); Dat("TenGVHeThong", "GV hệ thống", 150);
        }

        private void dgvPreview_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvPreview.Rows.Count || !dgvPreview.Columns.Contains("TrangThai")) return;
            var tt = dgvPreview.Rows[e.RowIndex].Cells["TrangThai"].Value?.ToString() ?? "";
            if (tt == "OK" || tt == "Hợp lệ") e.CellStyle.ForeColor = Color.DarkGreen;
            else if (tt == "CHƯA PHÂN CÔNG" || tt == "Thiếu GV") e.CellStyle.ForeColor = Color.DarkOrange;
            else if (tt != "") e.CellStyle.ForeColor = Color.DarkRed;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            if (_dtPreview == null || _dtPreview.Rows.Count == 0) { MessageBox.Show("Chưa có dữ liệu để import."); return; }
            if (cboCTDT == null || cboCTDT.SelectedValue == null) { MessageBox.Show("Vui lòng chọn Chương trình đào tạo."); return; }
            if (cboHocKy.SelectedValue == null) { MessageBox.Show("Vui lòng chọn Học kỳ."); return; }

            // chỉ gửi các dòng đạt mọi ràng buộc ở bước xem trước (server kiểm tra lại khi import)
            var dsImport = _dtPreview.AsEnumerable()
                .Where(r => r.Field<string>("TrangThai") == "Hợp lệ" || r.Field<string>("TrangThai") == "Thiếu GV")
                .Select(r => _dsDong[r.Field<int>("STT") - 1]).ToList();
            if (dsImport.Count == 0) { MessageBox.Show("Không có lớp nào hợp lệ để import."); return; }

            if (MessageBox.Show(
                $"Chuẩn bị import {dsImport.Count} lớp học phần vào:\nCTĐT: {cboCTDT.Text}\nHọc kỳ: {cboHocKy.Text}\n\n" +
                "Các dòng không hợp lệ hoặc trùng mã lớp đã được bỏ qua.\n\nTiếp tục?",
                "Xác nhận import", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                DataSet ds = ApiClient.GuiDataSet(HttpMethod.Post, "api/import-lophocphan/import",
                    new { hocKyId = Convert.ToInt32(cboHocKy.SelectedValue), maCTDT = cboCTDT.SelectedValue.ToString(),
                          json = Newtonsoft.Json.JsonConvert.SerializeObject(dsImport) });

                string G(DataRow r, string c) => r.Table.Columns.Contains(c) ? r[c].ToString() : "0";
                if (ds.Tables.Count >= 1 && ds.Tables[0].Rows.Count > 0)
                {
                    var r = ds.Tables[0].Rows[0];
                    MessageBox.Show(
                        "KẾT QUẢ IMPORT\n\n" +
                        $"• Số dòng gửi lên: {G(r, "TongDongTrongFile")}\n" +
                        $"• Dòng hợp lệ: {G(r, "SoDongHopLe")}\n" +
                        $"• Lớp đã tạo mới: {G(r, "SoLopDaTao")}\n" +
                        $"• GV đã phân công: {G(r, "SoGVPhanCong")}\n" +
                        $"• Dòng lỗi mã lớp: {G(r, "SoLoi")}\n\n" +
                        "Xem cột Trạng thái / Ghi chú bên dưới cho từng dòng.",
                        "Import hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (ds.Tables.Count >= 2 && ds.Tables[1].Rows.Count > 0)
                {
                    dgvPreview.DataSource = ds.Tables[1];
                    FormatGrid();
                }
                btnImport.Enabled = false;
            }
            catch (ApiException ex) when (ex.Ma != 0)
            {
                MessageBox.Show("Lỗi nghiệp vụ:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private void btnDong_Click(object sender, EventArgs e) => this.Close();
    }
}