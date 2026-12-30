using System.Net.Http;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;
using QuanLyCDR.Forms.OBE;
using System.Drawing;

namespace QuanLyCDR.Forms.CTDT
{
    public partial class frmChuongTrinh : Form
    {
        public frmChuongTrinh()
        {
            InitializeComponent();
            bool duocSua = AppSession.LaNguoiNhapCTDT;
            btnThem.Visible = duocSua;
            btnSua.Visible = duocSua;
            btnXoa.Visible = duocSua;
            btnImport.Visible = duocSua;
            if (!duocSua)
            {
                txtMaCT.ReadOnly = txtTenCT.ReadOnly = txtNamBatDau.ReadOnly = true;
                cboKhoaCT.Enabled = false;
            }
            btnKhoa.Visible = AppSession.VaiTro == "BCNKhoa";
            this.Text = "Quản Lý Chương Trình Đào Tạo — " + TenKhoaHienTai();

            LoadKhoaApDungCombo();
            LoadData();
            dgvMain.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) MoDanhSachHocPhan(); };
        }

        private void MoFormMoRong(Form f)
        {
            f.MdiParent = this.MdiParent;
            f.Show();
        }
        private void btnHocPhan_Click(object sender, EventArgs e) => MoFormMoRong(new frmHocPhan());
        private void btnMaTranPLO_Click(object sender, EventArgs e) => MoFormMoRong(new frmMaTranCTDT());
        private void btnQuyDinhCLO_Click(object sender, EventArgs e) => MoFormMoRong(new QuanLyCDR.Forms.OBE.frmQuiDinhCLO());
        private void btnYeuCau_Click(object sender, EventArgs e)
        {
            using (var f = new QuanLyCDR.Forms.TBMBCN.frmYeuCauSuaHPWeb()) f.ShowDialog();   // chung hệ thống yêu cầu với web
            LoadData();
        }

        private void MoManHinh(Form f)
        {
            var tonTai = this.MdiParent?.MdiChildren != null
                ? System.Linq.Enumerable.FirstOrDefault(this.MdiParent.MdiChildren, c => c.GetType() == f.GetType())
                : null;
            if (tonTai != null) { tonTai.Activate(); f.Dispose(); }
            else { f.MdiParent = this.MdiParent; f.Show(); }
        }

        private string TenKhoaHienTai()
        {
            if (!AppSession.KhoaId.HasValue) return "(chưa chọn khoa)";
            var dt = ApiClient.LayBang("api/khoa");
            var kq = dt.Select("KhoaId=" + AppSession.KhoaId.Value);
            return kq.Length > 0 ? kq[0]["TenKhoa"].ToString() : "(không rõ)";
        }

        // Hiện lỗi nghiệp vụ (từ API) bằng MessageBox
        private static void BaoLoiNghiepVu(ApiException ex, string tieuDe = "Lỗi nghiệp vụ")
        {
            MessageBox.Show(ex.Message, tieuDe, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ====== KHÓA CTĐT: kiểm tra dòng đang chọn ======
        private static bool LaTrue(object v)
        {
            if (v == null || v == DBNull.Value) return false;
            string s = v.ToString();
            return s == "True" || s == "true" || s == "1";
        }

        private bool DongDangChonDaKhoa()
        {
            if (dgvMain.SelectedRows.Count == 0 || !dgvMain.Columns.Contains("DaKhoa")) return false;
            return LaTrue(dgvMain.SelectedRows[0].Cells["DaKhoa"].Value);
        }

        private void CapNhatTrangThaiNut()
        {
            bool khoa = DongDangChonDaKhoa();
            bool duocSua = AppSession.LaNguoiNhapCTDT;
            btnSua.Enabled = duocSua && !khoa;
            btnXoa.Enabled = duocSua && !khoa;
            btnKhoa.Enabled = dgvMain.SelectedRows.Count > 0;
            btnKhoa.Text = khoa ? "Mở khóa" : "Khóa";   // như web: BCN khóa hoặc mở khóa CTĐT
        }

        // ====== LƯỚI: CHỈ HIỆN CTĐT CỦA KHOA ĐANG ĐĂNG NHẬP ======
        private void LoadData()
        {
            dgvMain.DataSource = ApiClient.LayBang("api/ctdt" + (AppSession.KhoaId.HasValue ? "?khoaId=" + AppSession.KhoaId.Value : ""));
            if (dgvMain.Columns.Contains("CTDTId")) dgvMain.Columns["CTDTId"].Visible = false;
        }

        private void dgvMain_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvMain.Columns.Contains("NgayKhoa")) dgvMain.Columns["NgayKhoa"].Visible = false;
            if (dgvMain.Columns.Contains("DaKhoa")) dgvMain.Columns["DaKhoa"].HeaderText = "Đã khóa";
            if (dgvMain.Columns.Contains("DaKhoa"))
            {
                foreach (DataGridViewRow r in dgvMain.Rows)
                {
                    if (LaTrue(r.Cells["DaKhoa"].Value))
                    {
                        r.DefaultCellStyle.BackColor = Color.Gainsboro;
                        r.DefaultCellStyle.ForeColor = Color.DimGray;
                    }
                }
            }
            CapNhatTrangThaiNut();
        }

        private void LoadKhoaApDungCombo()
        {
            // Không có danh sách gợi ý sẵn: người dùng tự nhập khóa áp dụng (VD: Khoa 16+)
            cboKhoaCT.DropDownStyle = ComboBoxStyle.DropDown;
            cboKhoaCT.Items.Clear();
        }

        private object GiaTriKhoaApDung()
            => string.IsNullOrWhiteSpace(cboKhoaCT.Text) ? (object)DBNull.Value : cboKhoaCT.Text.Trim();

        private void XoaTrang()
        {
            txtMaCT.Text = txtTenCT.Text = txtNamBatDau.Text = "";
            cboKhoaCT.Text = "";
        }

        // ====== THÊM ======
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!AppSession.LaNguoiNhapCTDT) return;
            if (!AppSession.KhoaId.HasValue)
            { MessageBox.Show("Chưa chọn khoa quản lý. Đăng nhập lại và chọn khoa."); return; }
            if (string.IsNullOrWhiteSpace(txtMaCT.Text) || string.IsNullOrWhiteSpace(txtTenCT.Text))
            { MessageBox.Show("Nhập đủ Mã và Tên CTĐT."); return; }

            try
            {
                ApiClient.Gui<object>(HttpMethod.Post, "api/ctdt", new
                {
                    maCTDT = txtMaCT.Text.Trim(),
                    tenCTDT = txtTenCT.Text.Trim(),
                    khoaApDung = string.IsNullOrWhiteSpace(cboKhoaCT.Text) ? null : cboKhoaCT.Text.Trim(),
                    namBanHanh = int.TryParse(txtNamBatDau.Text, out int n) ? n : DateTime.Now.Year,
                    khoaId = AppSession.KhoaId
                });

                LoadData(); XoaTrang();

                MessageBox.Show(
                    $"Thêm CTĐT cho {TenKhoaHienTai()} thành công \n",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex) { BaoLoiNghiepVu(ex); }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        // ====== SỬA ======
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!AppSession.LaNguoiNhapCTDT) return;
            if (dgvMain.SelectedRows.Count == 0)
            { MessageBox.Show("Vui lòng chọn CTĐT cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (DongDangChonDaKhoa())
            { MessageBox.Show("CTĐT đã bị khóa, không thể sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(txtMaCT.Text) || string.IsNullOrWhiteSpace(txtTenCT.Text))
            { MessageBox.Show("Nhập đủ Mã và Tên CTĐT."); return; }

            int id = Convert.ToInt32(dgvMain.SelectedRows[0].Cells["CTDTId"].Value);
            try
            {
                ApiClient.Gui<object>(HttpMethod.Put, "api/ctdt/" + id, new
                {
                    ma = txtMaCT.Text.Trim(),
                    ten = txtTenCT.Text.Trim(),
                    kad = string.IsNullOrWhiteSpace(cboKhoaCT.Text) ? null : cboKhoaCT.Text.Trim(),
                    nam = int.TryParse(txtNamBatDau.Text, out int n) ? n : DateTime.Now.Year,
                    khoaId = AppSession.KhoaId
                });
                LoadData();
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex) { BaoLoiNghiepVu(ex); }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        // ====== XÓA ======
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!AppSession.LaNguoiNhapCTDT || dgvMain.SelectedRows.Count == 0) return;
            if (DongDangChonDaKhoa())
            { MessageBox.Show("CTĐT đã bị khóa, không thể xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            string maCTDT = dgvMain.SelectedRows[0].Cells["MaCTDT"].Value?.ToString();
            if (string.IsNullOrEmpty(maCTDT)) return;

            if (MessageBox.Show($"Xóa CTĐT [{maCTDT}]?\n(Toàn bộ Học phần, PLO, Ma trận... sẽ bị xóa nếu chưa có lớp nào mở)",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                ApiClient.Gui<object>(HttpMethod.Delete, "api/ctdt/" + Uri.EscapeDataString(maCTDT), null);

                LoadData(); XoaTrang();
                MessageBox.Show("Xóa CTĐT thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex) { BaoLoiNghiepVu(ex, "Không thể xóa"); }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        // ====== KHÓA CTĐT (chỉ BCN Khoa) ======
        private void btnKhoa_Click(object sender, EventArgs e)
        {
            if (AppSession.VaiTro != "BCNKhoa" || dgvMain.SelectedRows.Count == 0) return;
            string ma = dgvMain.SelectedRows[0].Cells["MaCTDT"].Value?.ToString();
            if (string.IsNullOrEmpty(ma)) return;

            if (DongDangChonDaKhoa())
            {
                if (MessageBox.Show($"Mở khóa CTĐT [{ma}]? Sau khi mở, CTĐT, học phần, ma trận và PLO lại được sửa.",
                    "Xác nhận mở khóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                try
                {
                    ApiClient.Gui<object>(HttpMethod.Put, "api/ctdt/" + Uri.EscapeDataString(ma) + "/mokhoa", null);
                    LoadData();
                    MessageBox.Show("Đã mở khóa CTĐT.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (ApiException ex) { BaoLoiNghiepVu(ex, "Không thể mở khóa"); }
                catch (Exception ex) { UIHelper.BaoLoi(ex); }
                return;
            }

            if (MessageBox.Show(
                $"Khóa CTĐT [{ma}]?\nSau khi khóa sẽ KHÔNG ai được thêm, sửa, xóa CTĐT này (kể cả học phần, ma trận, PLO) cho tới khi BCN mở khóa.",
                "Xác nhận khóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                ApiClient.Gui<object>(HttpMethod.Put, "api/ctdt/" + Uri.EscapeDataString(ma) + "/khoa", null);
                LoadData();
                MessageBox.Show("Đã khóa CTĐT.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex) { BaoLoiNghiepVu(ex, "Không thể khóa"); }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
        }

        // ====== IMPORT FILE TRƯỜNG (CSV/TXT) ======
        private void btnImport_Click(object sender, EventArgs e)
        {
            if (!AppSession.LaNguoiNhapCTDT || !AppSession.KhoaId.HasValue) return;
            using (var ofd = new OpenFileDialog { Filter = "File trường (*.csv;*.txt)|*.csv;*.txt|Tất cả (*.*)|*.*", Title = "Chọn file CTĐT" })
            {
                if (ofd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    var lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                    ImportTrongTransaction(lines);
                    LoadData();
                }
                catch (ApiException ex) { BaoLoiNghiepVu(ex, "Import không thành công"); }
                catch (Exception ex) { MessageBox.Show("Import lỗi (đã rollback):\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void ImportTrongTransaction(string[] lines)
        {
            var kq = ApiClient.Gui<Newtonsoft.Json.Linq.JObject>(HttpMethod.Post, "api/ctdt/import",
                new { dong = lines, khoaId = AppSession.KhoaId });
            MessageBox.Show($"Import thành công: {(int)kq["soCTDT"]} CTĐT, {(int)kq["soHocPhan"]} học phần (về {TenKhoaHienTai()})",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLamMoi_Click(object sender, EventArgs e) { XoaTrang(); dgvMain.ClearSelection(); CapNhatTrangThaiNut(); }

        private void MoDanhSachHocPhan()
        {
            if (!AppSession.LaNguoiNhapCTDT || dgvMain.CurrentRow == null) return;
            var r = dgvMain.CurrentRow;
            int id = Convert.ToInt32(r.Cells["CTDTId"].Value);

            using (var f = new frmDanhSachHocPhanCTDT(
                id, r.Cells["MaCTDT"].Value?.ToString(), r.Cells["TenCTDT"].Value?.ToString()))
                f.ShowDialog(this);
        }

        private void dgvMain_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) { CapNhatTrangThaiNut(); return; }
            var r = dgvMain.SelectedRows[0];
            txtMaCT.Text = r.Cells["MaCTDT"].Value?.ToString() ?? "";
            txtTenCT.Text = r.Cells["TenCTDT"].Value?.ToString() ?? "";
            txtNamBatDau.Text = r.Cells["NamBanHanh"].Value?.ToString() ?? "";
            cboKhoaCT.Text = r.Cells["KhoaApDung"].Value?.ToString() ?? "";
            CapNhatTrangThaiNut();
        }
    }
}