using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.CTDT
{
    /// <summary>
    /// BCN Khoa / Admin xem TẤT CẢ học phần của 1 CTĐT (do các TBM các bộ môn đã thêm).
    /// Form tạo hoàn toàn bằng code, không cần Designer.
    /// Double-click 1 dòng -> mở frmXemChiTietHocPhan.
    /// </summary>
    public class frmDanhSachHocPhanCTDT : Form
    {
        private const string TAT_CA = "-- Tất cả bộ môn --";

        private readonly int _ctdtId;
        private readonly DataGridView dgv = new DataGridView();
        private readonly ComboBox cboBoMon = new ComboBox();
        private readonly Label lblTong = new Label();
        private DataTable _dt;

        public frmDanhSachHocPhanCTDT(int ctdtId, string maCTDT, string tenCTDT)
        {
            _ctdtId = ctdtId;

            Text = $"Học phần của CTĐT: {maCTDT} - {tenCTDT}";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1200, 650);

            // ---- Thanh lọc phía trên ----
            var pnl = new Panel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(10, 10, 10, 6) };
            var lbl = new Label { Text = "Bộ môn:", AutoSize = true, Location = new Point(10, 15) };
            cboBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBoMon.Location = new Point(70, 11);
            cboBoMon.Width = 340;
            cboBoMon.SelectedIndexChanged += (s, e) => LocTheoBoMon();
            lblTong.AutoSize = true;
            lblTong.Location = new Point(430, 15);
            lblTong.Font = new Font(Font, FontStyle.Bold);
            pnl.Controls.AddRange(new Control[] { lbl, cboBoMon, lblTong });

            // ---- Lưới ----
            dgv.Dock = DockStyle.Fill;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.CellDoubleClick += Dgv_CellDoubleClick;

            Controls.Add(dgv);   // Fill trước
            Controls.Add(pnl);   // Top sau để không đè lưới

            Load += (s, e) => LoadData();
        }

        private void LoadData()
        {
            try
            {
                _dt = ApiClient.LayBang("api/ctdt/" + _ctdtId + "/hocphan" +
                    (AppSession.KhoaId.HasValue ? "?khoaId=" + AppSession.KhoaId.Value : ""));

                dgv.DataSource = _dt.DefaultView;

                string[,] hdr =
                {
                    {"ThuTu","TT"}, {"MaHocPhan","Mã học phần"}, {"MaTuQuan","Mã tự quản"},
                    {"TenMonHoc","Tên học phần"}, {"KhoiKienThuc","Khối kiến thức"}, {"LoaiHP","Loại"},
                    {"SoTinChi","TC"}, {"SoTinChiLyThuyet","TC LT"}, {"SoTinChiThucHanh","TC TH"},
                    {"LaHocPhanCotLoi","Cốt lõi"}, {"BoMon","Bộ môn"}, {"CNHP","Chủ nhiệm HP"}
                };
                for (int i = 0; i < hdr.GetLength(0); i++)
                    if (dgv.Columns.Contains(hdr[i, 0]))
                        dgv.Columns[hdr[i, 0]].HeaderText = hdr[i, 1];

                if (dgv.Columns.Contains("HocPhanId")) dgv.Columns["HocPhanId"].Visible = false;
                foreach (var col in new[] { "ThuTu", "SoTinChi", "SoTinChiLyThuyet", "SoTinChiThucHanh", "LaHocPhanCotLoi" })
                    if (dgv.Columns.Contains(col)) dgv.Columns[col].FillWeight = 35;
                if (dgv.Columns.Contains("TenMonHoc")) dgv.Columns["TenMonHoc"].FillWeight = 160;
                if (dgv.Columns.Contains("BoMon")) dgv.Columns["BoMon"].FillWeight = 130;

                // Combo bộ môn (kèm số môn)
                cboBoMon.Items.Clear();
                cboBoMon.Items.Add(TAT_CA);
                foreach (var g in _dt.AsEnumerable()
                                     .GroupBy(r => r["BoMon"].ToString())
                                     .OrderBy(g => g.Key))
                    cboBoMon.Items.Add(g.Key);
                cboBoMon.SelectedIndex = 0;
                CapNhatTong();
            }
            catch (Exception ex)
            {
                UIHelper.BaoLoi(ex);
            }
        }

        private void LocTheoBoMon()
        {
            if (_dt == null) return;
            string chon = cboBoMon.SelectedItem?.ToString();
            _dt.DefaultView.RowFilter =
                (string.IsNullOrEmpty(chon) || chon == TAT_CA)
                    ? ""
                    : "BoMon = '" + chon.Replace("'", "''") + "'";
            CapNhatTong();
        }

        private void CapNhatTong()
        {
            var view = _dt.DefaultView;
            int tongTC = view.Cast<DataRowView>().Sum(v => Convert.ToInt32(v["SoTinChi"]));
            lblTong.Text = $"{view.Count} học phần — {tongTC} tín chỉ";
        }

        private void Dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !dgv.Columns.Contains("HocPhanId")) return;
            object v = dgv.Rows[e.RowIndex].Cells["HocPhanId"].Value;
            if (v == null || v == DBNull.Value) return;

            using (var f = new frmXemChiTietHocPhan(Convert.ToInt32(v)))
                f.ShowDialog(this);
        }
    }
}