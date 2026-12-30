using System.Net.Http;
using ClosedXML.Excel;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;
using System;
using System.IO;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.CTDT
{
    public partial class frmHocPhan : Form
    {
        private bool _dangCapNhatTinChi = false;
        private bool _daKhoTao = false;
        private bool _boLoadDauTien = true;
        private DataTable _dtGoc = null;

        private bool LaQuanLyHocPhan => AppSession.VaiTro == "BCNKhoa" || AppSession.VaiTro == "Admin";
        private bool LaTBM => AppSession.VaiTro == "TBM";

        public frmHocPhan()
        {
            InitializeComponent();

            bool duocSua = AppSession.LaNguoiNhapHocPhan;
            btnThem.Visible = duocSua;
            btnSua.Visible = duocSua;
            btnXoa.Visible = duocSua;
            btnImportExcel.Visible = duocSua;

            btnGuiYeuCau.Visible = LaTBM;
            btnXemYeuCau.Visible = LaQuanLyHocPhan || LaTBM;

            LoadCTDTCombo();
            LoadKhoaCombo();
            LoadBoMonCombo();
            ChonKhoaMacDinh();
            LoadData();

            // Combo CTĐT nằm ở thanh lọc phía trên: đổi CTĐT -> tải lại lưới
            cboCTDT_HP.SelectedIndexChanged += (s, e) => LoadData();

            _daKhoTao = true;
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            if (_daKhoTao && !_boLoadDauTien) LoadData();
            _boLoadDauTien = false;
        }

        private void LoadLocBoMonCombo()
        {
            string dangChon = (cboLocBoMon.SelectedIndex > 0) ? cboLocBoMon.Text : null;
            cboLocBoMon.Items.Clear();
            cboLocBoMon.Items.Add("-- Tất cả bộ môn --");
            if (_dtGoc != null)
                foreach (DataRow r in _dtGoc.Rows)
                {
                    string ten = (r["TenBoMon"] == null || r["TenBoMon"] == DBNull.Value)
                        ? "— chưa gán bộ môn —" : r["TenBoMon"].ToString();
                    if (!cboLocBoMon.Items.Contains(ten)) cboLocBoMon.Items.Add(ten);
                }
            int idx = (dangChon == null) ? 0 : cboLocBoMon.Items.IndexOf(dangChon);
            cboLocBoMon.SelectedIndex = (idx < 0) ? 0 : idx;
        }

        private void ApDungLoc()
        {
            if (_dtGoc == null) { dgvMain.DataSource = null; return; }
            var dk = new List<string>();
            if (cboLocBoMon.SelectedIndex > 0)
            {
                string tenBM = cboLocBoMon.Text;
                dk.Add(tenBM == "— chưa gán bộ môn —" ? "TenBoMon IS NULL"
                    : $"TenBoMon = '{tenBM.Replace("'", "''")}'");
            }
            string kw = (txtLocTen.Text ?? "").Trim();
            if (kw.Length > 0)
            {
                string esc = kw.Replace("'", "''").Replace("[", "[[]]").Replace("%", "[%]").Replace("_", "[_]");
                dk.Add($"(TenMonHoc LIKE '%{esc}%' OR MaHocPhan LIKE '%{esc}%' OR MaTuQuan LIKE '%{esc}%')");
            }
            if (chkChiHienCotLoi.Checked)
                dk.Add("LaHocPhanCotLoi = True");

            dgvMain.DataSource = (dk.Count == 0)
                ? (object)_dtGoc
                : new DataView(_dtGoc, string.Join(" AND ", dk), "", DataViewRowState.CurrentRows);
            FormatGrid();
        }

        private void FormatGrid()
        {
            void Dat(string col, string text)
            {
                if (dgvMain.Columns.Contains(col)) dgvMain.Columns[col].HeaderText = text;
            }

            if (dgvMain.Columns.Contains("HocPhanId")) dgvMain.Columns["HocPhanId"].Visible = false;
            if (dgvMain.Columns.Contains("BoMonId")) dgvMain.Columns["BoMonId"].Visible = false;

            Dat("MaHocPhan", "Mã học phần");
            Dat("MaTuQuan", "Mã tự quản");
            Dat("TenMonHoc", "Tên môn học");
            Dat("KhoiKienThuc", "Khối KT");
            Dat("LoaiHP", "Loại HP");
            Dat("LaHocPhanCotLoi", "Cốt lõi");
            Dat("ThuTu", "Thứ tự");
            Dat("TenBoMon", "Bộ môn");
            Dat("TenCTDT", "Chương trình ĐT");
            Dat("SoTinChi", "TC");
            Dat("SoTinChiLyThuyet", "TC LT");
            Dat("SoTinChiThucHanh", "TC TH");
        }

        private void cboLocBoMon_SelectedIndexChanged(object sender, EventArgs e) => ApDungLoc();
        private void txtLocTen_TextChanged(object sender, EventArgs e) => ApDungLoc();
        private void btnXoaLoc_Click(object sender, EventArgs e)
        {
            cboLocBoMon.SelectedIndex = 0;
            txtLocTen.Text = "";
            chkChiHienCotLoi.Checked = false;
        }

        private void BtnGuiYeuCau_Click(object sender, EventArgs e)
        {
            if (!LaTBM) return;
            if (dgvMain.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn học phần cần gửi yêu cầu.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var r = dgvMain.SelectedRows[0];
            if (r.Cells["HocPhanId"].Value == null || r.Cells["HocPhanId"].Value == DBNull.Value) return;
            int hpId = Convert.ToInt32(r.Cells["HocPhanId"].Value);
            string tenMon = r.Cells["TenMonHoc"].Value?.ToString() ?? "";

            string noiDung = HoThoaiNhapLieu("Gửi yêu cầu cho BCN Khoa",
                $"Nhập nội dung yêu cầu thay đổi cho môn:\n{tenMon}", "");
            if (string.IsNullOrWhiteSpace(noiDung)) return;

            try
            {
                ApiClient.GuiBang(HttpMethod.Post, "api/hocphan/dexuat-sua", new { HocPhanId = (object)(hpId), LoaiDeXuat = (object)("SuaHocPhan"), NoiDung = (object)(noiDung.Trim()) });
                MessageBox.Show("Đã gửi yêu cầu đến BCN Khoa \nBạn sẽ nhận thông báo khi yêu cầu được duyệt / từ chối.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show(ex.Message, "Lỗi gửi yêu cầu", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private void BtnXemYeuCau_Click(object sender, EventArgs e)
        {
            using (var f = new QuanLyCDR.Forms.TBMBCN.frmYeuCauSuaHPWeb()) f.ShowDialog();   // chung hệ thống yêu cầu với web
            LoadData();
        }

        private static string HoThoaiNhapLieu(string tieuDe, string moTa, string giaTriMacDinh)
        {
            using (var f = new Form
            {
                Text = tieuDe,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(460, 190)
            })
            {
                var lbl = new Label { Text = moTa, Left = 12, Top = 12, Width = 436, Height = 44 };
                var tb = new TextBox { Left = 12, Top = 60, Width = 436, Height = 60, Multiline = true, Text = giaTriMacDinh };
                var ok = new Button { Text = "Gửi", Left = 282, Top = 128, Width = 80, DialogResult = DialogResult.OK };
                var cancel = new Button { Text = "Hủy", Left = 368, Top = 128, Width = 80, DialogResult = DialogResult.Cancel };
                f.Controls.AddRange(new Control[] { lbl, tb, ok, cancel });
                f.AcceptButton = ok; f.CancelButton = cancel;
                return (f.ShowDialog() == DialogResult.OK) ? tb.Text : null;
            }
        }

        private string LayMaTuQuan() =>
            string.IsNullOrWhiteSpace(txtMaTuQuan.Text) ? txtMaHP.Text.Trim() : txtMaTuQuan.Text.Trim();

        private object LayBoMonIdCuaNguoiDangNhap()
        {
            try
            {
                DataTable dt = ApiClient.LayBang("api/hocphan/bomon-cuatoi");
                if (dt.Rows.Count == 0 || dt.Rows[0]["BoMonId"] == DBNull.Value) return DBNull.Value;
                return dt.Rows[0]["BoMonId"];
            }
            catch { return DBNull.Value; }
        }

        private object LayBoMonIdDangChon()
        {
            if (cboBoMon == null || cboBoMon.SelectedValue == null ||
                cboBoMon.SelectedValue == DBNull.Value || cboBoMon.SelectedIndex < 0) return DBNull.Value;
            string value = cboBoMon.SelectedValue.ToString();
            if (string.IsNullOrWhiteSpace(value)) return DBNull.Value;
            return int.TryParse(value, out int id) && id > 0 ? (object)id : DBNull.Value;
        }

        private object LayBoMonIdTheoQuyen() => LaTBM ? LayBoMonIdCuaNguoiDangNhap() : LayBoMonIdDangChon();

        private static string LayKetQua(DataTable dt) =>
            (dt != null && dt.Rows.Count > 0 && dt.Columns.Contains("KetQua")) ? dt.Rows[0]["KetQua"].ToString() : "";

        private void LoadData()
        {
            try
            {
                string maCTDT = null;
                if (cboCTDT_HP.SelectedValue != null)
                {
                    string value = cboCTDT_HP.SelectedValue.ToString();
                    if (!string.IsNullOrWhiteSpace(value) && value != "0") maCTDT = value;
                }
                _dtGoc = ApiClient.LayBang("api/hocphan/danhsach-theobomon" + ApiClient.Q(new { MaCTDT = (object)(string.IsNullOrWhiteSpace(maCTDT) ? (object)null : maCTDT) }));
                LoadLocBoMonCombo();
                ApDungLoc();
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private void LoadCTDTCombo()
        {
            UIHelper.FillCombo(cboCTDT_HP,
                ApiClient.LayBang("api/hocphan/combo-ctdt"),
                "Ten", "MaCTDT");
        }

        private void LoadKhoaCombo()
        {
            UIHelper.FillCombo(cboKhoaQLHP,
                ApiClient.LayBang("api/hocphan/combo-khoa"),
                "TenKhoa", "MaKhoa");
        }

        private void ChonKhoaMacDinh()
        {
            if (cboKhoaQLHP == null || !AppSession.KhoaId.HasValue) return;
            var dt = ApiClient.LayBang("api/hocphan/ma-khoa" + ApiClient.Q(new { khoaId = AppSession.KhoaId }));
            if (dt.Rows.Count > 0) cboKhoaQLHP.SelectedValue = dt.Rows[0]["MaKhoa"];
        }

        private void LoadBoMonCombo()
        {
            try
            {
                DataTable dt;
                if (LaTBM)
                    dt = ApiClient.LayBang("api/hocphan/combo-bomon-cuatoi");
                else
                    dt = ApiClient.LayBang("api/hocphan/combo-bomon");
                UIHelper.FillCombo(cboBoMon, dt, "Ten", "BoMonId");
                if (LaTBM)
                {
                    object id = LayBoMonIdCuaNguoiDangNhap();
                    if (id != DBNull.Value) cboBoMon.SelectedValue = id;
                }
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private int ParseInt(string s, int macDinh = 0) => int.TryParse((s ?? "").Trim(), out int v) ? v : macDinh;

        private void txtSoTinChi_TextChanged(object sender, EventArgs e)
        {
            if (_dangCapNhatTinChi) return;
            _dangCapNhatTinChi = true;
            int tc = ParseInt(txtSoTinChi.Text);
            if (string.IsNullOrWhiteSpace(txtTinChiLT.Text)) { txtTinChiLT.Text = tc.ToString(); txtTinChiTH.Text = "0"; }
            else { int lt = ParseInt(txtTinChiLT.Text); if (lt > tc) { lt = tc; txtTinChiLT.Text = lt.ToString(); } txtTinChiTH.Text = (tc - lt).ToString(); }
            _dangCapNhatTinChi = false;
        }
        private void txtTinChiLT_TextChanged(object sender, EventArgs e)
        {
            if (_dangCapNhatTinChi) return;
            _dangCapNhatTinChi = true;
            int tc = ParseInt(txtSoTinChi.Text), lt = ParseInt(txtTinChiLT.Text);
            if (lt > tc) { lt = tc; txtTinChiLT.Text = lt.ToString(); }
            if (lt < 0) lt = 0;
            txtTinChiTH.Text = (tc - lt).ToString();
            _dangCapNhatTinChi = false;
        }
        private void txtTinChiTH_TextChanged(object sender, EventArgs e)
        {
            if (_dangCapNhatTinChi) return;
            _dangCapNhatTinChi = true;
            int tc = ParseInt(txtSoTinChi.Text), th = ParseInt(txtTinChiTH.Text);
            if (th > tc) { th = tc; txtTinChiTH.Text = th.ToString(); }
            if (th < 0) th = 0;
            txtTinChiLT.Text = (tc - th).ToString();
            _dangCapNhatTinChi = false;
        }
        private bool KiemTraTinChi(out int tc, out int lt, out int th)
        {
            tc = ParseInt(txtSoTinChi.Text); lt = ParseInt(txtTinChiLT.Text); th = ParseInt(txtTinChiTH.Text);
            if (tc <= 0) { MessageBox.Show("Số tín chỉ phải lớn hơn 0.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (lt < 0 || th < 0) { MessageBox.Show("Số tín chỉ LT/TH không được âm.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (lt + th != tc) { MessageBox.Show("TC LT + TC TH phải bằng Tổng TC.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private void XoaTrang()
        {
            _dangCapNhatTinChi = true;
            txtMaHP.Text = txtTenHP.Text = txtSoTinChi.Text = txtTinChiLT.Text = txtTinChiTH.Text = txtMaTuQuan.Text = "";
            _dangCapNhatTinChi = false;
            chkCotLoi.Checked = false;
            if (!LaTBM) cboKhoaQLHP.SelectedIndex = -1;
            cboKhoiKT.SelectedIndex = -1;
            cboLoaiHP.SelectedIndex = -1;
            nudThuTu.Value = 1;
            if (LaTBM) { object id = LayBoMonIdCuaNguoiDangNhap(); if (id != DBNull.Value) cboBoMon.SelectedValue = id; }
            else if (cboBoMon.Items.Count > 0) cboBoMon.SelectedIndex = 0;
        }

        // THÊM
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!AppSession.LaNguoiNhapHocPhan) return;
            if (string.IsNullOrWhiteSpace(txtMaHP.Text) || string.IsNullOrWhiteSpace(txtTenHP.Text))
            { MessageBox.Show("Nhập đủ Mã và Tên học phần.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!KiemTraTinChi(out int tc, out int lt, out int th)) return;
            try
            {
                object boMonId = LayBoMonIdTheoQuyen();
                if (boMonId == DBNull.Value)
                { MessageBox.Show("Vui lòng chọn Bộ môn quản lý cho học phần.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                object maCTDT = UIHelper.LayGiaTriCombo(cboCTDT_HP);
                if (maCTDT == null || maCTDT == DBNull.Value || string.IsNullOrWhiteSpace(maCTDT.ToString()))
                { MessageBox.Show("Vui lòng chọn Chương trình đào tạo ở thanh lọc phía trên.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                DataTable dt = ApiClient.GuiBang(HttpMethod.Post, "api/hocphan/them", new { MaCTDT = (object)(maCTDT), ThuTu = (object)((int)nudThuTu.Value), MaHocPhan = (object)(txtMaHP.Text.Trim()), MaTuQuan = (object)(LayMaTuQuan()), TenMonHoc = (object)(txtTenHP.Text.Trim()), KhoiKienThuc = (object)(cboKhoiKT.Text.Trim()), SoTinChi = (object)(tc), LoaiHP = (object)(cboLoaiHP.Text.Trim()), LaHocPhanCotLoi = (object)(chkCotLoi.Checked), BoMonId = (object)(boMonId), MaKhoaQuanLy = (object)(UIHelper.LayGiaTriCombo(cboKhoaQLHP) ?? (object)"KHCNTT"), SoTinChiLyThuyet = (object)(lt), SoTinChiThucHanh = (object)(th), MaTranPLO = (object)(null) });

                string kq = LayKetQua(dt);
                LoadData(); XoaTrang();
                MessageBox.Show(kq == "ChoDuyet"
                    ? "Đã gửi yêu cầu THÊM học phần tới BCN Khoa \nKhi được duyệt, môn sẽ TỰ XUẤT HIỆN trong danh sách của bạn."
                    : $"Thêm học phần thành công \nCơ cấu tín chỉ: LT = {lt}, TH = {th}.",
                    kq == "ChoDuyet" ? "Chờ duyệt" : "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show(ex.Message, "Lỗi nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        // SỬA
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!AppSession.LaNguoiNhapHocPhan) return;
            if (dgvMain.SelectedRows.Count == 0)
            { MessageBox.Show("Vui lòng chọn học phần cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!KiemTraTinChi(out int tc, out int lt, out int th)) return;
            try
            {
                object boMonId = LayBoMonIdTheoQuyen();
                if (boMonId == DBNull.Value)
                { MessageBox.Show("Không xác định được Bộ môn.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                DataTable dt = ApiClient.GuiBang(HttpMethod.Put, "api/hocphan/sua", new { MaHocPhan = (object)(txtMaHP.Text.Trim()), TenMonHoc = (object)(txtTenHP.Text.Trim()), MaTuQuan = (object)(LayMaTuQuan()), KhoiKienThuc = (object)(cboKhoiKT.Text.Trim()), SoTinChi = (object)(tc), LoaiHP = (object)(cboLoaiHP.Text.Trim()), LaHocPhanCotLoi = (object)(chkCotLoi.Checked), BoMonId = (object)(boMonId), SoTinChiLyThuyet = (object)(lt), SoTinChiThucHanh = (object)(th), MaCTDT = (object)MaCTDTDongChon() });

                string kq = LayKetQua(dt);
                LoadData();
                MessageBox.Show(kq == "ChoDuyet"
                    ? "Đã gửi yêu cầu SỬA học phần tới BCN Khoa \nDanh sách sẽ TỰ CẬP NHẬT khi được duyệt."
                    : "Cập nhật học phần thành công ",
                    kq == "ChoDuyet" ? "Chờ duyệt" : "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show(ex.Message, "Lỗi nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        // XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!AppSession.LaNguoiNhapHocPhan) return;
            if (dgvMain.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Xóa học phần đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                object maHP = dgvMain.SelectedRows[0].Cells["MaHocPhan"].Value;
                DataTable dt = ApiClient.GuiBang(HttpMethod.Delete, "api/hocphan/xoa/" + Uri.EscapeDataString(Convert.ToString(maHP))
                    + (MaCTDTDongChon() == null ? "" : "?maCTDT=" + Uri.EscapeDataString(MaCTDTDongChon())), null);

                string kq = LayKetQua(dt);
                LoadData(); XoaTrang();
                if (kq == "ChoDuyet")
                    MessageBox.Show("Đã gửi yêu cầu XÓA học phần tới BCN Khoa \nMôn sẽ TỰ BIẾN MẤT khỏi danh sách khi được duyệt.",
                        "Chờ duyệt", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show("Không thể xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        // IMPORT EXCEL
        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            if (!AppSession.LaNguoiNhapHocPhan) return;
            object maCTDT = UIHelper.LayGiaTriCombo(cboCTDT_HP);
            if (maCTDT == null || maCTDT == DBNull.Value || string.IsNullOrWhiteSpace(maCTDT.ToString()))
            { MessageBox.Show("Vui lòng chọn Chương trình đào tạo đích ở thanh lọc phía trên trước khi Import.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", Title = "Chọn file mẫu MauImportHocPhan" })
            {
                if (ofd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    var kq = ApiClient.Gui<Newtonsoft.Json.Linq.JObject>(HttpMethod.Post, "api/hocphan/nhap-excel", new
                    {
                        MaCTDT = maCTDT.ToString(),
                        FileBase64 = Convert.ToBase64String(File.ReadAllBytes(ofd.FileName))
                    });
                    LoadData();
                    string trung = string.Join("\n", (kq?["danhSachTrung"] ?? new Newtonsoft.Json.Linq.JArray()).Select(x => "- " + (string)x).Take(15));
                    MessageBox.Show($"Đọc được {(int?)kq?["soDongFile"] ?? 0} học phần trong file.\nĐã thêm mới: {(int?)kq?["soThemMoi"] ?? 0}\nBỏ qua vì trùng mã: {(int?)kq?["soDongTrung"] ?? 0}" +
                                    (trung.Length > 0 ? "\n\nCác mã trùng:\n" + trung : ""),
                        "Import học phần", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show(ex.Message, "Lỗi nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                catch (Exception ex) { MessageBox.Show("Lỗi Import:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void DgvMain_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvMain.Rows[e.RowIndex];
            if (!dgvMain.Columns.Contains("HocPhanId")) return;
            if (r.Cells["HocPhanId"].Value == DBNull.Value || r.Cells["HocPhanId"].Value == null) return;
            using (var f = new frmXemChiTietHocPhan(Convert.ToInt32(r.Cells["HocPhanId"].Value))) f.ShowDialog();
        }

        /// <summary>CTĐT của dòng học phần đang chọn (mã học phần chỉ duy nhất trong một CTĐT).</summary>
        private string MaCTDTDongChon()
        {
            if (dgvMain.SelectedRows.Count > 0 && dgvMain.Columns.Contains("MaCTDT"))
            {
                var v = dgvMain.SelectedRows[0].Cells["MaCTDT"].Value;
                if (v != null && v != DBNull.Value && v.ToString().Trim() != "") return v.ToString().Trim();
            }
            return null;
        }

        private void dgvMain_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return;
            var r = dgvMain.SelectedRows[0];
            _dangCapNhatTinChi = true;
            txtMaHP.Text = r.Cells["MaHocPhan"].Value?.ToString() ?? "";
            txtMaTuQuan.Text = r.Cells["MaTuQuan"].Value?.ToString() ?? "";
            txtTenHP.Text = r.Cells["TenMonHoc"].Value?.ToString() ?? "";
            txtSoTinChi.Text = r.Cells["SoTinChi"].Value?.ToString() ?? "";
            txtTinChiLT.Text = (r.Cells["SoTinChiLyThuyet"].Value == DBNull.Value) ? "0" : Convert.ToInt32(r.Cells["SoTinChiLyThuyet"].Value).ToString();
            txtTinChiTH.Text = (r.Cells["SoTinChiThucHanh"].Value == DBNull.Value) ? "0" : Convert.ToInt32(r.Cells["SoTinChiThucHanh"].Value).ToString();
            _dangCapNhatTinChi = false;
            chkCotLoi.Checked = (r.Cells["LaHocPhanCotLoi"].Value != DBNull.Value) && Convert.ToBoolean(r.Cells["LaHocPhanCotLoi"].Value);
            if (r.Cells["ThuTu"].Value != DBNull.Value)
                nudThuTu.Value = Math.Max(nudThuTu.Minimum, Math.Min(nudThuTu.Maximum, Convert.ToDecimal(r.Cells["ThuTu"].Value)));
            if (r.Cells["KhoiKienThuc"].Value != DBNull.Value) cboKhoiKT.Text = r.Cells["KhoiKienThuc"].Value.ToString();
            if (r.Cells["LoaiHP"].Value != DBNull.Value) cboLoaiHP.Text = r.Cells["LoaiHP"].Value.ToString();
            try
            {
                object boMonIdRow = dgvMain.Columns.Contains("BoMonId") ? r.Cells["BoMonId"].Value : null;
                if (boMonIdRow != null && boMonIdRow != DBNull.Value) cboBoMon.SelectedValue = Convert.ToInt32(boMonIdRow);
                else
                {
                    DataTable dtBM = ApiClient.LayBang("api/hocphan/bomon-cuahocphan" + ApiClient.Q(new { m = (object)(txtMaHP.Text.Trim()), maCTDT = (object)MaCTDTDongChon() }));
                    if (dtBM.Rows.Count > 0 && dtBM.Rows[0]["BoMonId"] != DBNull.Value) cboBoMon.SelectedValue = dtBM.Rows[0]["BoMonId"];
                }
            }
            catch { }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaTrang(); dgvMain.ClearSelection();
            txtLocTen.Text = "";
            if (cboLocBoMon.Items.Count > 0) cboLocBoMon.SelectedIndex = 0;
            LoadData();
        }

        private void chkChiHienCotLoi_CheckedChanged(object sender, EventArgs e) => ApDungLoc();
    }
}