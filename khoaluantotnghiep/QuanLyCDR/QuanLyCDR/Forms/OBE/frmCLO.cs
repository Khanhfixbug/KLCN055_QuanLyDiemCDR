using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.OBE
{
    public partial class frmCLO : Form
    {
        private const string API_COMBO_CTDt = "api/plo/combo-ctdt";
        private const string API_DS_CLO = "api/clo/danhsach";
        private const string API_SUA_CLO = "api/clo/sua";
        private const string API_DS_HP = "api/hocphan/danhsach-theobomon";   // MỚI: nguồn ghép CTDTId

        private DataTable _dtCLOAll = null;
        private bool _dangNapLoc = false;

        private bool LaBCN => AppSession.LaBCNKhoa || AppSession.LaAdmin;
        private bool LaCNHP => AppSession.VaiTro == "CNHP" || AppSession.VaiTro == "GiangVien";

        public frmCLO()
        {
            InitializeComponent();

            cboLocCTDT.SelectedIndexChanged += (s, e) => { if (!_dangNapLoc) LoadData(); };

            LoadCTDTCombo();
            LoadMucDoCombos();
            CapNhatQuyen();
            LoadData();
        }

        private void LoadCTDTCombo()
        {
            try
            {
                var dt = ApiClient.LayBang(API_COMBO_CTDt);
                _dangNapLoc = true;
                cboLocCTDT.Items.Clear();
                cboLocCTDT.Items.Add("-- Tất cả CTĐT --");
                foreach (DataRow r in dt.Rows)
                    cboLocCTDT.Items.Add(r["CTDTId"] + " - " + r["TenCTDT"]);
                cboLocCTDT.SelectedIndex = 0;
                _dangNapLoc = false;
                cboLocCTDT.Tag = dt;
            }
            catch (Exception ex)
            {
                _dangNapLoc = false;
                MessageBox.Show("Lỗi tải danh sách CTĐT:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatQuyen()
        {
            btnThem.Visible = false;
            btnXoa.Visible = false;
            // Ngưỡng đạt CLO cố định 40% (script 26)
            nudNguong.Value = 40; nudNguong.ReadOnly = true; nudNguong.Increment = 0; nudNguong.BackColor = Color.FromArgb(235, 235, 235);

            if (LaBCN)
            {
                txtMoTa.ReadOnly = true; txtMoTa.BackColor = Color.FromArgb(235, 235, 235);
                txtMaCLO.ReadOnly = true; txtMaCLO.BackColor = Color.FromArgb(235, 235, 235);
                btnSua.Text = "Lưu mức NL";
                Text += " (BCN Khoa: đặt mức năng lực cử nhân/kỹ sư)";
            }
            else if (LaCNHP)
            {
                nudNguong.ReadOnly = true; nudNguong.BackColor = Color.FromArgb(235, 235, 235);
                cboMucCN.Enabled = false;
                cboMucKS.Enabled = false;
                txtMaCLO.ReadOnly = true; txtMaCLO.BackColor = Color.FromArgb(235, 235, 235);
                btnSua.Text = "Lưu mô tả";
                Text += " (CNHP: chỉ mô tả nội dung CLO)";
            }
            else
            {
                foreach (Control c in new Control[] { txtMaCLO, txtMoTa, nudNguong, cboMucCN, cboMucKS, btnSua })
                    c.Enabled = false;
                Text += " (chỉ xem)";
            }
        }

        private bool _daCanhBaoCotLoc = false;

        /* ============================================================
           MỚI: Nếu API chưa trả về CTDTId thì TỰ GHÉP ở client:
           HocPhanId --(api/hocphan/danhsach-theobomon)--> TenCTDT
           TenCTDT   --(bảng trong combo lọc)--------------> CTDTId
           ============================================================ */
        private void BoSungCotCTDT(DataTable dtClo)
        {
            if (dtClo == null || dtClo.Columns.Contains("CTDTId") || !dtClo.Columns.Contains("HocPhanId"))
                return;

            try
            {
                // 1) HocPhanId -> TenCTDT
                var dtHP = ApiClient.LayBang(API_DS_HP + ApiClient.Q(new { MaCTDT = (object)null }));
                var mapHpTen = new Dictionary<int, string>();
                foreach (DataRow r in dtHP.Rows)
                    mapHpTen[Convert.ToInt32(r["HocPhanId"])] = Convert.ToString(r["TenCTDT"]);

                // 2) TenCTDT -> CTDTId (lấy từ bảng đã nạp vào combo lọc)
                var mapTenId = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                if (cboLocCTDT.Tag is DataTable dtCT)
                    foreach (DataRow r in dtCT.Rows)
                        mapTenId[Convert.ToString(r["TenCTDT"])] = Convert.ToInt32(r["CTDTId"]);

                // 3) Thêm cột CTDTId và điền giá trị
                var col = dtClo.Columns.Add("CTDTId", typeof(int));
                col.DefaultValue = 0;
                foreach (DataRow r in dtClo.Rows)
                {
                    int hpId = Convert.ToInt32(r["HocPhanId"]);
                    string tenCT; int ctdtId;
                    if (mapHpTen.TryGetValue(hpId, out tenCT) && mapTenId.TryGetValue(tenCT, out ctdtId))
                        r["CTDTId"] = ctdtId;
                }
                dtClo.AcceptChanges();
            }
            catch
            {
                // Ghép thất bại thì giữ nguyên (sẽ hiện tất cả + cảnh báo 1 lần)
            }
        }

        private void LoadData()
        {
            try
            {
                if (_dtCLOAll == null)
                {
                    _dtCLOAll = ApiClient.LayBang(API_DS_CLO);
                    BoSungCotCTDT(_dtCLOAll);   // MỚI
                }

                string filter = "";
                if (cboLocCTDT.SelectedIndex > 0 && cboLocCTDT.Tag is DataTable dtCT)
                {
                    DataRow rowCT = dtCT.Rows[cboLocCTDT.SelectedIndex - 1];

                    if (_dtCLOAll.Columns.Contains("CTDTId") && dtCT.Columns.Contains("CTDTId"))
                        filter = $"CTDTId = {Convert.ToInt32(rowCT["CTDTId"])}";
                    else if (_dtCLOAll.Columns.Contains("MaCTDT") && dtCT.Columns.Contains("MaCTDT"))
                        filter = $"MaCTDT = '{Convert.ToString(rowCT["MaCTDT"]).Replace("'", "''")}'";
                    else if (!_daCanhBaoCotLoc)
                    {
                        _daCanhBaoCotLoc = true;
                        string cacCot = string.Join(", ", _dtCLOAll.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
                        MessageBox.Show(
                            "Dữ liệu CLO từ API chưa có cột CTDTId (hoặc MaCTDT) nên chưa lọc được theo CTĐT, đang hiện tất cả CLO.\n\nCác cột API đang trả về:\n" + cacCot,
                            "Chưa lọc được theo CTĐT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                string sort = _dtCLOAll.Columns.Contains("MaCLO") ? "MaCLO ASC" : "";
                dgvMain.DataSource = new DataView(_dtCLOAll, filter, sort, DataViewRowState.CurrentRows);
                FormatGrid();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải CLO:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void FormatGrid()
        {
            foreach (var c in new[] { "CLOId", "HocPhanId", "CTDTId" })
                if (dgvMain.Columns.Contains(c)) dgvMain.Columns[c].Visible = false;

            void Dat(string col, string text, int? w = null)
            {
                if (!dgvMain.Columns.Contains(col)) return;
                dgvMain.Columns[col].HeaderText = text;
                if (w.HasValue)
                {
                    dgvMain.Columns[col].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvMain.Columns[col].Width = w.Value;
                }
            }
            Dat("MaCLO", "Mã CLO", 90);
            Dat("MoTa", "Mô tả");
            Dat("MucNangLuc", "Mức NL", 70);
            Dat("MucDoNangLuc_CuNhan", "MĐNL cử nhân", 110);
            Dat("MucDoNangLuc_KySu", "MĐNL kỹ sư", 110);
            Dat("NguongDatPhanTram", "Ngưỡng (%)", 90);
            Dat("MaHocPhan", "Mã học phần", 110);      // MỚI: tiêu đề đẹp
            Dat("TenMonHoc", "Tên môn học", 220);      // MỚI: tiêu đề đẹp

            if (dgvMain.Columns.Contains("MoTa"))
            {
                dgvMain.Columns["MoTa"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dgvMain.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            }
        }

        private void dgvMain_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) return;
            var r = dgvMain.SelectedRows[0];
            if (!dgvMain.Columns.Contains("MaCLO")) return;

            txtMaCLO.Text = r.Cells["MaCLO"].Value?.ToString() ?? "";
            txtMoTa.Text = r.Cells["MoTa"].Value?.ToString() ?? "";

            nudNguong.Value = int.TryParse(r.Cells["NguongDatPhanTram"].Value?.ToString(), out int _n0)
                              ? Math.Max(1, Math.Min(100, _n0)) : 40;

            try { cboMucCN.SelectedValue = r.Cells["MucDoNangLuc_CuNhan"].Value?.ToString(); } catch { }
            try { cboMucKS.SelectedValue = r.Cells["MucDoNangLuc_KySu"].Value?.ToString(); } catch { }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count == 0) { MessageBox.Show("Chọn dòng CLO cần cập nhật."); return; }
            var r = dgvMain.SelectedRows[0];
            try
            {
                if (LaCNHP && string.IsNullOrWhiteSpace(txtMoTa.Text))
                { MessageBox.Show("Mô tả CLO không được để trống."); return; }

                if (LaBCN && !((int)nudNguong.Value >= 1 && (int)nudNguong.Value <= 100))
                { MessageBox.Show("Ngưỡng đạt phải từ 1–100%."); return; }

                object payload;
                if (LaBCN)
                {
                    payload = new
                    {
                        id = Convert.ToInt32(r.Cells["CLOId"].Value),
                        ma = r.Cells["MaCLO"].Value?.ToString(),
                        mota = r.Cells["MoTa"].Value?.ToString(),
                        muc = LayMucSo(r.Cells["MucNangLuc"].Value?.ToString()),
                        cn = cboMucCN.SelectedValue?.ToString(),
                        ks = cboMucKS.SelectedValue?.ToString(),
                        nguong = (int)nudNguong.Value
                    };
                }
                else if (LaCNHP)
                {
                    payload = new
                    {
                        id = Convert.ToInt32(r.Cells["CLOId"].Value),
                        ma = r.Cells["MaCLO"].Value?.ToString(),
                        mota = txtMoTa.Text.Trim(),
                        muc = LayMucSo(r.Cells["MucNangLuc"].Value?.ToString()),
                        cn = r.Cells["MucDoNangLuc_CuNhan"].Value?.ToString(),
                        ks = r.Cells["MucDoNangLuc_KySu"].Value?.ToString(),
                        nguong = int.TryParse(r.Cells["NguongDatPhanTram"].Value?.ToString(), out int g) ? g : 40
                    };
                }
                else
                {
                    MessageBox.Show("Bạn không có quyền cập nhật CLO."); return;
                }

                ApiClient.GuiVoid(HttpMethod.Put, API_SUA_CLO, payload);

                int idDaSua = Convert.ToInt32(r.Cells["CLOId"].Value);
                _dtCLOAll = null;          // xóa cache để nạp lại (kèm ghép CTDTId)
                LoadData();
                ChonLaiDong(idDaSua);

                MessageBox.Show("Cập nhật CLO thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex) when (ex.Ma != 0)
            { MessageBox.Show(ex.Message, "Lỗi nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Lỗi cập nhật CLO:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ChonLaiDong(int cloId)
        {
            if (!dgvMain.Columns.Contains("CLOId")) return;
            foreach (DataGridViewRow row in dgvMain.Rows)
            {
                if (row.Cells["CLOId"].Value != null && row.Cells["CLOId"].Value != DBNull.Value
                    && Convert.ToInt32(row.Cells["CLOId"].Value) == cloId)
                {
                    row.Selected = true;
                    if (row.Index >= 0) dgvMain.FirstDisplayedScrollingRowIndex = Math.Max(0, row.Index);
                    break;
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaCLO.Text = "";
            txtMoTa.Text = "";
            nudNguong.Value = 40;
            dgvMain.ClearSelection();
        }

        private static int LayMucSo(string s)
        {
            s = (s ?? "").Trim();
            if (s.Length >= 2 && int.TryParse(s.Substring(1), out int lv)) return lv;
            return 2;
        }

        private void LoadMucDoCombos()
        {
            var dt = new DataTable();
            dt.Columns.Add("MaMucDo"); dt.Columns.Add("TenMucDo");
            foreach (var s in new[] { "C1|Nhớ","C2|Hiểu","C3|Vận dụng","C4|Phân tích","C5|Đánh giá","C6|Sáng tạo",
                "P1|Bắt chước","P2|Thao tác","P3|Chính xác","P4|Phối hợp","P5|Thuần thục","P6|thực tế",
                "A1|Tiếp nhận","A2|Đáp ứng","A3|Đánh giá","A4|Tổ chức","A5|Phẩm chất","A6|Thái độ" })
            { var p = s.Split('|'); dt.Rows.Add(p[0], p[1]); }
            cboMucCN.DataSource = dt.Copy(); cboMucCN.DisplayMember = "MaMucDo"; cboMucCN.ValueMember = "MaMucDo";
            cboMucKS.DataSource = dt; cboMucKS.DisplayMember = "MaMucDo"; cboMucKS.ValueMember = "MaMucDo";
        }

        private void btnThem_Click(object sender, EventArgs e) { }
        private void btnXoa_Click(object sender, EventArgs e) { }
    }
}