using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Net.Http;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.OBE
{
    public partial class frmDuyetDeCuong : Form
    {
        private int _deCuongId = 0;
        private int _hocPhanId = 0;
        private string _trangThaiHienTai = "";
        private bool _isTBMOwner = false;
        private bool _isBCNorAdmin = false;
        private bool _dangKhoiTao = true;
        private readonly Dictionary<int, string> _cacheCNHP = new Dictionary<int, string>();

        public frmDuyetDeCuong()
        {
            InitializeComponent();

            string vaTro = AppSession.VaiTro;

            if (vaTro == "Admin" || vaTro == "BCNKhoa")
            {
                _isBCNorAdmin = true;
                _isTBMOwner = false;
                btnGuiLenBCN.Visible = false;
                btnTraVeCNHP.Visible = false;
                lblBoMon.Visible = true;
                cboBoMon.Visible = true;
                gbxAction.Text = "Thao tác BCN Khoa";
            }
            else if (vaTro == "TBM")
            {
                _isTBMOwner = true;
                _isBCNorAdmin = false;
                lblBoMon.Visible = false;
                cboBoMon.Visible = false;
                btnGuiLenBCN.Visible = true;
                btnTraVeCNHP.Visible = true;
                gbxAction.Text = "Thao tác TBM";
            }
            else
            {
                this.Close();
                return;
            }

            foreach (var g in new[] { dgvCLO, dgvChuong, dgvPhuongPhap, dgvTaiLieu, dgvDanhGia, dgvLichSu })
                CauHinhLuoiGiongWeb(g);

            gridInfo.CellFormatting += GridInfo_CellFormatting;

            cboTrangThai.Items.Clear();
            if (_isBCNorAdmin)
                cboTrangThai.Items.AddRange(new object[] { "Tất cả", "DuThao", "DaDuyet", "ChoDuyetBCN", "BCNTuChoi", "ChinhThuc" });
            else
                cboTrangThai.Items.AddRange(new object[] { "Tất cả", "DuThao", "ChoDuyet", "DaDuyet", "ChoDuyetBCN", "BCNTuChoi", "ChinhThuc", "TuChoi" });
            cboTrangThai.SelectedIndex = 0;

            LoadBoMonCombo();
            LoadHocKyCombo();
            _dangKhoiTao = false;
            LoadDanhSach();
        }

        private void frmDuyetDeCuong_Load(object sender, EventArgs e)
        {
            try
            {
                int h = splitContainer.Height;
                splitContainer.Panel1MinSize = 120;
                splitContainer.Panel2MinSize = 240;
                splitContainer.SplitterDistance = Math.Max(120, Math.Min(h - 240, (int)(h * 0.28)));
            }
            catch { }
        }

        private void GridInfo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (e.ColumnIndex == 0 || e.ColumnIndex == 2)
            {
                e.CellStyle.BackColor = Color.FromArgb(241, 245, 249);
                e.CellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                e.CellStyle.ForeColor = Color.FromArgb(30, 41, 59);
                e.CellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
            }
            else if (e.RowIndex == 3 && e.ColumnIndex == 1)
            {
                e.CellStyle.BackColor = Color.FromArgb(243, 232, 255);
                e.CellStyle.SelectionBackColor = Color.FromArgb(243, 232, 255);
                e.CellStyle.ForeColor = Color.FromArgb(107, 33, 168);
                e.CellStyle.SelectionForeColor = Color.FromArgb(107, 33, 168);
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
            else
            {
                e.CellStyle.BackColor = Color.White;
                e.CellStyle.SelectionBackColor = Color.FromArgb(232, 242, 254);
                e.CellStyle.ForeColor = Color.FromArgb(15, 23, 42);
                e.CellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            }
        }

        // ====== TIỆN ÍCH LƯỚI GIỐNG WEB ======
        private static void CauHinhLuoiGiongWeb(DataGridView g)
        {
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.RowHeadersVisible = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            g.GridColor = Color.FromArgb(222, 226, 230);
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            g.ColumnHeadersHeight = 30;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            g.DefaultCellStyle.ForeColor = Color.FromArgb(33, 37, 41);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 242, 254);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 37, 41);
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            g.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
        }

        private static void Dat(DataGridView g, string col, string text)
        {
            if (g.Columns.Contains(col)) g.Columns[col].HeaderText = text;
        }

        private static void An(DataGridView g, params string[] cols)
        {
            foreach (var c in cols) if (g.Columns.Contains(c)) g.Columns[c].Visible = false;
        }

        private static void Rong(DataGridView g, params string[] cols)
        {
            if (g == null || g.Columns == null) return;
            foreach (var c in cols)
            {
                if (!g.Columns.Contains(c)) continue;
                var col = g.Columns[c];
                if (col == null) continue;
                col.MinimumWidth = 220;
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private static string G(DataRow r, string col)
        {
            return r != null && r.Table.Columns.Contains(col) && r[col] != DBNull.Value ? r[col].ToString().Trim() : "";
        }

        private static string LayGiaTri(DataRow r, params string[] cols)
        {
            if (r == null || r.Table == null) return "";
            foreach (var col in cols)
            {
                if (string.IsNullOrWhiteSpace(col)) continue;
                if (r.Table.Columns.Contains(col) && r[col] != null && r[col] != DBNull.Value)
                {
                    string val = r[col].ToString().Trim();
                    if (val.Length > 0) return val;
                }
            }
            return "";
        }

        private static string LayGiaTriNhieuNguon(DataRow rChitiet, DataRow rDanhSach, DataRow rHpInfo, params string[] cols)
        {
            string v = LayGiaTri(rChitiet, cols);
            if (!string.IsNullOrWhiteSpace(v)) return v;

            v = LayGiaTri(rHpInfo, cols);
            if (!string.IsNullOrWhiteSpace(v)) return v;

            return LayGiaTri(rDanhSach, cols);
        }

        private static DataTable LayBangAnToan(string url)
        {
            try { return ApiClient.LayBang(url) ?? new DataTable(); }
            catch { return new DataTable(); }
        }

        private static void CapNhatChieuCaoLuoi(DataGridView g, Label lblTrong, string loiTrong)
        {
            bool coDuLieu = g.Rows.Count > 0;
            g.Visible = coDuLieu;
            lblTrong.Visible = !coDuLieu;
            if (!coDuLieu)
            {
                lblTrong.Text = loiTrong;
                g.Height = 32;
                return;
            }

            int tongCao = g.ColumnHeadersHeight + 4;
            foreach (DataGridViewRow row in g.Rows)
            {
                if (row.Visible) tongCao += Math.Max(26, row.Height);
            }
            g.Height = Math.Max(58, Math.Min(360, tongCao));
        }

        private static void BoTriKhungChiTiet(Panel section, Control body, int yStart)
        {
            body.Top = yStart + 6;
            body.Left = 0;
            body.Width = Math.Max(200, section.ClientSize.Width);
            section.Height = body.Bottom + 10;
        }

        private void SapXepCacKhoiChiTiet()
        {
            int w = Math.Max(300, pnlChiTietScroll.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 24);
            int y = 10;

            pnlAlert.SetBounds(12, y, w, pnlAlert.Visible ? Math.Max(42, lblGhiChuTuChoi.Height + 12) : 0);
            lblGhiChuTuChoi.SetBounds(10, 6, Math.Max(100, pnlAlert.Width - 20), Math.Max(26, pnlAlert.Height - 12));
            if (pnlAlert.Visible) y = pnlAlert.Bottom + 8;

            // 1. Thông tin chung
            pnlSec1.SetBounds(12, y, w, 0);
            lblSec1Title.SetBounds(0, 0, w, 28);
            gridInfo.SetBounds(0, 28, w, gridInfo.Height > 0 ? gridInfo.Height : 252);
            pnlSec1.Height = gridInfo.Bottom + 8;
            y = pnlSec1.Bottom + 10;

            // 2. Chuẩn đầu ra CLO + ánh xạ PLO
            pnlSec2.SetBounds(12, y, w, 0);
            lblSec2Title.SetBounds(0, 0, w, 28);
            dgvCLO.SetBounds(0, 28, w, dgvCLO.Height);
            lblCLOTrong.SetBounds(0, 28, w, 34);
            BoTriKhungChiTiet(pnlSec2, dgvCLO.Visible ? (Control)dgvCLO : lblCLOTrong, 28);
            y = pnlSec2.Bottom + 10;

            // 3. Chương học
            pnlSec3.SetBounds(12, y, w, 0);
            lblSec3Title.SetBounds(0, 0, w, 28);
            dgvChuong.SetBounds(0, 28, w, dgvChuong.Height);
            lblChuongTrong.SetBounds(0, 28, w, 34);
            BoTriKhungChiTiet(pnlSec3, dgvChuong.Visible ? (Control)dgvChuong : lblChuongTrong, 28);
            y = pnlSec3.Bottom + 10;

            // 4. Phương pháp dạy & học
            pnlSec4.SetBounds(12, y, w, 0);
            lblSec4Title.SetBounds(0, 0, w, 28);
            dgvPhuongPhap.SetBounds(0, 28, w, dgvPhuongPhap.Height);
            lblPPTrong.SetBounds(0, 28, w, 34);
            BoTriKhungChiTiet(pnlSec4, dgvPhuongPhap.Visible ? (Control)dgvPhuongPhap : lblPPTrong, 28);
            y = pnlSec4.Bottom + 10;

            // 5. Tài liệu học liệu
            pnlSec5.SetBounds(12, y, w, 0);
            lblSec5Title.SetBounds(0, 0, w, 28);
            dgvTaiLieu.SetBounds(0, 28, w, dgvTaiLieu.Height);
            lblTaiLieuTrong.SetBounds(0, 28, w, 34);
            BoTriKhungChiTiet(pnlSec5, dgvTaiLieu.Visible ? (Control)dgvTaiLieu : lblTaiLieuTrong, 28);
            y = pnlSec5.Bottom + 10;

            // 6. Kế hoạch đánh giá
            pnlSec6.SetBounds(12, y, w, 0);
            lblSec6Title.SetBounds(0, 0, w, 28);
            lblDanhGiaNote.SetBounds(0, 28, w, 20);
            dgvDanhGia.SetBounds(0, 48, w, dgvDanhGia.Height);
            lblDanhGiaTrong.SetBounds(0, 48, w, 34);
            BoTriKhungChiTiet(pnlSec6, dgvDanhGia.Visible ? (Control)dgvDanhGia : lblDanhGiaTrong, 48);
            y = pnlSec6.Bottom + 10;

            // 7. Lịch sử duyệt / từ chối
            pnlSec7.SetBounds(12, y, w, 0);
            lblSec7Title.SetBounds(0, 0, w, 28);
            lblLichSuTomTat.SetBounds(0, 28, w, 20);
            dgvLichSu.SetBounds(0, 48, w, dgvLichSu.Height);
            lblLichSuTrong.SetBounds(0, 48, w, 34);
            BoTriKhungChiTiet(pnlSec7, dgvLichSu.Visible ? (Control)dgvLichSu : lblLichSuTrong, 48);
        }

        private DataTable XayDungBangKeHoachDanhGia(int hocPhanId, DataTable dtChuong)
        {
            var dtNhom = LayBangAnToan("api/hocphan/chitiet-nhom" + ApiClient.Q(new { hp = (object)hocPhanId }));
            var dtBai = LayBangAnToan("api/hocphan/chitiet-bai" + ApiClient.Q(new { hp = (object)hocPhanId }));
            var dtTieuChi = LayBangAnToan("api/hocphan/chitiet-tieuchi" + ApiClient.Q(new { hp = (object)hocPhanId }));

            var mapTyLeNhom = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow rn in dtNhom.Rows)
            {
                string tenNhom = G(rn, "TenNhom");
                if (!string.IsNullOrEmpty(tenNhom) && !mapTyLeNhom.ContainsKey(tenNhom))
                    mapTyLeNhom[tenNhom] = G(rn, "TiLePhanTram");
            }

            var mapTieuChiTheoBai = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow rtc in dtTieuChi.Rows)
            {
                string tenBai = G(rtc, "TenBaiKiemTra");
                string tenTc = G(rtc, "TenTieuChi");
                string diemMax = G(rtc, "DiemToiDa");
                string maClo = G(rtc, "MaCLO");
                string moTaTc = !string.IsNullOrEmpty(tenTc)
                    ? (!string.IsNullOrEmpty(diemMax) ? $"{tenTc} ({diemMax}đ)" : tenTc) + (!string.IsNullOrEmpty(maClo) && maClo != "—" ? $" [{maClo}]" : "")
                    : "";

                if (!string.IsNullOrEmpty(tenBai) && !string.IsNullOrEmpty(moTaTc))
                {
                    if (!mapTieuChiTheoBai.TryGetValue(tenBai, out var listTc))
                    {
                        listTc = new List<string>();
                        mapTieuChiTheoBai[tenBai] = listTc;
                    }
                    listTc.Add(moTaTc);
                }
            }

            var result = new DataTable();
            result.Columns.Add("NhomDanhGia", typeof(string));
            result.Columns.Add("TyLeNhom", typeof(string));
            result.Columns.Add("BaiKiemTra", typeof(string));
            result.Columns.Add("LoaiBai", typeof(string));
            result.Columns.Add("ThoiDiem", typeof(string));
            result.Columns.Add("TyLeBai", typeof(string));
            result.Columns.Add("TieuChi", typeof(string));

            if (dtBai.Rows.Count > 0)
            {
                foreach (DataRow rb in dtBai.Rows)
                {
                    string tenNhom = G(rb, "TenNhom");
                    string tenBai = G(rb, "TenBaiKiemTra");
                    string loaiBai = G(rb, "LoaiBaiKiemTra");
                    string tyLeBai = G(rb, "TiLePhanTram");
                    string thoiDiem = G(rb, "ThoiDiem");
                    string tyLeNhom = (!string.IsNullOrEmpty(tenNhom) && mapTyLeNhom.TryGetValue(tenNhom, out var tl)) ? tl : "";

                    string dsTieuChi = "";
                    if (!string.IsNullOrEmpty(tenBai) && mapTieuChiTheoBai.TryGetValue(tenBai, out var listTc))
                        dsTieuChi = string.Join("; ", listTc);

                    result.Rows.Add(
                        string.IsNullOrEmpty(tenNhom) ? "—" : tenNhom,
                        string.IsNullOrEmpty(tyLeNhom) ? "" : tyLeNhom + "%",
                        string.IsNullOrEmpty(tenBai) ? "—" : tenBai,
                        loaiBai,
                        thoiDiem,
                        string.IsNullOrEmpty(tyLeBai) ? "" : tyLeBai + "%",
                        dsTieuChi
                    );
                }
                return result;
            }

            foreach (DataRow rn in dtNhom.Rows)
            {
                string tenNhom = G(rn, "TenNhom");
                string tyLeNhom = G(rn, "TiLePhanTram");
                result.Rows.Add(
                    string.IsNullOrEmpty(tenNhom) ? "—" : tenNhom,
                    string.IsNullOrEmpty(tyLeNhom) ? "" : tyLeNhom + "%",
                    "(Chưa khai báo bài kiểm tra)",
                    "",
                    "",
                    "",
                    ""
                );
            }
            return result;
        }

        private void GanBangThongTinChung(DataRow r, DataRow rDanhSach, DataRow rHpInfo, DataTable dtChuong)
        {
            string maHP = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "MaHocPhan", "MaMonHoc", "MaHP");
            string tenHP = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "TenMonHoc", "TenHocPhan", "TenHP");
            string tenTA = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "TenTiengAnh", "TenMonTiengAnh");

            string donVi = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "DonViPhuTrach", "TenBoMon", "BoMon");
            if (string.IsNullOrWhiteSpace(donVi))
            {
                string khoa = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "TenKhoa");
                string bm = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "TenBoMon");
                donVi = !string.IsNullOrWhiteSpace(khoa) && !string.IsNullOrWhiteSpace(bm)
                    ? $"{khoa} – {bm}"
                    : (!string.IsNullOrWhiteSpace(bm) ? bm : khoa);
            }

            string tc = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "SoTinChi", "TongTinChi");
            string tcLT = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "LT", "SoTinChiLyThuyet", "TinChiLT");
            string tcTH = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "TH", "SoTinChiThucHanh", "TinChiTH");

            string soTinChiText = "";
            if (!string.IsNullOrWhiteSpace(tc) || !string.IsNullOrWhiteSpace(tcLT) || !string.IsNullOrWhiteSpace(tcTH))
            {
                string ltShow = !string.IsNullOrWhiteSpace(tcLT) ? tcLT : "0";
                string thShow = !string.IsNullOrWhiteSpace(tcTH) ? tcTH : "0";
                soTinChiText = !string.IsNullOrWhiteSpace(tc)
                    ? $"{tc} TC = ({ltShow} LT, {thShow} TH)"
                    : $"({ltShow} LT, {thShow} TH)";
            }

            string tLT = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "SoTietLyThuyet", "SoTietLT", "TietLT");
            string tTH = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "SoTietTH", "SoTietThucHanh", "TietTH");
            string tTuHoc = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "SoGioTuHoc", "GioTuHoc", "SoTietTuHoc");

            if (string.IsNullOrWhiteSpace(tLT) && int.TryParse(tcLT, out int nTcLT))
                tLT = (nTcLT * 15).ToString();
            if (string.IsNullOrWhiteSpace(tTH) && int.TryParse(tcTH, out int nTcTH))
                tTH = (nTcTH * 30).ToString();

            if (string.IsNullOrWhiteSpace(tTuHoc) && dtChuong != null && dtChuong.Rows.Count > 0)
            {
                int tongTuHoc = 0;
                bool coCotTuHoc = false;
                foreach (DataRow rc in dtChuong.Rows)
                {
                    if (rc.Table.Columns.Contains("SoGioTuHoc") && int.TryParse(G(rc, "SoGioTuHoc"), out int gh))
                    {
                        tongTuHoc += gh;
                        coCotTuHoc = true;
                    }
                }
                if (coCotTuHoc) tTuHoc = tongTuHoc.ToString();
            }

            if (string.IsNullOrWhiteSpace(tTuHoc) && int.TryParse(tLT, out int nLT) && int.TryParse(tTH, out int nTH))
                tTuHoc = ((nLT * 2) + (nTH / 2)).ToString();

            var partsTiet = new List<string>();
            if (!string.IsNullOrWhiteSpace(tLT)) partsTiet.Add($"LT: {tLT}");
            if (!string.IsNullOrWhiteSpace(tTH)) partsTiet.Add($"TH: {tTH}");
            if (!string.IsNullOrWhiteSpace(tTuHoc)) partsTiet.Add($"Tự học: {tTuHoc}");
            string soTietText = string.Join("  |  ", partsTiet);

            string nguoiLap = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "TenNguoiLap", "NguoiLap", "TenCNHP");
            if (string.IsNullOrWhiteSpace(nguoiLap)) nguoiLap = TenCNHPHienTai(_hocPhanId);

            string nguoiDuyet = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "TenNguoiDuyet", "NguoiDuyet");
            string nguoiLapDuyet = $"{(!string.IsNullOrWhiteSpace(nguoiLap) ? nguoiLap : "-")} / {(!string.IsNullOrWhiteSpace(nguoiDuyet) ? nguoiDuyet : "-")}";

            string tienQuyet = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "HocPhanTienQuyet", "TienQuyet", "DanhSachTienQuyet");
            string hocTruoc = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "HocPhanHocTruoc", "HocTruoc", "DanhSachHocTruoc");
            string songHanh = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "HocPhanSongHanh", "SongHanh", "DanhSachSongHanh");
            string rangBuoc = $"{(!string.IsNullOrWhiteSpace(tienQuyet) ? tienQuyet : "-")} / {(!string.IsNullOrWhiteSpace(hocTruoc) ? hocTruoc : "-")} / {(!string.IsNullOrWhiteSpace(songHanh) ? songHanh : "-")}";

            string ngayDuyet = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "NgayDuyet", "NgayPheDuyet");
            if (DateTime.TryParse(ngayDuyet, out DateTime dtNgay))
                ngayDuyet = dtNgay.ToString("dd/MM/yyyy HH:mm");

            gridInfo.RowCount = 8;
            gridInfo[0, 0].Value = "Mã học phần"; gridInfo[1, 0].Value = maHP; gridInfo[2, 0].Value = "Tên môn học"; gridInfo[3, 0].Value = tenHP;
            gridInfo[0, 1].Value = "Tên tiếng Anh"; gridInfo[1, 1].Value = tenTA; gridInfo[2, 1].Value = "Số tín chỉ"; gridInfo[3, 1].Value = soTinChiText;
            gridInfo[0, 2].Value = "Số tiết / giờ"; gridInfo[1, 2].Value = soTietText; gridInfo[2, 2].Value = "Đơn vị phụ trách"; gridInfo[3, 2].Value = donVi;
            gridInfo[0, 3].Value = "Trạng thái"; gridInfo[1, 3].Value = _trangThaiHienTai; gridInfo[2, 3].Value = "Lần phê duyệt"; gridInfo[3, 3].Value = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "LanPheDuyet", "SoLanDuyet");
            gridInfo[0, 4].Value = "Mô tả học phần"; gridInfo[1, 4].Value = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "MoTaHocPhan", "MoTa"); gridInfo[2, 4].Value = "Ngày duyệt"; gridInfo[3, 4].Value = ngayDuyet;
            gridInfo[0, 5].Value = "Tiên quyết / Học trước / Song hành"; gridInfo[1, 5].Value = rangBuoc; gridInfo[2, 5].Value = "Người lập / Người duyệt"; gridInfo[3, 5].Value = nguoiLapDuyet;
            gridInfo[0, 6].Value = "Người lập (CNHP)"; gridInfo[1, 6].Value = nguoiLap; gridInfo[2, 6].Value = "Người duyệt"; gridInfo[3, 6].Value = nguoiDuyet;
            gridInfo[0, 7].Value = "Ghi chú / Lý do"; gridInfo[1, 7].Value = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "GhiChuTuChoi", "LyDoTuChoi"); gridInfo[2, 7].Value = "Học kỳ áp dụng"; gridInfo[3, 7].Value = cboApDungHK.Text;

            int tongCao = 0;
            for (int row = 0; row < gridInfo.RowCount; row++)
            {
                gridInfo.Rows[row].MinimumHeight = 28;
                gridInfo.Rows[row].Height = Math.Max(28, gridInfo.Rows[row].GetPreferredHeight(row, DataGridViewAutoSizeRowMode.AllCells, true));
                tongCao += gridInfo.Rows[row].Height;
            }
            gridInfo.Height = tongCao + 4;
        }

        // ====== LOAD COMBOBOX BỘ MÔN ======
        private void LoadBoMonCombo()
        {
            if (!_isBCNorAdmin) return;
            try
            {
                var dt = ApiClient.LayBang("api/decuong/combo-bomon" + ApiClient.Q(new { khoaId = AppSession.KhoaId }));
                UIHelper.FillCombo(cboBoMon, dt, "TenHienThi", "BoMonId");
                if (cboBoMon.Items.Count > 0) cboBoMon.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load bộ môn: " + ex.Message);
            }
        }

        private void cboBoMon_SelectedIndexChanged(object sender, EventArgs e) { if (!_dangKhoiTao) LoadDanhSach(); }

        private void LoadHocKyCombo()
        {
            UIHelper.FillCombo(cboApDungHK, LayBangAnToan("api/decuong/combo-hocky"), "Ten", "HocKyId");
        }

        // ====== LOAD DANH SÁCH ======
        private void LoadDanhSach()
        {
            string tt = cboTrangThai.Text == "Tất cả" ? "" : cboTrangThai.Text;

            object boMonIdParam = DBNull.Value;
            if (_isBCNorAdmin)
            {
                object val = UIHelper.LayGiaTriCombo(cboBoMon);
                if (val != null && Convert.ToInt32(val) > 0) boMonIdParam = val;
            }

            var dt = LayBangAnToan("api/decuong/danhsach" + ApiClient.Q(new
            {
                TrangThai = (object)(string.IsNullOrEmpty(tt) ? (object)null : tt),
                BoMonId = boMonIdParam
            }));
            dgvDanhSach.DataSource = dt;

            An(dgvDanhSach, "DeCuongId", "CNHPLap", "NguoiDuyet", "LyDoTuChoi");
            Dat(dgvDanhSach, "MaHocPhan", "Mã môn");
            Dat(dgvDanhSach, "TenMonHoc", "Tên môn");
            Dat(dgvDanhSach, "TenBoMon", "Bộ môn");
            Dat(dgvDanhSach, "TrangThai", "Trạng thái");
            Dat(dgvDanhSach, "LanPheDuyet", "Lần duyệt");
            Dat(dgvDanhSach, "TenNguoiLap", "CNHP lập");
            Dat(dgvDanhSach, "TenNguoiDuyet", "Người duyệt (TBM)");
            Dat(dgvDanhSach, "NgayDuyet", "Ngày duyệt");
            Dat(dgvDanhSach, "GhiChuTuChoi", "Lý do từ chối");
            Dat(dgvDanhSach, "SoLanGui", "Gửi");
            Dat(dgvDanhSach, "SoLanTuChoi", "Từ chối");
            Dat(dgvDanhSach, "SoLanDuyet", "Duyệt");
            Dat(dgvDanhSach, "SoLanMoLai", "Mở lại");
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e) { if (!_dangKhoiTao) LoadDanhSach(); }

        // ====== TÔ MÀU GRID ======
        private void dgvDanhSach_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string cot = dgvDanhSach.Columns[e.ColumnIndex].Name;
            if (cot == "TrangThai")
            {
                var v = e.Value?.ToString() ?? "";
                if (v == "ChoDuyet") { e.CellStyle.BackColor = Color.FromArgb(255, 249, 196); e.CellStyle.ForeColor = Color.DarkOrange; e.CellStyle.Font = new Font(dgvDanhSach.Font, FontStyle.Bold); }
                else if (v == "DaDuyet") { e.CellStyle.BackColor = Color.FromArgb(200, 230, 255); e.CellStyle.ForeColor = Color.DarkBlue; e.CellStyle.Font = new Font(dgvDanhSach.Font, FontStyle.Bold); }
                else if (v == "ChoDuyetBCN") { e.CellStyle.BackColor = Color.FromArgb(230, 200, 255); e.CellStyle.ForeColor = Color.Purple; e.CellStyle.Font = new Font(dgvDanhSach.Font, FontStyle.Bold); }
                else if (v == "BCNTuChoi") { e.CellStyle.BackColor = Color.FromArgb(255, 180, 180); e.CellStyle.ForeColor = Color.DarkRed; e.CellStyle.Font = new Font(dgvDanhSach.Font, FontStyle.Bold); }
                else if (v == "ChinhThuc") { e.CellStyle.BackColor = Color.FromArgb(180, 230, 180); e.CellStyle.ForeColor = Color.DarkGreen; e.CellStyle.Font = new Font(dgvDanhSach.Font, FontStyle.Bold); }
                else if (v == "TuChoi") { e.CellStyle.BackColor = Color.FromArgb(255, 205, 205); e.CellStyle.ForeColor = Color.DarkRed; e.CellStyle.Font = new Font(dgvDanhSach.Font, FontStyle.Bold); }
                else if (v == "DuThao") { e.CellStyle.BackColor = Color.FromArgb(224, 224, 224); e.CellStyle.ForeColor = Color.Gray; }
            }
            else if (cot == "SoLanTuChoi")
            {
                if (int.TryParse(e.Value?.ToString(), out int n) && n > 0)
                {
                    e.CellStyle.BackColor = Color.FromArgb(255, 230, 230);
                    e.CellStyle.ForeColor = Color.DarkRed;
                    e.CellStyle.Font = new Font(dgvDanhSach.Font, FontStyle.Bold);
                }
            }
            else if (cot == "SoLanDuyet")
            {
                if (int.TryParse(e.Value?.ToString(), out int n) && n > 0)
                {
                    e.CellStyle.BackColor = Color.FromArgb(220, 245, 220);
                    e.CellStyle.ForeColor = Color.DarkGreen;
                    e.CellStyle.Font = new Font(dgvDanhSach.Font, FontStyle.Bold);
                }
            }
        }

        private void dgvDanhSach_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDanhSach.SelectedRows.Count == 0) { _deCuongId = 0; CapNhatTrangThaiNutBam(""); return; }
            _deCuongId = Convert.ToInt32(dgvDanhSach.SelectedRows[0].Cells["DeCuongId"].Value);
            LoadChiTiet();
        }

        private string TenCNHPHienTai(int hocPhanId)
        {
            string ten;
            if (_cacheCNHP.TryGetValue(hocPhanId, out ten)) return ten;
            ten = "";
            try
            {
                var dt = ApiClient.LayBang("api/phancong/cnhp/hienhanh" + ApiClient.Q(new { hpId = (object)hocPhanId }));
                if (dt.Rows.Count > 0) ten = G(dt.Rows[0], "TenCNHP");
            }
            catch { }
            _cacheCNHP[hocPhanId] = ten;
            return ten;
        }

        // ====== LOAD CHI TIẾT ======
        private void LoadChiTiet()
        {
            if (_deCuongId == 0) return;
            var info = LayBangAnToan("api/decuong/chitiet" + ApiClient.Q(new { dc = (object)_deCuongId }));
            if (info.Rows.Count == 0) return;
            var r = info.Rows[0];
            _hocPhanId = Convert.ToInt32(r["HocPhanId"]);
            _trangThaiHienTai = G(r, "TrangThai");
            txtTenMonAn.Text = G(r, "TenMonHoc");

            DataRow rDanhSach = null;
            if (dgvDanhSach.SelectedRows.Count > 0)
                rDanhSach = (dgvDanhSach.SelectedRows[0].DataBoundItem as DataRowView)?.Row;

            DataRow rHpInfo = null;
            var dtHpInfo = LayBangAnToan("api/hocphan/chitiet-thongtin" + ApiClient.Q(new { hp = (object)_hocPhanId }));
            if (dtHpInfo.Rows.Count > 0)
                rHpInfo = dtHpInfo.Rows[0];

            var dtChuong = LayBangAnToan("api/decuong/chuong" + ApiClient.Q(new { dc = (object)_deCuongId }));

            string nguoiLap = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "TenNguoiLap", "NguoiLap", "TenCNHP");
            if (string.IsNullOrWhiteSpace(nguoiLap)) nguoiLap = TenCNHPHienTai(_hocPhanId);
            if (!string.IsNullOrWhiteSpace(nguoiLap) && dgvDanhSach.Columns.Contains("TenNguoiLap") && dgvDanhSach.SelectedRows.Count > 0)
            {
                try
                {
                    var cell = dgvDanhSach.SelectedRows[0].Cells["TenNguoiLap"];
                    if (cell.Value == null || cell.Value == DBNull.Value || string.IsNullOrWhiteSpace(cell.Value.ToString()))
                        cell.Value = nguoiLap;
                }
                catch { }
            }

            GanBangThongTinChung(r, rDanhSach, rHpInfo, dtChuong);
            CapNhatTrangThaiNutBam(_trangThaiHienTai);

            string lyDoHienTai = LayGiaTriNhieuNguon(r, rDanhSach, rHpInfo, "GhiChuTuChoi", "LyDoTuChoi");
            var dtTuChoiCu = LayBangAnToan("api/decuong/tuchoi-gannhat" + ApiClient.Q(new { dc = (object)_deCuongId }));

            if (_trangThaiHienTai == "TuChoi")
            {
                pnlAlert.Visible = true;
                pnlAlert.BackColor = Color.FromArgb(255, 235, 235);
                lblGhiChuTuChoi.ForeColor = Color.DarkRed;
                lblGhiChuTuChoi.Text = "ĐỀ CƯƠNG ĐANG BỊ TBM TỪ CHỐI. Lý do: " + (!string.IsNullOrWhiteSpace(lyDoHienTai) ? lyDoHienTai : "(không rõ)");
            }
            else if (_trangThaiHienTai == "BCNTuChoi")
            {
                pnlAlert.Visible = true;
                pnlAlert.BackColor = Color.FromArgb(255, 200, 200);
                lblGhiChuTuChoi.ForeColor = Color.DarkRed;
                lblGhiChuTuChoi.Text = "BCN KHOA ĐÃ TỪ CHỐI! Lý do: " + (!string.IsNullOrWhiteSpace(lyDoHienTai) ? lyDoHienTai : "(không rõ)") + " — Bấm [Trả về CNHP] để gửi lại.";
            }
            else if (_trangThaiHienTai == "ChoDuyetBCN")
            {
                pnlAlert.Visible = true;
                pnlAlert.BackColor = Color.FromArgb(230, 200, 255);
                lblGhiChuTuChoi.ForeColor = Color.Purple;
                lblGhiChuTuChoi.Text = "ĐANG CHỜ BCN KHOA DUYỆT LẦN CUỐI.";
            }
            else if (_trangThaiHienTai == "ChinhThuc")
            {
                pnlAlert.Visible = true;
                pnlAlert.BackColor = Color.FromArgb(200, 255, 200);
                lblGhiChuTuChoi.ForeColor = Color.DarkGreen;
                lblGhiChuTuChoi.Text = "CHÍNH THỨC ÁP DỤNG.";
            }
            else if (_trangThaiHienTai == "DaDuyet")
            {
                pnlAlert.Visible = true;
                pnlAlert.BackColor = Color.FromArgb(200, 230, 255);
                lblGhiChuTuChoi.ForeColor = Color.DarkBlue;
                lblGhiChuTuChoi.Text = "TBM ĐÃ DUYỆT. Bấm [Gửi lên BCN Khoa] để hoàn tất.";
            }
            else if ((_trangThaiHienTai == "DuThao" || _trangThaiHienTai == "ChoDuyet") && dtTuChoiCu.Rows.Count > 0)
            {
                var rc = dtTuChoiCu.Rows[0];
                pnlAlert.Visible = true;
                pnlAlert.BackColor = Color.FromArgb(255, 248, 220);
                lblGhiChuTuChoi.ForeColor = Color.DarkOrange;
                lblGhiChuTuChoi.Text = "LẦN TRƯỚC BỊ TỪ CHỐI (" + Convert.ToDateTime(rc["NgayThucHien"]).ToString("dd/MM/yyyy") + ") vì: " + rc["GhiChu"];
            }
            else
            {
                pnlAlert.Visible = false;
                lblGhiChuTuChoi.Text = "";
            }

            // 2. CLO + ánh xạ PLO
            dgvCLO.DataSource = LayBangAnToan("api/decuong/clo" + ApiClient.Q(new { hp = (object)_hocPhanId }));
            An(dgvCLO, "CLOId", "MucTieuId", "MaMucTieu", "TenMucTieu");
            Dat(dgvCLO, "MaCLO", "Mã CLO"); Dat(dgvCLO, "MoTa", "Mô tả");
            Dat(dgvCLO, "MDNL_CN", "MDNL CN"); Dat(dgvCLO, "MDNL_KS", "MDNL KS"); Dat(dgvCLO, "MucNangLuc", "Mức NL");
            Dat(dgvCLO, "NguongDatPhanTram", "Ngưỡng");
            Dat(dgvCLO, "AnhXaPLO", "Ánh xạ PLO"); Dat(dgvCLO, "DanhSachMaPLO", "Ánh xạ PLO"); Dat(dgvCLO, "DanhSachPLO", "Ánh xạ PLO");
            Rong(dgvCLO, "MoTa");
            CapNhatChieuCaoLuoi(dgvCLO, lblCLOTrong, "Chưa có dữ liệu CLO.");

            // 3. Chương học
            dgvChuong.DataSource = dtChuong;
            An(dgvChuong, "ChuongId", "DeCuongId");
            Dat(dgvChuong, "ThuTu", "TT"); Dat(dgvChuong, "TenChuong", "Tên chương");
            Dat(dgvChuong, "SoTietLyThuyet", "Tiết LT"); Dat(dgvChuong, "SoTietTH", "Tiết TH");
            Dat(dgvChuong, "SoGioTuHoc", "Tự học"); Dat(dgvChuong, "CLODapUng", "CLO đáp ứng");
            Dat(dgvChuong, "NoiDungChiTiet", "Nội dung chi tiết");
            Rong(dgvChuong, "TenChuong", "NoiDungChiTiet");
            CapNhatChieuCaoLuoi(dgvChuong, lblChuongTrong, "Chưa có chương học.");

            // 4. Phương pháp dạy & học
            dgvPhuongPhap.DataSource = LayBangAnToan("api/decuong/phuongphap" + ApiClient.Q(new { dc = (object)_deCuongId }));
            An(dgvPhuongPhap, "PhuongPhapId", "DeCuongId");
            Dat(dgvPhuongPhap, "TenPhuongPhap", "Phương pháp"); Dat(dgvPhuongPhap, "TenCachHoc", "Cách học");
            Dat(dgvPhuongPhap, "CloKienThuc", "CLO kiến thức"); Dat(dgvPhuongPhap, "CloKyNangCaNhan", "CLO cá nhân");
            Dat(dgvPhuongPhap, "CloNhom", "CLO nhóm"); Dat(dgvPhuongPhap, "CloTuChu", "CLO tự chủ");
            Rong(dgvPhuongPhap, "TenCachHoc");
            CapNhatChieuCaoLuoi(dgvPhuongPhap, lblPPTrong, "Chưa có phương pháp dạy & học.");

            // 5. Tài liệu học liệu
            dgvTaiLieu.DataSource = LayBangAnToan("api/decuong/tailieu" + ApiClient.Q(new { dc = (object)_deCuongId }));
            An(dgvTaiLieu, "TaiLieuId", "DeCuongId");
            Dat(dgvTaiLieu, "ThuTu", "TT"); Dat(dgvTaiLieu, "TenTaiLieu", "Tên tài liệu"); Dat(dgvTaiLieu, "LoaiTaiLieu", "Loại");
            Rong(dgvTaiLieu, "TenTaiLieu");
            CapNhatChieuCaoLuoi(dgvTaiLieu, lblTaiLieuTrong, "Chưa có tài liệu học liệu.");

            // 6. Kế hoạch đánh giá (từ chitiet-nhom, chitiet-bai, chitiet-tieuchi)
            var dtDanhGia = XayDungBangKeHoachDanhGia(_hocPhanId, dtChuong);
            dgvDanhGia.DataSource = dtDanhGia;
            Dat(dgvDanhGia, "NhomDanhGia", "Nhóm đánh giá");
            Dat(dgvDanhGia, "TyLeNhom", "Tỷ lệ nhóm");
            Dat(dgvDanhGia, "BaiKiemTra", "Bài kiểm tra");
            Dat(dgvDanhGia, "LoaiBai", "Loại bài");
            Dat(dgvDanhGia, "ThoiDiem", "Thời điểm");
            Dat(dgvDanhGia, "TyLeBai", "Tỷ lệ bài");
            Dat(dgvDanhGia, "TieuChi", "Tiêu chí đánh giá");
            Rong(dgvDanhGia, "BaiKiemTra", "TieuChi");
            CapNhatChieuCaoLuoi(dgvDanhGia, lblDanhGiaTrong, "Chưa có kế hoạch đánh giá.");

            // 7. Lịch sử duyệt / từ chối
            var dtLichSu = LayBangAnToan("api/decuong/lichsu" + ApiClient.Q(new { dc = (object)_deCuongId }));
            dgvLichSu.DataSource = dtLichSu;
            An(dgvLichSu, "LichSuId");
            Dat(dgvLichSu, "HanhDong", "Hành động");
            Dat(dgvLichSu, "GhiChu", "Ghi chú");
            Dat(dgvLichSu, "NgayThucHien", "Ngày thực hiện");
            Dat(dgvLichSu, "NguoiThucHien", "Người thực hiện");

            // Thu nhỏ cột ghi chú, dành không gian cho ngày và người thực hiện
            if (dgvLichSu.Columns.Contains("GhiChu"))
            {
                dgvLichSu.Columns["GhiChu"].MinimumWidth = 120;
                dgvLichSu.Columns["GhiChu"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            if (dgvLichSu.Columns.Contains("NgayThucHien"))
            {
                dgvLichSu.Columns["NgayThucHien"].MinimumWidth = 145;
                dgvLichSu.Columns["NgayThucHien"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }

            if (dgvLichSu.Columns.Contains("NguoiThucHien"))
            {
                dgvLichSu.Columns["NguoiThucHien"].MinimumWidth = 140;
                dgvLichSu.Columns["NguoiThucHien"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }

            if (dgvLichSu.Columns.Contains("HanhDong"))
            {
                dgvLichSu.Columns["HanhDong"].MinimumWidth = 100;
                dgvLichSu.Columns["HanhDong"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }

            CapNhatChieuCaoLuoi(dgvLichSu, lblLichSuTrong, "Chưa có lịch sử.");

            int lanGui = 0, lanTuChoi = 0, lanDuyet = 0, lanMoLai = 0, lanGuiBCN = 0, lanBCNDuyet = 0, lanBCNTuChoi = 0;
            foreach (DataRow rr in dtLichSu.Rows)
            {
                switch (rr["HanhDong"].ToString())
                {
                    case "Gui": case "GuiDuyet": lanGui++; break;
                    case "TuChoi": lanTuChoi++; break;
                    case "Duyet": lanDuyet++; break;
                    case "MoLai": lanMoLai++; break;
                    case "GuiBCN": lanGuiBCN++; break;
                    case "BCNDuyet": lanBCNDuyet++; break;
                    case "BCNTuChoi": lanBCNTuChoi++; break;
                }
            }
            lblLichSuTomTat.Text = $"Tổng kết: Lần thứ {G(r, "LanPheDuyet")}  |  Gửi: {lanGui} | Từ chối: {lanTuChoi} | Duyệt: {lanDuyet} | Gửi BCN: {lanGuiBCN} | BCN từ chối: {lanBCNTuChoi} | BCN duyệt: {lanBCNDuyet} | Mở lại: {lanMoLai}";

            SapXepCacKhoiChiTiet();
        }

        // ====== CẬP NHẬT NÚT BẤM ======
        private void CapNhatTrangThaiNutBam(string trangThai)
        {
            btnDuyet.Enabled = btnTuChoi.Enabled = false;
            btnGuiLenBCN.Enabled = btnTraVeCNHP.Enabled = false;
            txtGhiChu.Enabled = txtLyDo.Enabled = cboApDungHK.Enabled = false;

            if (_isTBMOwner)
            {
                if (trangThai == "ChoDuyet")
                {
                    btnDuyet.Enabled = btnTuChoi.Enabled = true;
                    txtGhiChu.Enabled = txtLyDo.Enabled = cboApDungHK.Enabled = true;
                }
                else if (trangThai == "DaDuyet")
                {
                    btnGuiLenBCN.Enabled = true;
                    txtGhiChu.Enabled = true;
                }
                else if (trangThai == "BCNTuChoi" || trangThai == "TuChoi")
                {
                    btnTraVeCNHP.Enabled = true;
                    txtGhiChu.Enabled = true;
                }
            }
            else if (_isBCNorAdmin)
            {
                if (trangThai == "ChoDuyetBCN" || trangThai == "ChoDuyet")
                {
                    btnDuyet.Enabled = btnTuChoi.Enabled = true;
                    txtGhiChu.Enabled = txtLyDo.Enabled = true;
                }
            }
        }

        private void dgvLichSu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvLichSu.Rows.Count) return;
            if (!dgvLichSu.Columns.Contains("HanhDong")) return;
            var hd = dgvLichSu.Rows[e.RowIndex].Cells["HanhDong"].Value?.ToString();
            if (hd == "TuChoi" || hd == "BCNTuChoi")
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 205, 205);
                e.CellStyle.ForeColor = Color.DarkRed;
                e.CellStyle.Font = new Font(dgvLichSu.Font, FontStyle.Bold);
            }
            else if (hd == "Duyet" || hd == "BCNDuyet")
            {
                e.CellStyle.BackColor = Color.FromArgb(200, 230, 201);
                e.CellStyle.ForeColor = Color.DarkGreen;
                e.CellStyle.Font = new Font(dgvLichSu.Font, FontStyle.Bold);
            }
            else if (hd == "Gui" || hd == "GuiDuyet" || hd == "MoLai" || hd == "GuiBCN")
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 249, 196);
                e.CellStyle.ForeColor = Color.DarkOrange;
            }
        }

        // ====== NÚT DUYỆT ======
        private void btnDuyet_Click(object sender, EventArgs e)
        {
            if (_deCuongId == 0) { MessageBox.Show("Chọn đề cương cần duyệt."); return; }

            try
            {
                if (_isTBMOwner)
                {
                    if (_trangThaiHienTai != "ChoDuyet")
                    { MessageBox.Show("TBM chỉ duyệt khi trạng thái = ChoDuyet."); return; }

                    if (MessageBox.Show(
                        $"DUYỆT đề cương môn:\n{txtTenMonAn.Text}\n\nSau khi duyệt, hãy bấm [GỬI LÊN BCN KHOA].",
                        "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;

                    ApiClient.GuiBang(HttpMethod.Post, "api/decuong/tbm-duyet", new
                    {
                        DeCuongId = (object)_deCuongId,
                        GhiChu = (object)(string.IsNullOrWhiteSpace(txtGhiChu.Text) ? (object)null : txtGhiChu.Text.Trim())
                    });

                    _trangThaiHienTai = "DaDuyet";
                    CapNhatTrangThaiNutBam("DaDuyet");

                    MessageBox.Show("Đã DUYỆT \nHãy bấm [GỬI LÊN BCN KHOA] để chuyển tiếp.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (_isBCNorAdmin)
                {
                    if (_trangThaiHienTai != "ChoDuyetBCN" && _trangThaiHienTai != "ChoDuyet")
                    { MessageBox.Show("BCN chỉ duyệt khi TBM đã gửi lên (ChoDuyetBCN)."); return; }

                    if (MessageBox.Show(
                        $"PHÊ DUYỆT CHÍNH THỨC đề cương:\n{txtTenMonAn.Text}?\n\nCNHP và GV sẽ nhận thông báo.",
                        "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;

                    ApiClient.GuiBang(HttpMethod.Post, "api/decuong/bcn-duyet", new
                    {
                        DeCuongId = (object)_deCuongId,
                        GhiChu = (object)(string.IsNullOrWhiteSpace(txtGhiChu.Text) ? (object)null : txtGhiChu.Text.Trim())
                    });

                    MessageBox.Show("Đã PHÊ DUYỆT CHÍNH THỨC.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadDanhSach();
                LoadChiTiet();
            }
            catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ====== NÚT TỪ CHỐI ======
        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            if (_deCuongId == 0) { MessageBox.Show("Chọn đề cương."); return; }
            if (string.IsNullOrWhiteSpace(txtLyDo.Text))
            { MessageBox.Show("Nhập lý do từ chối!"); txtLyDo.Focus(); return; }

            try
            {
                if (_isTBMOwner)
                {
                    if (_trangThaiHienTai != "ChoDuyet")
                    { MessageBox.Show("TBM chỉ từ chối khi trạng thái = ChoDuyet."); return; }

                    if (MessageBox.Show(
                        $"TỪ CHỐI đề cương:\n{txtTenMonAn.Text}\nLý do: {txtLyDo.Text}\n\nSau đó bấm [TRẢ VỀ CNHP].",
                        "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                        return;

                    ApiClient.GuiBang(HttpMethod.Post, "api/decuong/tbm-tuchoi", new { DeCuongId = (object)_deCuongId, LyDo = (object)txtLyDo.Text.Trim() });

                    _trangThaiHienTai = "TuChoi";
                    CapNhatTrangThaiNutBam("TuChoi");

                    MessageBox.Show("Đã TỪ CHỐI \nBấm [TRẢ VỀ CNHP] để CNHP nhận lại và sửa.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (_isBCNorAdmin)
                {
                    if (_trangThaiHienTai != "ChoDuyetBCN")
                    { MessageBox.Show("BCN chỉ từ chối khi trạng thái = ChoDuyetBCN."); return; }

                    if (MessageBox.Show(
                        $"TỪ CHỐI đề cương:\n{txtTenMonAn.Text}\nLý do: {txtLyDo.Text}\n\nĐề cương sẽ quay về TBM.",
                        "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                        return;

                    ApiClient.GuiBang(HttpMethod.Post, "api/decuong/bcn-tuchoi", new { DeCuongId = (object)_deCuongId, LyDo = (object)txtLyDo.Text.Trim() });

                    MessageBox.Show("Đã TỪ CHỐI (Bước BCN).\nĐề cương đã quay về TBM.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadDanhSach();
                LoadChiTiet();
            }
            catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ====== NÚT GỬI LÊN BCN ======
        private void btnGuiLenBCN_Click(object sender, EventArgs e)
        {
            if (_deCuongId == 0 || !_isTBMOwner) return;
            if (_trangThaiHienTai != "DaDuyet")
            { MessageBox.Show("Chỉ gửi lên BCN khi TBM đã duyệt (trạng thái = DaDuyet)."); return; }

            if (MessageBox.Show(
                $"GỬI đề cương:\n{txtTenMonAn.Text}\nlên BCN Khoa duyệt lần cuối?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                ApiClient.GuiBang(HttpMethod.Post, "api/decuong/tbm-gui-bcn", new
                {
                    DeCuongId = (object)_deCuongId,
                    GhiChu = (object)(string.IsNullOrWhiteSpace(txtGhiChu.Text) ? (object)null : txtGhiChu.Text.Trim())
                });

                MessageBox.Show("Đã gửi lên BCN Khoa ",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSach();
                LoadChiTiet();
            }
            catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ====== NÚT TRẢ VỀ CNHP ======
        private void btnTraVeCNHP_Click(object sender, EventArgs e)
        {
            if (_deCuongId == 0 || !_isTBMOwner) return;
            if (_trangThaiHienTai != "BCNTuChoi" && _trangThaiHienTai != "TuChoi")
            {
                MessageBox.Show("Chỉ trả về CNHP khi đề cương đã bị từ chối (BCN hoặc TBM).");
                return;
            }

            if (MessageBox.Show(
                $"TRẢ VỀ CNHP đề cương:\n{txtTenMonAn.Text}\nđể sửa lại?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                ApiClient.GuiBang(HttpMethod.Post, "api/decuong/tbm-guive-cnhp", new
                {
                    DeCuongId = (object)_deCuongId,
                    GhiChu = (object)(string.IsNullOrWhiteSpace(txtGhiChu.Text) ? (object)null : txtGhiChu.Text.Trim())
                });

                MessageBox.Show("Đã trả về CNHP ",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSach();
                LoadChiTiet();
            }
            catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtGhiChu.Text = ""; txtLyDo.Text = "";
            dgvDanhSach.ClearSelection();
            _deCuongId = 0;
            CapNhatTrangThaiNutBam("");
        }
    }
}