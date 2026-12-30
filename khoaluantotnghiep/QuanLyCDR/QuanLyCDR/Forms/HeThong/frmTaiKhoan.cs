using System;
using System.Data;
using System.Drawing;
using System.Net.Http;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.HeThong
{
    public class frmTaiKhoan : Form
    {
        private readonly TextBox txtTim = new TextBox { Width = 230 };
        private readonly ComboBox cboLocVaiTro = new ComboBox { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox cboLocTrangThai = new ComboBox { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly DataGridView dgv = new DataGridView();
        private readonly TextBox txtTaiKhoan = new TextBox(), txtHoTen = new TextBox(), txtEmail = new TextBox(), txtMatKhau = new TextBox { UseSystemPasswordChar = true };
        private readonly ComboBox cboVaiTro = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox cboKhoa = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox cboBoMon = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button btnThem = new Button { Text = "Thêm" }, btnSua = new Button { Text = "Sửa / phân quyền" },
            btnKhoa = new Button { Text = "Khóa" }, btnMatKhau = new Button { Text = "Đặt lại mật khẩu" },
            btnXoa = new Button { Text = "Xóa" }, btnLamMoi = new Button { Text = "Làm mới" };
        private readonly Label lblDem = new Label { AutoSize = true };

        private DataTable _dtBoMon, _dtVaiTro;
        private bool _dangNap;
        private int? _dangChon;   

        public frmTaiKhoan()
        {
            Text = "Quản lý tài khoản";
            Size = new Size(1180, 720);
            StartPosition = FormStartPosition.CenterParent;
            DungGiaoDien();
            try { NapDanhMuc(); TaiDanhSach(); }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private static Label Nhan(string t) { return new Label { Text = t, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 3, 3) }; }

        private void DungGiaoDien()
        {
            // ===== bộ lọc =====
            var pnlLoc = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 8, 8, 4) };
            var btnLoc = new Button { Text = "Lọc", Width = 70 };
            var btnXoaLoc = new Button { Text = "Bỏ lọc", Width = 70 };
            btnLoc.Click += (s, e) => TaiDanhSach();
            btnXoaLoc.Click += (s, e) => { txtTim.Text = ""; cboLocVaiTro.SelectedIndex = 0; cboLocTrangThai.SelectedIndex = 0; TaiDanhSach(); };
            txtTim.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { TaiDanhSach(); e.SuppressKeyPress = true; } };
            pnlLoc.Controls.AddRange(new Control[] { new Label { Text = "Tìm:", AutoSize = true, Margin = new Padding(3, 7, 3, 3) }, txtTim, cboLocVaiTro, cboLocTrangThai, btnLoc, btnXoaLoc,
                new Label { Text = "  ", AutoSize = true }, lblDem });
            lblDem.Margin = new Padding(12, 7, 3, 3);
            cboLocTrangThai.Items.AddRange(new object[] { "Mọi trạng thái", "Đang hoạt động", "Đã khóa" });
            cboLocTrangThai.SelectedIndex = 0;

            // ===== lưới =====
            dgv.Dock = DockStyle.Fill; dgv.ReadOnly = true; dgv.AllowUserToAddRows = false; dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgv.RowHeadersVisible = false; dgv.BackgroundColor = Color.White;
            dgv.SelectionChanged += (s, e) => DocDongChon();

            // ===== form sửa =====
            var pnlSua = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 190, ColumnCount = 6, Padding = new Padding(8), BackColor = Color.FromArgb(246, 248, 250) };
            for (int i = 0; i < 6; i++) pnlSua.ColumnStyles.Add(new ColumnStyle(i % 2 == 0 ? SizeType.Absolute : SizeType.Percent, i % 2 == 0 ? 95 : 33.3f));
            foreach (var c in new Control[] { txtTaiKhoan, txtHoTen, txtEmail, txtMatKhau, cboVaiTro, cboKhoa, cboBoMon }) c.Dock = DockStyle.Fill;
            pnlSua.Controls.Add(Nhan("Tên đăng nhập *"), 0, 0); pnlSua.Controls.Add(txtTaiKhoan, 1, 0);
            pnlSua.Controls.Add(Nhan("Họ tên *"), 2, 0);        pnlSua.Controls.Add(txtHoTen, 3, 0);
            pnlSua.Controls.Add(Nhan("Email"), 4, 0);           pnlSua.Controls.Add(txtEmail, 5, 0);
            pnlSua.Controls.Add(Nhan("Vai trò *"), 0, 1);       pnlSua.Controls.Add(cboVaiTro, 1, 1);
            pnlSua.Controls.Add(Nhan("Khoa *"), 2, 1);          pnlSua.Controls.Add(cboKhoa, 3, 1);
            pnlSua.Controls.Add(Nhan("Bộ môn (TBM/CNHP/GV) *"), 4, 1); pnlSua.Controls.Add(cboBoMon, 5, 1);
            pnlSua.Controls.Add(Nhan("Mật khẩu khởi tạo *"), 0, 2); pnlSua.Controls.Add(txtMatKhau, 1, 2);
            var ghiChu = new Label { Text = "Mật khẩu chỉ nhập khi thêm tài khoản mới; chỉ tài khoản sinh viên bị bắt đổi mật khẩu ở lần đăng nhập đầu. Tài khoản sinh viên được tạo khi import danh sách sinh viên.",
                                     AutoSize = true, ForeColor = Color.DimGray, Margin = new Padding(3, 8, 3, 3) };
            pnlSua.Controls.Add(ghiChu, 2, 2); pnlSua.SetColumnSpan(ghiChu, 4);

            var pnlNut = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(8, 6, 8, 6) };
            foreach (var b in new[] { btnThem, btnSua, btnKhoa, btnMatKhau, btnXoa, btnLamMoi }) { b.AutoSize = true; b.MinimumSize = new Size(90, 30); pnlNut.Controls.Add(b); }
            btnThem.Click += (s, e) => Luu(true);
            btnSua.Click += (s, e) => Luu(false);
            btnKhoa.Click += (s, e) => DoiTrangThai();
            btnMatKhau.Click += (s, e) => DatLaiMatKhau();
            btnXoa.Click += (s, e) => Xoa();
            btnLamMoi.Click += (s, e) => { XoaForm(); dgv.ClearSelection(); };
            cboKhoa.SelectedIndexChanged += (s, e) => LocBoMon();

            Controls.Add(dgv); Controls.Add(pnlNut); Controls.Add(pnlSua); Controls.Add(pnlLoc);
            dgv.BringToFront();
        }

        private static DataTable ThemDongDau(DataTable dt, string cotId, string cotTen, string tenDong)
        {
            var kq = dt.Clone();
            var r = kq.NewRow(); r[cotId] = DBNull.Value; r[cotTen] = tenDong; kq.Rows.Add(r);
            foreach (DataRow x in dt.Rows) kq.ImportRow(x);
            return kq;
        }

        private void NapDanhMuc()
        {
            _dangNap = true;
            _dtVaiTro = ApiClient.LayBang("api/taikhoan/vaitro?chiQuanLy=false");
            var locVt = ThemDongDau(_dtVaiTro, "Id", "Ten", "Mọi vai trò");
            cboLocVaiTro.DataSource = locVt; cboLocVaiTro.DisplayMember = "Ten"; cboLocVaiTro.ValueMember = "Id";
            cboVaiTro.DataSource = _dtVaiTro.Copy(); cboVaiTro.DisplayMember = "Ten"; cboVaiTro.ValueMember = "Id";
            cboKhoa.DataSource = ThemDongDau(ApiClient.LayBang("api/taikhoan/khoa"), "Id", "Ten", "-- Chọn khoa --");
            cboKhoa.DisplayMember = "Ten"; cboKhoa.ValueMember = "Id";
            _dtBoMon = ApiClient.LayBang("api/taikhoan/bomon");
            _dangNap = false;
            LocBoMon();
        }

        private void LocBoMon()
        {
            if (_dangNap || _dtBoMon == null) return;
            var khoa = cboKhoa.SelectedValue;
            var dt = _dtBoMon.Clone();
            foreach (DataRow r in _dtBoMon.Rows)
                if (khoa == null || khoa == DBNull.Value || Convert.ToInt32(r["KhoaId"]) == Convert.ToInt32(khoa)) dt.ImportRow(r);
            var luu = cboBoMon.SelectedValue;
            cboBoMon.DataSource = ThemDongDau(dt, "Id", "Ten", "-- Chọn bộ môn --");
            cboBoMon.DisplayMember = "Ten"; cboBoMon.ValueMember = "Id";
            if (luu != null && luu != DBNull.Value) cboBoMon.SelectedValue = luu;
        }

        private string TenVaiTroDangChon()
        {
            var drv = cboVaiTro.SelectedItem as DataRowView;
            return drv == null ? "" : Convert.ToString(drv["Ten"]);
        }

        private void TaiDanhSach()
        {
            try
            {
                int? vt = cboLocVaiTro.SelectedValue == null || cboLocVaiTro.SelectedValue == DBNull.Value ? (int?)null : Convert.ToInt32(cboLocVaiTro.SelectedValue);
                int? tt = cboLocTrangThai.SelectedIndex == 1 ? 1 : (cboLocTrangThai.SelectedIndex == 2 ? 0 : (int?)null);
                var dt = ApiClient.LayBang("api/taikhoan" + ApiClient.Q(new { q = string.IsNullOrWhiteSpace(txtTim.Text) ? null : txtTim.Text.Trim(), vaiTroId = vt, trangThai = tt }));
                var chon = _dangChon;
                dgv.DataSource = dt;
                foreach (var ten in new[] { "NguoiDungId", "VaiTroId", "KhoaId", "BoMonId", "BatBuocDoiMatKhau" })
                    if (dgv.Columns.Contains(ten)) dgv.Columns[ten].Visible = false;
                var tieuDe = new System.Collections.Generic.Dictionary<string, string> {
                    { "TaiKhoan", "Tên đăng nhập" }, { "HoTen", "Họ tên" }, { "Email", "Email" }, { "TenVaiTro", "Vai trò" },
                    { "TenKhoa", "Khoa" }, { "TenBoMon", "Bộ môn" }, { "HoatDong", "Hoạt động" } };
                foreach (var kv in tieuDe) if (dgv.Columns.Contains(kv.Key)) dgv.Columns[kv.Key].HeaderText = kv.Value;
                lblDem.Text = dt.Rows.Count + " tài khoản";
                if (chon.HasValue)
                    foreach (DataGridViewRow r in dgv.Rows)
                        if (Convert.ToInt32(r.Cells["NguoiDungId"].Value) == chon.Value) { r.Selected = true; dgv.CurrentCell = r.Cells["TaiKhoan"]; break; }
                DocDongChon();
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private void DocDongChon()
        {
            if (dgv.SelectedRows.Count == 0) { _dangChon = null; CapNhatNut(); return; }
            var r = dgv.SelectedRows[0];
            _dangChon = Convert.ToInt32(r.Cells["NguoiDungId"].Value);
            _dangNap = true;
            txtTaiKhoan.Text = Convert.ToString(r.Cells["TaiKhoan"].Value); txtTaiKhoan.ReadOnly = true;
            txtHoTen.Text = Convert.ToString(r.Cells["HoTen"].Value);
            txtEmail.Text = Convert.ToString(r.Cells["Email"].Value);
            txtMatKhau.Text = ""; txtMatKhau.Enabled = false;
            cboVaiTro.SelectedValue = Convert.ToInt32(r.Cells["VaiTroId"].Value);
            cboKhoa.SelectedValue = r.Cells["KhoaId"].Value == DBNull.Value ? (object)DBNull.Value : Convert.ToInt32(r.Cells["KhoaId"].Value);
            _dangNap = false;
            LocBoMon();
            cboBoMon.SelectedValue = r.Cells["BoMonId"].Value == DBNull.Value ? (object)DBNull.Value : Convert.ToInt32(r.Cells["BoMonId"].Value);
            CapNhatNut();
        }

        private void CapNhatNut()
        {
            bool co = _dangChon.HasValue;
            btnSua.Enabled = btnMatKhau.Enabled = co;
            btnKhoa.Enabled = btnXoa.Enabled = co && _dangChon.Value != AppSession.NguoiDungId;
            if (co && dgv.SelectedRows.Count > 0)
                btnKhoa.Text = Convert.ToBoolean(dgv.SelectedRows[0].Cells["HoatDong"].Value) ? "Khóa" : "Mở khóa";
            else btnKhoa.Text = "Khóa";
            btnThem.Enabled = true;
        }

        private void XoaForm()
        {
            _dangChon = null; _dangNap = true;
            txtTaiKhoan.Text = txtHoTen.Text = txtEmail.Text = txtMatKhau.Text = "";
            txtTaiKhoan.ReadOnly = false; txtMatKhau.Enabled = true;
            if (cboVaiTro.Items.Count > 0) cboVaiTro.SelectedIndex = 0;
            cboKhoa.SelectedIndex = 0; _dangNap = false; LocBoMon(); cboBoMon.SelectedIndex = 0;
            CapNhatNut(); txtTaiKhoan.Focus();
        }

        private object Giatri(ComboBox c) { return c.SelectedValue == null || c.SelectedValue == DBNull.Value ? null : (object)Convert.ToInt32(c.SelectedValue); }

        private void Luu(bool them)
        {
            try
            {
                if (them && txtTaiKhoan.ReadOnly) { XoaForm(); MessageBox.Show("Đã làm trống form. Nhập thông tin tài khoản mới rồi bấm Thêm."); return; }
                if (!them && !_dangChon.HasValue) { MessageBox.Show("Chọn một tài khoản trong danh sách để sửa."); return; }
                var body = new
                {
                    TaiKhoan = txtTaiKhoan.Text.Trim(), HoTen = txtHoTen.Text.Trim(), Email = txtEmail.Text.Trim(),
                    VaiTroId = Convert.ToInt32(cboVaiTro.SelectedValue), KhoaId = Giatri(cboKhoa), BoMonId = Giatri(cboBoMon), MatKhau = txtMatKhau.Text
                };
                if (them) ApiClient.Gui<object>(HttpMethod.Post, "api/taikhoan", body);
                else ApiClient.Gui<object>(HttpMethod.Put, "api/taikhoan/" + _dangChon.Value, body);
                MessageBox.Show(them ? "Đã thêm tài khoản." : "Đã cập nhật tài khoản.", "Thông báo");
                if (them) { _dangChon = null; XoaForm(); }
                TaiDanhSach();
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private void DoiTrangThai()
        {
            if (!_dangChon.HasValue || dgv.SelectedRows.Count == 0) return;
            bool dangHoatDong = Convert.ToBoolean(dgv.SelectedRows[0].Cells["HoatDong"].Value);
            try
            {
                ApiClient.Gui<object>(HttpMethod.Post, "api/taikhoan/" + _dangChon.Value + "/khoa", new { Khoa = dangHoatDong });
                TaiDanhSach();
            }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        private void DatLaiMatKhau()
        {
            if (!_dangChon.HasValue) return;
            using (var f = new Form { Text = "Đặt lại mật khẩu", Size = new Size(380, 160), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
            {
                var txt = new TextBox { Left = 14, Top = 36, Width = 335, UseSystemPasswordChar = true };
                var ok = new Button { Text = "Đặt lại", Left = 178, Top = 76, Width = 80, DialogResult = DialogResult.OK };
                var huy = new Button { Text = "Hủy", Left = 268, Top = 76, Width = 80, DialogResult = DialogResult.Cancel };
                f.Controls.AddRange(new Control[] { new Label { Text = "Mật khẩu mới cho \"" + txtTaiKhoan.Text + "\" (tối thiểu 6 ký tự):", Left = 14, Top = 12, AutoSize = true }, txt, ok, huy });
                f.AcceptButton = ok; f.CancelButton = huy;
                if (f.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    ApiClient.Gui<object>(HttpMethod.Post, "api/taikhoan/" + _dangChon.Value + "/matkhau", new { MatKhauMoi = txt.Text });
                    MessageBox.Show("Đã đặt lại mật khẩu. Tài khoản sinh viên phải đổi mật khẩu ở lần đăng nhập sau.", "Thông báo");
                    TaiDanhSach();
                }
                catch (Exception ex) { UIHelper.BaoLoi(ex); }
            }
        }

        private void Xoa()
        {
            if (!_dangChon.HasValue) return;
            if (MessageBox.Show("Xóa tài khoản \"" + txtTaiKhoan.Text + "\"?\nTài khoản đã có dữ liệu sẽ không xóa được, khi đó hãy khóa tài khoản.",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { ApiClient.Gui<object>(HttpMethod.Delete, "api/taikhoan/" + _dangChon.Value, null); _dangChon = null; XoaForm(); TaiDanhSach(); }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }
    }
}
