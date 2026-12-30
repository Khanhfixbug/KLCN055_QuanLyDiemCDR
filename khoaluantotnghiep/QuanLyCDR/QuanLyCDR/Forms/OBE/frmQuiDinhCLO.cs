using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.OBE
{
    public partial class frmQuiDinhCLO : Form
    {
        // PHÂN QUYỀN MỚI:
        //    BCN Khoa / Admin : tự sinh CLO, nạp lại (reset), sửa ngưỡng trực tiếp
        //    TBM              : CHỈ XEM toàn bộ
        private bool LaQuanLy => AppSession.VaiTro == "BCNKhoa" || AppSession.VaiTro == "Admin";
        private bool LaTBM => AppSession.VaiTro == "TBM";

        private bool _dangNapCombo = false;
        private bool _dangNap = false;
        private bool _daKhoTao = false;

        private DataTable _dtGocHP = null;

        public frmQuiDinhCLO()
        {
            InitializeComponent();

            if (!LaQuanLy)
                this.Text = "Quy Định Danh Sách CLO — [CHỈ XEM]";

            if (txtDanhSachMaCLO != null) txtDanhSachMaCLO.ReadOnly = true;
            if (btnLuu != null) btnLuu.Visible = (AppSession.VaiTro == "Admin");
            if (btnTuSinh != null) btnTuSinh.Visible = LaQuanLy;
            if (btnLamMoi != null) { btnLamMoi.Visible = true; btnLamMoi.Enabled = true; }

            dgvCLO.CellValueChanged += DgvCLO_CellValueChanged;
            cboHocPhan.SelectedIndexChanged += cboHocPhan_SelectedIndexChanged;

            LoadHocPhanCombo(null);
            _daKhoTao = true;
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            if (_daKhoTao) CapNhatTheoHocPhan();
        }

        /* ============ COMBO HỌC PHẦN + BỘ LỌC (CTĐT + BỘ MÔN + TÊN) ============ */
        private string LayMaCTDTDangChon()
        {
            if (cboLocCTDT == null || cboLocCTDT.SelectedIndex <= 0) return null;
            return cboLocCTDT.Text;
        }

        private void LoadHocPhanCombo(int? giuNguyenHocPhanId)
        {
            string maCTDT = LayMaCTDTDangChon();
            DataTable dt = ApiClient.LayBang("api/quidinhclo/hocphan-theobomon" + ApiClient.Q(new
            {
                MaCTDT = (object)maCTDT
            }));

            if (!dt.Columns.Contains("TenHienThi"))
                dt.Columns.Add("TenHienThi", typeof(string), "MaHocPhan + ' - ' + TenMonHoc");

            _dtGocHP = dt;
            NapComboLocCTDT();
            NapComboLocHP();
            ApDungLocComboHP(giuNguyenHocPhanId);
        }

        private int? LayHocPhanHienTai()
        {
            if (cboHocPhan.SelectedValue == null || cboHocPhan.SelectedValue == DBNull.Value) return null;
            return int.TryParse(cboHocPhan.SelectedValue.ToString(), out int v) ? (int?)v : null;
        }

        private string LayGiaTriCTDT(DataRow r)
        {
            foreach (var col in new[] { "MaCTDT", "TenCTDT", "CTDT" })
            {
                if (r.Table.Columns.Contains(col) && r[col] != null && r[col] != DBNull.Value)
                {
                    string val = r[col].ToString().Trim();
                    if (!string.IsNullOrEmpty(val)) return val;
                }
            }
            return "— chưa gán CTĐT —";
        }

        private void NapComboLocCTDT()
        {
            if (cboLocCTDT == null) return;
            _dangNapCombo = true;
            try
            {
                string dangChon = cboLocCTDT.SelectedIndex > 0 ? cboLocCTDT.Text : null;
                cboLocCTDT.Items.Clear();
                cboLocCTDT.Items.Add("-- Tất cả CTĐT --");

                if (_dtGocHP != null)
                {
                    foreach (DataRow r in _dtGocHP.Rows)
                    {
                        string ctdt = LayGiaTriCTDT(r);
                        if (!cboLocCTDT.Items.Contains(ctdt))
                            cboLocCTDT.Items.Add(ctdt);
                    }
                }

                cboLocCTDT.SelectedIndex = (dangChon == null || cboLocCTDT.Items.IndexOf(dangChon) < 0)
                    ? 0 : cboLocCTDT.Items.IndexOf(dangChon);
            }
            finally { _dangNapCombo = false; }
        }

        private void NapComboLocHP()
        {
            _dangNapCombo = true;
            try
            {
                string dangChon = cboLocBoMon.SelectedIndex > 0 ? cboLocBoMon.Text : null;
                cboLocBoMon.Items.Clear();
                cboLocBoMon.Items.Add("-- Tất cả bộ môn --");

                if (_dtGocHP != null && _dtGocHP.Columns.Contains("TenBoMon"))
                {
                    foreach (DataRow r in _dtGocHP.Rows)
                    {
                        string ten = (r["TenBoMon"] == null || r["TenBoMon"] == DBNull.Value)
                            ? "— chưa gán —" : r["TenBoMon"].ToString();
                        if (!cboLocBoMon.Items.Contains(ten)) cboLocBoMon.Items.Add(ten);
                    }
                }

                cboLocBoMon.SelectedIndex = (dangChon == null || cboLocBoMon.Items.IndexOf(dangChon) < 0)
                    ? 0 : cboLocBoMon.Items.IndexOf(dangChon);
            }
            finally { _dangNapCombo = false; }
        }

        private void ApDungLocComboHP(int? giuNguyenHocPhanId)
        {
            if (_dtGocHP == null) return;

            var dk = new List<string>();

            if (cboLocCTDT != null && cboLocCTDT.SelectedIndex > 0)
            {
                string ctdt = cboLocCTDT.Text.Replace("'", "''");
                var conds = new List<string>();
                foreach (var col in new[] { "MaCTDT", "TenCTDT", "CTDT" })
                {
                    if (_dtGocHP.Columns.Contains(col))
                    {
                        if (cboLocCTDT.Text == "— chưa gán CTĐT —")
                            conds.Add($"({col} IS NULL OR {col} = '')");
                        else
                            conds.Add($"{col} = '{ctdt}'");
                    }
                }
                if (conds.Count > 0)
                    dk.Add("(" + string.Join(" OR ", conds) + ")");
            }

            if (cboLocBoMon.SelectedIndex > 0)
            {
                string ten = cboLocBoMon.Text;
                dk.Add(ten == "— chưa gán —" ? "TenBoMon IS NULL" : $"TenBoMon = '{ten.Replace("'", "''")}'");
            }

            string kw = (txtLocTen.Text ?? "").Trim();
            if (kw.Length > 0)
            {
                string esc = kw.Replace("'", "''").Replace("[", "[[]]").Replace("%", "[%]").Replace("_", "[_]");
                dk.Add($"(TenMonHoc LIKE '%{esc}%' OR MaHocPhan LIKE '%{esc}%')");
            }

            int? cu = LayHocPhanHienTai();
            _dangNapCombo = true;
            try
            {
                cboHocPhan.DataSource = (dk.Count == 0)
                    ? (object)_dtGocHP
                    : new DataView(_dtGocHP, string.Join(" AND ", dk), "", DataViewRowState.CurrentRows);
                cboHocPhan.DisplayMember = "TenHienThi";
                cboHocPhan.ValueMember = "HocPhanId";

                int? muonGiu = giuNguyenHocPhanId ?? cu;
                int idx = -1;
                if (muonGiu.HasValue)
                    for (int i = 0; i < cboHocPhan.Items.Count; i++)
                        if (Convert.ToInt32(((DataRowView)cboHocPhan.Items[i])["HocPhanId"]) == muonGiu.Value) { idx = i; break; }
                cboHocPhan.SelectedIndex = (idx >= 0) ? idx : (cboHocPhan.Items.Count > 0 ? 0 : -1);
            }
            finally { _dangNapCombo = false; }

            int? moi = LayHocPhanHienTai();
            if (!Equals(cu, moi)) CapNhatTheoHocPhan();
        }

        private void cboLocCTDT_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangNapCombo) return;
            ApDungLocComboHP(LayHocPhanHienTai());
        }

        private void cboLocBoMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangNapCombo) return;
            ApDungLocComboHP(LayHocPhanHienTai());
        }

        private void txtLocTen_TextChanged(object sender, EventArgs e) => ApDungLocComboHP(LayHocPhanHienTai());

        private void btnXoaLoc_Click(object sender, EventArgs e)
        {
            _dangNapCombo = true;
            try
            {
                if (cboLocCTDT != null && cboLocCTDT.Items.Count > 0) cboLocCTDT.SelectedIndex = 0;
                if (cboLocBoMon.Items.Count > 0) cboLocBoMon.SelectedIndex = 0;
                txtLocTen.Text = "";
            }
            finally { _dangNapCombo = false; }
            ApDungLocComboHP(null);
        }

        /* ============ ĐỔI MÔN → BCN: TỰ SINH | TBM: CHỈ XEM ============ */
        private void cboHocPhan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangNapCombo) return;
            CapNhatTheoHocPhan();
        }

        private void CapNhatTheoHocPhan()
        {
            if (LaQuanLy) TuSinhCLOTuMaTran(false);
            else ChiXemHienTai();
        }

        /* ============ NÚT TỰ ĐỘNG SINH (CHỈ BCN/ADMIN) ============ */
        private void btnTuSinh_Click(object sender, EventArgs e)
        {
            if (!LaQuanLy) return;
            TuSinhCLOTuMaTran(true);
        }

        /* ============ NÚT NẠP LẠI: BCN = RESET + SINH LẠI | TBM = ĐỌC LẠI ============ */
        private void btnNapLai_Click(object sender, EventArgs e)
        {
            int? hienTai = LayHocPhanHienTai();
            LoadHocPhanCombo(hienTai);
            if (LaQuanLy) TuSinhCLOTuMaTran(false);
            else ChiXemHienTai();
        }

        /* ============================================================
           TỰ SINH CLO1..CLOn THEO THỨ TỰ PLO + ĐỒNG BỘ ÁNH XẠ + MỨC NL
           ============================================================ */
        private void TuSinhCLOTuMaTran(bool baoLoi)
        {
            int? hpOpt = LayHocPhanHienTai();
            if (hpOpt == null) { dgvCLO.DataSource = null; txtDanhSachMaCLO.Text = ""; return; }
            int hpId = hpOpt.Value;

            DataTable dtMt = ApiClient.LayBang("api/quidinhclo/matran-hocphan" + ApiClient.Q(new { hp = (object)(hpId) }));

            if (dtMt.Rows.Count == 0)
            {
                txtDanhSachMaCLO.Text = TaiDanhSachCLOHienTai(hpId);
                LoadGridCLO(hpId);
                return;
            }

            var sb = new StringBuilder();
            for (int i = 1; i <= dtMt.Rows.Count; i++)
            {
                if (i > 1) sb.Append(", ");
                sb.Append("CLO" + i);
            }
            string danhSach = sb.ToString();

            try
            {
                ApiClient.GuiBang(HttpMethod.Post, "api/quidinhclo/thietlap-dsclo", new { HocPhanId = (object)(hpId), DanhSachMaCLO = (object)(danhSach) });
                ApiClient.GuiVoid(HttpMethod.Post, "api/quidinhclo/xoa-cloplo-hocphan", new { hp = (object)(hpId) });
                ApiClient.GuiVoid(HttpMethod.Post, "api/quidinhclo/tao-cloplo-tumatran", new { hp = (object)(hpId) });

                txtDanhSachMaCLO.Text = danhSach;

                if (baoLoi)
                    MessageBox.Show("Đã tự động sinh và ánh xạ CLO theo thứ tự PLO thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex) when (ex.Ma != 0)
            {
                if (baoLoi)
                    MessageBox.Show(ex.Message, "Lỗi lưu CLO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDanhSachMaCLO.Text = TaiDanhSachCLOHienTai(hpId);
            }

            LoadGridCLO(hpId);
        }

        /* ============ CHẾ ĐỘ CHỈ XEM (TBM) ============ */
        private void ChiXemHienTai()
        {
            int? hpOpt = LayHocPhanHienTai();
            if (hpOpt == null) { dgvCLO.DataSource = null; txtDanhSachMaCLO.Text = ""; return; }
            txtDanhSachMaCLO.Text = TaiDanhSachCLOHienTai(hpOpt.Value);
            LoadGridCLO(hpOpt.Value);
        }

        private string TaiDanhSachCLOHienTai(int hpId)
        {
            var dt = ApiClient.LayBang("api/quidinhclo/maclo-hocphan" + ApiClient.Q(new { hp = (object)(hpId) }));
            var sb = new StringBuilder();
            foreach (DataRow r in dt.Rows)
            {
                if (sb.Length > 0) sb.Append(", ");
                sb.Append(r["MaCLO"]);
            }
            return sb.ToString();
        }

        /* ============ LƯỚI CLO: CHỈ BCN/ADMIN SỬA ĐƯỢC NGƯỠNG ============ */
        private void LoadGridCLO(int hpId)
        {
            _dangNap = true;
            dgvCLO.DataSource = ApiClient.LayBang("api/quidinhclo/clo-hocphan" + ApiClient.Q(new { hp = (object)(hpId) }));

            foreach (DataGridViewColumn c in dgvCLO.Columns) c.ReadOnly = true;
            if (dgvCLO.Columns.Contains("NguongDatPhanTram"))
            {
                dgvCLO.Columns["NguongDatPhanTram"].ReadOnly = !LaQuanLy;
                dgvCLO.Columns["NguongDatPhanTram"].HeaderText = "Ngưỡng đạt (%)";
            }

            if (dgvCLO.Columns.Contains("CLOId")) dgvCLO.Columns["CLOId"].Visible = false;
            if (dgvCLO.Columns.Contains("MaCLO")) dgvCLO.Columns["MaCLO"].HeaderText = "Mã CLO";
            if (dgvCLO.Columns.Contains("MoTa")) dgvCLO.Columns["MoTa"].HeaderText = "Mô tả";
            if (dgvCLO.Columns.Contains("MucNangLuc")) dgvCLO.Columns["MucNangLuc"].HeaderText = "Mức NL";
            if (dgvCLO.Columns.Contains("MucDoNangLuc_CuNhan")) dgvCLO.Columns["MucDoNangLuc_CuNhan"].HeaderText = "Ký hiệu ma trận";
            if (dgvCLO.Columns.Contains("DanhSachPLO")) dgvCLO.Columns["DanhSachPLO"].HeaderText = "Ánh xạ PLO";

            _dangNap = false;
        }

        /* ============ SỬA NGƯỠNG: CHỈ BCN/ADMIN, LƯU NGAY ============ */
        private void DgvCLO_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_dangNap || e.RowIndex < 0) return;
            if (!LaQuanLy) return;
            if (dgvCLO.Columns[e.ColumnIndex].Name != "NguongDatPhanTram") return;

            var row = dgvCLO.Rows[e.RowIndex];
            if (row.Cells["CLOId"].Value == null || row.Cells["CLOId"].Value == DBNull.Value) return;
            int cloId = Convert.ToInt32(row.Cells["CLOId"].Value);

            if (!int.TryParse(row.Cells["NguongDatPhanTram"].Value?.ToString(), out int moi) || moi < 0 || moi > 100)
            {
                MessageBox.Show("Ngưỡng đạt phải là số 0–100.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _dangNap = true;
                if (LayHocPhanHienTai().HasValue) LoadGridCLO(LayHocPhanHienTai().Value);
                _dangNap = false;
                return;
            }

            ApiClient.GuiVoid(HttpMethod.Put, "api/quidinhclo/nguong-clo", new { n = (object)(moi), c = (object)(cloId) });
        }

        /* ============ LƯU TAY (CHỈ ADMIN) ============ */
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (AppSession.VaiTro != "Admin") return;
            int? hpOpt = LayHocPhanHienTai();
            if (hpOpt == null) return;

            try
            {
                ApiClient.GuiBang(HttpMethod.Post, "api/quidinhclo/thietlap-dsclo", new { HocPhanId = (object)(hpOpt.Value), DanhSachMaCLO = (object)(txtDanhSachMaCLO.Text.Trim()) });
                LoadGridCLO(hpOpt.Value);
                MessageBox.Show("Đã lưu danh sách CLO ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show(ex.Message, "Lỗi lưu CLO", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}