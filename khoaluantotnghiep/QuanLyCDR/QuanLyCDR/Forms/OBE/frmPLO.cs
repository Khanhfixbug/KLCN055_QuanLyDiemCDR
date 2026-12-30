using System;
using System.Data;
using System.Drawing;
using System.Net.Http;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.OBE
{
    public partial class frmPLO : Form
    {
        private DataTable _dtGoc = null;
        private DataTable _dtCTDT = null;
        private bool _dangNapLoc = false;

        private bool LaBCN => AppSession.LaBCNKhoa || AppSession.LaAdmin;

        public frmPLO()
        {
            InitializeComponent();

            btnThem.Visible = false;
            btnXoa.Visible = false;

            if (!LaBCN)
            {
                gbxEditor.Enabled = false;
                Text += " (Chỉ xem: Nội dung & Mức năng lực do BCN Khoa đặt)";
            }
            else
            {
                txtMaPLO.ReadOnly = true; txtMaPLO.BackColor = Color.FromArgb(235, 235, 235);
               
                cboCTDT.Enabled = false;
                btnSua.Text = "Lưu nội dung + mức NL";
                Text += " (BCN Khoa: Chỉnh sửa Nội dung & Mức năng lực)";
            }

            LoadCTDTCombo();
            LoadMucDoCombos();
            LoadData();
        }

        private void cboLocCTDT_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_dangNapLoc) ApDungLoc();
        }

        private void LoadCTDTCombo()
        {
            try
            {
                _dtCTDT = ApiClient.LayBang("api/plo/combo-ctdt");
                UIHelper.FillCombo(cboCTDT, _dtCTDT, "TenCTDT", "CTDTId");

                _dangNapLoc = true;
                cboLocCTDT.Items.Clear();
                cboLocCTDT.Items.Add("-- Tất cả CTĐT --");
                if (_dtCTDT != null)
                    foreach (DataRow r in _dtCTDT.Rows)
                        cboLocCTDT.Items.Add(r["CTDTId"] + " - " + r["TenCTDT"]);
                cboLocCTDT.SelectedIndex = 0;
                _dangNapLoc = false;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải danh sách CTĐT:\n" + ex.Message); }
        }

        private void LoadMucDoCombos()
        {
            var dt = new DataTable();
            dt.Columns.Add("MaMucDo"); dt.Columns.Add("TenMucDo");
            foreach (var s in new[] {
                "C1|Nhớ","C2|Hiểu","C3|Vận dụng","C4|Phân tích","C5|Đánh giá","C6|Sáng tạo",
                "P1|Bắt chước","P2|Thao tác","P3|Chính xác","P4|Phối hợp","P5|Thuần thục","P6|Thực tế",
                "A1|Tiếp nhận","A2|Đáp ứng","A3|Đánh giá","A4|Tổ chức","A5|Phẩm chất","A6|Thái độ" })
            {
                var p = s.Split('|');
                dt.Rows.Add(p[0], p[1]);
            }
            cboMucCN.DataSource = dt.Copy(); cboMucCN.DisplayMember = "MaMucDo"; cboMucCN.ValueMember = "MaMucDo";
            cboMucKS.DataSource = dt; cboMucKS.DisplayMember = "MaMucDo"; cboMucKS.ValueMember = "MaMucDo";
        }

        private void LoadData()
        {
            try
            {
                _dtGoc = ApiClient.LayBang("api/plo/danhsach");
                ApDungLoc();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải PLO:\n" + ex.Message); }
        }

        private void ApDungLoc()
        {
            if (_dtGoc == null) { dgvMain.DataSource = null; return; }

            object nguon;
            if (cboLocCTDT.SelectedIndex > 0 && _dtCTDT != null)
            {
                int id = Convert.ToInt32(_dtCTDT.Rows[cboLocCTDT.SelectedIndex - 1]["CTDTId"]);
                nguon = new DataView(_dtGoc, "CTDTId = " + id, "ThuTu ASC, MaPLO ASC", DataViewRowState.CurrentRows);
            }
            else
            {
                nguon = new DataView(_dtGoc, "", "CTDTId ASC, ThuTu ASC, MaPLO ASC", DataViewRowState.CurrentRows);
            }
            dgvMain.DataSource = nguon;

            if (dgvMain.Columns.Contains("PLOId")) dgvMain.Columns["PLOId"].Visible = false;
            if (dgvMain.Columns.Contains("CTDTId")) dgvMain.Columns["CTDTId"].Visible = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!LaBCN || dgvMain.SelectedRows.Count == 0)
            { MessageBox.Show("Vui lòng chọn một dòng PLO trên lưới để sửa."); return; }

            var r = dgvMain.SelectedRows[0];
            try
            {
                int tt = LayThuTuLoi(r);
                if (tt <= 0)
                { MessageBox.Show("Không xác định được thứ tự. Hãy nhập số > 0 vào ô Thứ tự."); return; }

                ApiClient.GuiVoid(HttpMethod.Put, "api/plo/sua", new
                {
                    id = Convert.ToInt32(r.Cells["PLOId"].Value),
                    ma = r.Cells["MaPLO"].Value?.ToString(),
                    ct = Convert.ToInt32(r.Cells["CTDTId"].Value),
                    tt = tt,
                    nd = string.IsNullOrWhiteSpace(txtNoiDung.Text) ? null : txtNoiDung.Text.Trim(),
                    cn = cboMucCN.SelectedValue?.ToString(),
                    ks = cboMucKS.SelectedValue?.ToString()
                });

                MessageBox.Show("Cập nhật nội dung và mức năng lực PLO thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi sửa PLO:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private int LayThuTuLoi(DataGridViewRow r)
        {
            if (int.TryParse(txtThuTu.Text.Trim(), out int nhap) && nhap > 0) return nhap;

            object v = r.Cells["ThuTu"].Value;
            if (v != null && v != DBNull.Value && int.TryParse(v.ToString(), out int hienTai) && hienTai > 0)
                return hienTai;

            string ma = r.Cells["MaPLO"].Value?.ToString() ?? "";
            string so = "";
            foreach (char c in ma) if (char.IsDigit(c)) so += c;
            if (so.Length > 0 && int.TryParse(so, out int tuMa) && tuMa > 0) return tuMa;

            return 0;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaPLO.Text = "";
            txtNoiDung.Text = "";
            txtThuTu.Text = "";
            dgvMain.ClearSelection();
        }

        private void dgvMain_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return;
            var r = dgvMain.SelectedRows[0];

            txtMaPLO.Text = r.Cells["MaPLO"].Value?.ToString() ?? "";
            txtNoiDung.Text = r.Cells["NoiDungPLO"].Value?.ToString() ?? "";
            object v = r.Cells["ThuTu"].Value;
            txtThuTu.Text = (v == null || v == DBNull.Value) ? "" : v.ToString();

            try { cboCTDT.SelectedValue = Convert.ToInt32(r.Cells["CTDTId"].Value); } catch { }
            try { cboMucCN.SelectedValue = r.Cells["MucDoNangLuc_CuNhan"].Value?.ToString(); } catch { }
            try { cboMucKS.SelectedValue = r.Cells["MucDoNangLuc_KySu"].Value?.ToString(); } catch { }
        }

        private void btnThem_Click(object sender, EventArgs e) { }
        private void btnXoa_Click(object sender, EventArgs e) { }
    }
}