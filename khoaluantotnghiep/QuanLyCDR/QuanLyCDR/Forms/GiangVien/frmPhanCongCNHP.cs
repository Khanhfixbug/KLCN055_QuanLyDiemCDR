using System;
using System.Data;
using System.Net.Http;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.GiangVien
{
    public partial class frmPhanCongCNHP : Form
    {
        public frmPhanCongCNHP()
        {
            InitializeComponent();
            if (!(AppSession.VaiTro == "Admin" || AppSession.VaiTro == "TBM"))
            {
                gbxEditor.Enabled = false;
                MessageBox.Show("Chỉ Trưởng bộ môn (TBM)/Admin mới có quyền phân công Chủ nhiệm học phần.",
                    "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            LoadCTDTCombo();
            LoadCombos();
            LoadData();
            // Gắn sự kiện sau khi nạp xong để không tải lặp
            cboCTDT.SelectedIndexChanged += cboCTDT_SelectedIndexChanged;
        }

        private void cboCTDT_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCombos();
            LoadData();
        }

        // ====== TIỆN ÍCH ======
        private static string TimCot(DataTable dt, params string[] ungVien)
        {
            foreach (var c in ungVien)
                if (dt.Columns.Contains(c)) return c;
            return null;
        }

        private static object Gt(DataRow r, string col)
        {
            return r.Table.Columns.Contains(col) ? r[col] : DBNull.Value;
        }

        // null = tất cả CTĐT của bộ môn
        private object MaCTDTDangChon()
        {
            var v = cboCTDT.SelectedValue;
            if (v == null || v == DBNull.Value || string.IsNullOrWhiteSpace(v.ToString())) return null;
            return v.ToString();
        }

        private void LoadCTDTCombo()
        {
            try
            {
                DataTable dt = ApiClient.LayBang("api/hocphan/combo-ctdt");
                if (dt.Columns.Count == 0)
                {
                    dt.Columns.Add("MaCTDT", typeof(string));
                    dt.Columns.Add("Ten", typeof(string));
                }
                string cotMa = TimCot(dt, "MaCTDT", "CTDTId", "Ma") ?? dt.Columns[0].ColumnName;
                string cotTen = TimCot(dt, "Ten", "TenCTDT", "TenChuongTrinh")
                                ?? (dt.Columns.Count > 1 ? dt.Columns[1].ColumnName : cotMa);

                var tatCa = dt.NewRow();
                tatCa[cotMa] = DBNull.Value;
                tatCa[cotTen] = "-- Tất cả CTĐT --";
                dt.Rows.InsertAt(tatCa, 0);

                cboCTDT.DisplayMember = cotTen;
                cboCTDT.ValueMember = cotMa;
                cboCTDT.DataSource = dt;
                cboCTDT.SelectedIndex = 0;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải danh sách CTĐT:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // Học phần của bộ môn, lọc theo CTĐT đang chọn
        private DataTable LayHocPhanTheoBoMon()
        {
            return ApiClient.LayBang("api/phancong/cnhp/hocphan-theobomon" + ApiClient.Q(new { MaCTDT = MaCTDTDangChon() }));
        }

        // chonHocPhanId: học phần cần chọn lại sau khi nạp (null = dòng đầu)
        private void LoadData(object chonHocPhanId = null)
        {
            try
            {
                var dtHocPhan = LayHocPhanTheoBoMon();

                DataTable dtGrid = new DataTable();
                dtGrid.Columns.Add("HocPhanId", typeof(int));
                dtGrid.Columns.Add("MaHocPhan", typeof(string));
                dtGrid.Columns.Add("TenMonHoc", typeof(string));
                dtGrid.Columns.Add("MaCTDT", typeof(string));
                dtGrid.Columns.Add("GiangVienId", typeof(int));
                dtGrid.Columns.Add("TenCNHP", typeof(string));
                dtGrid.Columns.Add("BoMon", typeof(string));
                dtGrid.Columns.Add("NgayGanCNHP", typeof(DateTime));

                object ctdtLoc = MaCTDTDangChon();

                foreach (DataRow row in dtHocPhan.Rows)
                {
                    int hpId = Convert.ToInt32(row["HocPhanId"]);
                    var dtCNHP = ApiClient.LayBang("api/phancong/cnhp/hienhanh" + ApiClient.Q(new { hpId = (object)(hpId) }));

                    DataRow newRow = dtGrid.NewRow();
                    newRow["HocPhanId"] = hpId;
                    newRow["MaHocPhan"] = Gt(row, "MaHocPhan").ToString();
                    newRow["TenMonHoc"] = Gt(row, "TenMonHoc").ToString();

                    object ctdt = Gt(row, "MaCTDT");
                    if (ctdt == DBNull.Value) ctdt = ctdtLoc ?? (object)DBNull.Value;
                    newRow["MaCTDT"] = ctdt == DBNull.Value ? (object)DBNull.Value : ctdt.ToString();

                    if (dtCNHP.Rows.Count > 0 && Gt(dtCNHP.Rows[0], "GiangVienId") != DBNull.Value)
                    {
                        var c = dtCNHP.Rows[0];
                        newRow["GiangVienId"] = Convert.ToInt32(c["GiangVienId"]);
                        newRow["TenCNHP"] = Gt(c, "TenCNHP").ToString();
                        object bm = Gt(c, "BoMon");
                        newRow["BoMon"] = bm == DBNull.Value ? (object)DBNull.Value : bm.ToString();

                        object ng = Gt(c, "NgayGanCNHP");
                        DateTime d;
                        if (ng is DateTime) newRow["NgayGanCNHP"] = (DateTime)ng;
                        else if (ng != DBNull.Value && DateTime.TryParse(ng.ToString(), out d)) newRow["NgayGanCNHP"] = d;
                        else newRow["NgayGanCNHP"] = DBNull.Value;
                    }
                    else
                    {
                        newRow["GiangVienId"] = DBNull.Value;
                        newRow["TenCNHP"] = "- chưa gán -";
                        newRow["BoMon"] = DBNull.Value;
                        newRow["NgayGanCNHP"] = DBNull.Value;
                    }
                    dtGrid.Rows.Add(newRow);
                }

                dgvMain.DataSource = dtGrid;

                if (dgvMain.Columns.Contains("HocPhanId")) dgvMain.Columns["HocPhanId"].Visible = false;
                if (dgvMain.Columns.Contains("GiangVienId")) dgvMain.Columns["GiangVienId"].Visible = false;
                if (dgvMain.Columns.Contains("MaHocPhan")) dgvMain.Columns["MaHocPhan"].HeaderText = "Mã học phần";
                if (dgvMain.Columns.Contains("TenMonHoc")) dgvMain.Columns["TenMonHoc"].HeaderText = "Tên môn học";
                if (dgvMain.Columns.Contains("MaCTDT")) dgvMain.Columns["MaCTDT"].HeaderText = "CTĐT";
                if (dgvMain.Columns.Contains("TenCNHP")) dgvMain.Columns["TenCNHP"].HeaderText = "Chủ nhiệm học phần";
                if (dgvMain.Columns.Contains("BoMon")) dgvMain.Columns["BoMon"].HeaderText = "Bộ môn";
                if (dgvMain.Columns.Contains("NgayGanCNHP"))
                {
                    dgvMain.Columns["NgayGanCNHP"].HeaderText = "Ngày gán";
                    dgvMain.Columns["NgayGanCNHP"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                ChonDongHocPhan(chonHocPhanId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách CNHP:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Chọn lại đúng học phần vừa thao tác để combobox không nhảy về dòng đầu
        private void ChonDongHocPhan(object hocPhanId)
        {
            if (hocPhanId == null || hocPhanId == DBNull.Value) return;
            int id;
            if (!int.TryParse(hocPhanId.ToString(), out id)) return;
            foreach (DataGridViewRow r in dgvMain.Rows)
            {
                if (r.Cells["HocPhanId"].Value != null && Convert.ToInt32(r.Cells["HocPhanId"].Value) == id)
                {
                    dgvMain.ClearSelection();
                    r.Selected = true;
                    foreach (DataGridViewCell c in r.Cells)
                        if (c.Visible) { dgvMain.CurrentCell = c; break; }
                    return;
                }
            }
        }

        private void LoadCombos()
        {
            try
            {
                // Học phần của bộ môn, lọc theo CTĐT đang chọn; hiển thị "Mã - Tên"
                DataTable dtHP = LayHocPhanTheoBoMon();
                if (dtHP.Columns.Contains("MaHocPhan") && dtHP.Columns.Contains("TenMonHoc") && !dtHP.Columns.Contains("Hien"))
                    dtHP.Columns.Add("Hien", typeof(string), "MaHocPhan + ' - ' + TenMonHoc");
                UIHelper.FillCombo(cboHocPhan, dtHP, dtHP.Columns.Contains("Hien") ? "Hien" : "TenMonHoc", "HocPhanId");

                // Giảng viên cùng bộ môn với TBM đang đăng nhập
                DataTable dtGV = ApiClient.LayBang("api/phancong/cnhp/giangvien-theobomon");
                UIHelper.FillCombo(cboGV, dtGV, "HoTen", "GiangVienId");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách học phần / giảng viên:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool KiemTraQuyen()
        {
            if (AppSession.VaiTro == "Admin" || AppSession.VaiTro == "TBM") return true;
            MessageBox.Show("Bạn không có quyền thao tác phân công CNHP.", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        private void btnGanCNHP_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;
            var hp = UIHelper.LayGiaTriCombo(cboHocPhan);
            var gv = UIHelper.LayGiaTriCombo(cboGV);
            if (hp == null || gv == null) { MessageBox.Show("Chọn đủ học phần và giảng viên cần gán CNHP."); return; }
            try
            {
                ApiClient.GuiBang(HttpMethod.Post, "api/phancong/cnhp/gan", new { HocPhanId = (object)(hp), GiangVienId = (object)(gv) });
                LoadData(hp);
                MessageBox.Show("Gán CNHP thành công \n" +
                    "• GV được nâng vai trò CNHP (nếu đang là Giảng viên).\n" +
                    "• CNHP cũ của môn (nếu có) tự hạ về Giảng viên khi không còn môn nào.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show(ex.Message, "Lỗi gán CNHP", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void btnBoCNHP_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;
            var hp = UIHelper.LayGiaTriCombo(cboHocPhan);
            if (hp == null) { MessageBox.Show("Chọn học phần cần gỡ CNHP."); return; }
            if (MessageBox.Show("Gỡ chủ nhiệm học phần đang chọn?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                ApiClient.GuiBang(HttpMethod.Post, "api/phancong/cnhp/bo", new { HocPhanId = (object)(hp) });
                LoadData(hp);
            }
            catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadCombos();
            LoadData();
        }

        private void dgvMain_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return;
            var row = dgvMain.SelectedRows[0];
            try
            {
                cboHocPhan.SelectedValue = Convert.ToInt32(row.Cells["HocPhanId"].Value);
                if (row.Cells["GiangVienId"].Value == null || row.Cells["GiangVienId"].Value == DBNull.Value)
                    cboGV.SelectedIndex = -1;
                else
                    cboGV.SelectedValue = Convert.ToInt32(row.Cells["GiangVienId"].Value);
            }
            catch { }
        }
    }
}
