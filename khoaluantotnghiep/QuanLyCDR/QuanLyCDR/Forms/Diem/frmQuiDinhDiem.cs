
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Net.Http;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.Diem
{
    public partial class frmQuiDinhDiem : Form
    {
        public frmQuiDinhDiem()
        {
            InitializeComponent();
            CauHinhLuoi(dgvBangDiem);
            CauHinhLuoi(dgvLichSu);

            btnGVGui.Enabled = AppSession.VaiTro == "GiangVien" || AppSession.VaiTro == "CNHP" || AppSession.VaiTro == "Admin";
            btnTBMKy.Enabled = AppSession.VaiTro == "TBM" || AppSession.VaiTro == "Admin";
            btnBCNCongBo.Enabled = AppSession.VaiTro == "BCNKhoa" || AppSession.VaiTro == "Admin";
            btnTuChoi.Enabled = btnTBMKy.Enabled || btnBCNCongBo.Enabled;
            btnXemChiTiet.Visible = AppSession.VaiTro == "TBM" || AppSession.VaiTro == "BCNKhoa" || AppSession.VaiTro == "Admin";

            lblVaiTroThaoTac.Text = AppSession.VaiTro == "BCNKhoa"
                ? "Thao tác BCN Khoa"
                : (AppSession.VaiTro == "TBM" ? "Thao tác TBM" : "Luồng ký duyệt điểm");

            // Load danh sách lớp học phần
            // Hiển thị mã lớp kèm tên môn học
            var dtLop = LayBangAnToan("api/duyetdiem/combo-lop");

            if (dtLop.Rows.Count > 0)
            {
                if (dtLop.Columns.Contains("TenMonHoc") && dtLop.Columns.Contains("MaLopHP"))
                {
                    foreach (DataRow row in dtLop.Rows)
                    {
                        row["MaLopHP"] = row["MaLopHP"].ToString()
                            + " - " + row["TenMonHoc"].ToString();
                    }
                }
                else if (dtLop.Columns.Contains("TenHocPhan") && dtLop.Columns.Contains("MaLopHP"))
                {
                    foreach (DataRow row in dtLop.Rows)
                    {
                        row["MaLopHP"] = row["MaLopHP"].ToString()
                            + " - " + row["TenHocPhan"].ToString();
                    }
                }

                else if (dtLop.Columns.Contains("TenMon") && dtLop.Columns.Contains("MaLopHP"))
                {
                    foreach (DataRow row in dtLop.Rows)
                    {
                        row["MaLopHP"] = row["MaLopHP"].ToString()
                            + " - " + row["TenMon"].ToString();
                    }
                }
            }

            UIHelper.FillCombo(cboLop, dtLop, "MaLopHP", "LopHocPhanId");

            if (cboLop.Items.Count > 0 && cboLop.SelectedIndex < 0)
                cboLop.SelectedIndex = 0;

            LoadTrangThai();
            LoadBangDiemXemTruoc();
            LoadLichSu();
        }

        private static void CauHinhLuoi(DataGridView g)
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
            g.ColumnHeadersHeight = 30;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 242, 254);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 37, 41);
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private static void Dat(DataGridView g, string col, string text)
        {
            if (g.Columns.Contains(col))
                g.Columns[col].HeaderText = text;
        }

        private static DataTable LayBangAnToan(string url)
        {
            try
            {
                return ApiClient.LayBang(url) ?? new DataTable();
            }
            catch
            {
                return new DataTable();
            }
        }

        private void CapNhatTrangThaiBuoc(int tt)
        {
            Color activeBg = Color.FromArgb(37, 99, 235);
            Color doneBg = Color.FromArgb(22, 163, 74);
            Color idleBg = Color.FromArgb(226, 232, 240);
            Color idleFg = Color.FromArgb(71, 85, 105);

            Label[] buoc = { lblBuoc1, lblBuoc2, lblBuoc3, lblBuoc4 };

            for (int i = 0; i < buoc.Length; i++)
            {
                if (i < tt)
                {
                    buoc[i].BackColor = doneBg;
                    buoc[i].ForeColor = Color.White;
                }
                else if (i == tt)
                {
                    buoc[i].BackColor = activeBg;
                    buoc[i].ForeColor = Color.White;
                }
                else
                {
                    buoc[i].BackColor = idleBg;
                    buoc[i].ForeColor = idleFg;
                }
            }
        }

        private void cboLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTrangThai();
            LoadBangDiemXemTruoc();
            LoadLichSu();
        }

        private void LoadTrangThai()
        {
            var lop = UIHelper.LayGiaTriCombo(cboLop);
            if (lop == null) return;

            lblTieuDeLuoi.Text = $"LUỒNG DUYỆT ĐIỂM: {cboLop.Text}";

            try
            {
                int tt = Convert.ToInt32(
                    ApiClient.LayGiaTri(
                        HttpMethod.Get,
                        "api/duyetdiem/trangthai",
                        new { l = lop }));

                var ten = new[]
                {
                    "0 - Chưa chốt (GV đang nhập)",
                    "1 - GV đã chốt, chờ CNHP tổng hợp",
                    "2 - CNHP đã gửi, chờ TBM duyệt",
                    "3 - TBM đã duyệt, chờ BCN",
                    "4 - BCN đã công bố (SV được xem)"
                };

                labelTrangThai.Text = tt >= 0 && tt < ten.Length
                    ? ten[tt]
                    : tt.ToString();

                CapNhatTrangThaiBuoc(tt);

                lblThongBaoTrangThai.Text = tt == 0
                    ? "GV chưa chốt gửi duyệt điểm cho lớp này."
                    : $"Trạng thái hiện tại: {labelTrangThai.Text}";
            }
            catch (Exception ex)
            {
                labelTrangThai.Text = ex.Message;
                lblThongBaoTrangThai.Text = ex.Message;
            }
        }

        private void LoadBangDiemXemTruoc()
        {
            var lop = UIHelper.LayGiaTriCombo(cboLop);
            if (lop == null) return;

            var dt = LayBangAnToan(
                "api/duyetdiem-chitiet/bangdiem"
                + ApiClient.Q(new { l = lop }));

            if (dt.Rows.Count == 0)
            {
                dgvBangDiem.DataSource = null;
                dgvBangDiem.Visible = false;
                lblBangDiemTrong.Visible = true;
                return;
            }

            if (!dt.Columns.Contains("STT"))
            {
                var colStt = dt.Columns.Add("STT", typeof(int));
                colStt.SetOrdinal(0);

                for (int i = 0; i < dt.Rows.Count; i++)
                    dt.Rows[i]["STT"] = i + 1;
            }

            lblBangDiemTrong.Visible = false;
            dgvBangDiem.Visible = true;
            dgvBangDiem.DataSource = dt;

            Dat(dgvBangDiem, "STT", "STT");
            Dat(dgvBangDiem, "MaSV", "Mã SV");
            Dat(dgvBangDiem, "HoTen", "Họ và tên");
            Dat(dgvBangDiem, "DiemQuaTrinh", "Điểm QT");
            Dat(dgvBangDiem, "DiemCuoiKy", "Điểm CK");
            Dat(dgvBangDiem, "DiemTongKet", "Tổng kết");
            Dat(dgvBangDiem, "DiemChu", "Điểm chữ");
            Dat(dgvBangDiem, "KetQuaMon", "Kết quả môn");
            Dat(dgvBangDiem, "KetQuaCDR", "Đạt CĐR");
        }

        private void LoadLichSu()
        {
            var lop = UIHelper.LayGiaTriCombo(cboLop);
            if (lop == null) return;

            var dt = LayBangAnToan(
                "api/duyetdiem/lichsu"
                + ApiClient.Q(new { l = lop }));

            if (dt.Rows.Count == 0)
            {
                dgvLichSu.DataSource = null;
                dgvLichSu.Visible = false;
                lblLichSuTrong.Visible = true;
                return;
            }

            lblLichSuTrong.Visible = false;
            dgvLichSu.Visible = true;
            dgvLichSu.DataSource = dt;

            Dat(dgvLichSu, "Buoc", "Bước");
            Dat(dgvLichSu, "HanhDong", "Hành động");
            Dat(dgvLichSu, "GhiChu", "Ghi chú");
            Dat(dgvLichSu, "NgayThucHien", "Ngày thực hiện");
            Dat(dgvLichSu, "NguoiThucHien", "Người thực hiện");
            Dat(dgvLichSu, "HoTen", "Người thực hiện");
        }

        private void GoProc(string proc)
        {
            var lop = UIHelper.LayGiaTriCombo(cboLop);
            if (lop == null) return;

            try
            {
                ApiClient.GuiVoid(
                    HttpMethod.Post,
                    "api/duyetdiem/" + proc,
                    new { LopHocPhanId = lop });

                LoadTrangThai();
                LoadBangDiemXemTruoc();
                LoadLichSu();

                MessageBox.Show("Thao tác thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnGVGui_Click(object sender, EventArgs e)
        {
            GoProc("chot");
        }

        private void btnTBMKy_Click(object sender, EventArgs e)
        {
            GoProc("ky");
        }

        private void btnBCNCongBo_Click(object sender, EventArgs e)
        {
            GoProc("congbo");
        }

        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLyDo.Text))
            {
                MessageBox.Show("Nhập lý do từ chối.");
                return;
            }

            var lop = UIHelper.LayGiaTriCombo(cboLop);
            if (lop == null) return;

            try
            {
                ApiClient.GuiBang(
                    HttpMethod.Post,
                    "api/duyetdiem/tuchoi",
                    new
                    {
                        LopHocPhanId = lop,
                        LyDo = (object)txtLyDo.Text
                    });

                LoadTrangThai();
                LoadBangDiemXemTruoc();
                LoadLichSu();

                txtLyDo.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            var lop = UIHelper.LayGiaTriCombo(cboLop);

            if (lop == null)
            {
                MessageBox.Show("Chọn lớp học phần cần xem.");
                return;
            }

            using (var f = new ChiTietDiemLopDialog(
                Convert.ToInt32(lop), cboLop.Text))
            {
                f.ShowDialog(this);
            }
        }

        private sealed class ChiTietDiemLopDialog : Form
        {
            private readonly int _lopId;
            private readonly string _maLop;

            private readonly Label lblTieuDe = new Label();
            private readonly TabControl tab = new TabControl();
            private readonly DataGridView dgvBangDiem = TaoLuoi();
            private readonly DataGridView dgvCLO = TaoLuoi();
            private readonly DataGridView dgvThanhPhan = TaoLuoi();
            private readonly Button btnDong = new Button();

            public ChiTietDiemLopDialog(int lopId, string maLop)
            {
                _lopId = lopId;
                _maLop = maLop;

                Text = "Chi tiết điểm lớp " + maLop;
                ClientSize = new Size(1000, 600);
                StartPosition = FormStartPosition.CenterParent;
                MinimizeBox = false;

                lblTieuDe.Dock = DockStyle.Top;
                lblTieuDe.Height = 36;
                lblTieuDe.Padding = new Padding(10, 9, 0, 0);
                lblTieuDe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                lblTieuDe.BackColor = Color.FromArgb(245, 247, 250);

                var tp1 = new TabPage("Bảng điểm sinh viên");
                var tp2 = new TabPage("Thống kê CLO");
                var tp3 = new TabPage("Điểm thành phần");

                tp1.Controls.Add(dgvBangDiem);
                tp2.Controls.Add(dgvCLO);
                tp3.Controls.Add(dgvThanhPhan);

                tab.Dock = DockStyle.Fill;
                tab.TabPages.AddRange(new[] { tp1, tp2, tp3 });

                var pnl = new Panel { Dock = DockStyle.Bottom, Height = 46 };

                btnDong.Text = "Đóng";
                btnDong.SetBounds(880, 6, 100, 34);
                btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnDong.Click += (s, e) => Close();

                pnl.Controls.Add(btnDong);

                Controls.Add(tab);
                Controls.Add(pnl);
                Controls.Add(lblTieuDe);

                dgvBangDiem.CellFormatting += BangDiem_CellFormatting;
                dgvCLO.CellFormatting += CLO_CellFormatting;

                Load += (s, e) => Tai();
            }

            private static DataGridView TaoLuoi()
            {
                return new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    RowHeadersVisible = false,
                    BackgroundColor = Color.White,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
                };
            }

            private static void Dat(DataGridView g, string col, string text)
            {
                if (g.Columns.Contains(col))
                    g.Columns[col].HeaderText = text;
            }

            private static DataTable LayBangAnToan(
                string url, string tenPhan, List<string> loi)
            {
                try
                {
                    return ApiClient.LayBang(url) ?? new DataTable();
                }
                catch (Exception ex)
                {
                    loi.Add($"{tenPhan}: {ex.Message}");
                    return new DataTable();
                }
            }

            private void Tai()
            {
                var loi = new List<string>();
                var q = ApiClient.Q(new { l = (object)_lopId });

                var dtBD = LayBangAnToan(
                    "api/duyetdiem-chitiet/bangdiem" + q,
                    "Bảng điểm", loi);

                dgvBangDiem.DataSource = dtBD;

                Dat(dgvBangDiem, "MaSV", "MSSV");
                Dat(dgvBangDiem, "HoTen", "Họ tên");
                Dat(dgvBangDiem, "Lop", "Lớp");
                Dat(dgvBangDiem, "DiemQuaTrinh", "Điểm QT");
                Dat(dgvBangDiem, "DiemCuoiKy", "Điểm CK");
                Dat(dgvBangDiem, "DiemTongKet", "Tổng kết");
                Dat(dgvBangDiem, "DiemChu", "Điểm chữ");
                Dat(dgvBangDiem, "KetQuaMon", "Kết quả môn");
                Dat(dgvBangDiem, "KetQuaCDR", "Đạt CĐR");

                int dau = 0, rot = 0, chua = 0;

                foreach (DataRow r in dtBD.Rows)
                {
                    string kq = r.Table.Columns.Contains("KetQuaMon")
                        ? (r["KetQuaMon"]?.ToString() ?? "")
                        : "";

                    if (kq == "Đậu")
                        dau++;
                    else if (kq == "Rớt")
                        rot++;
                    else
                        chua++;
                }

                lblTieuDe.Text =
                    $"Lớp {_maLop}   |   {dtBD.Rows.Count} sinh viên   |   Đậu: {dau}   |   Rớt: {rot}   |   Chưa có điểm: {chua}";

                var dtCLO = LayBangAnToan(
                    "api/duyetdiem-chitiet/thongke-clo" + q,
                    "Thống kê CLO", loi);

                dgvCLO.DataSource = dtCLO;

                Dat(dgvCLO, "MaCLO", "Mã CLO");
                Dat(dgvCLO, "MoTa", "Mô tả");
                Dat(dgvCLO, "NguongDatPhanTram", "Ngưỡng đạt (%)");
                Dat(dgvCLO, "TongSV", "Tổng SV");
                Dat(dgvCLO, "SoSVDat", "SV đạt");
                Dat(dgvCLO, "TyLeDat", "Tỷ lệ đạt (%)");
                Dat(dgvCLO, "KetLuan", "Kết luận");

                if (dgvCLO.Columns.Contains("MoTa"))
                {
                    dgvCLO.Columns["MoTa"].MinimumWidth = 250;
                    dgvCLO.Columns["MoTa"].AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.Fill;
                }

                var dtTP = LayBangAnToan(
                    "api/duyetdiem-chitiet/diem-thanhphan" + q,
                    "Điểm thành phần", loi);

                dgvThanhPhan.DataSource = dtTP;

                Dat(dgvThanhPhan, "MaSV", "MSSV");
                Dat(dgvThanhPhan, "HoTen", "Họ tên");
                Dat(dgvThanhPhan, "Nhom", "Nhóm đánh giá");
                Dat(dgvThanhPhan, "BaiKiemTra", "Bài kiểm tra");
                Dat(dgvThanhPhan, "TyLe", "Tỷ lệ (%)");
                Dat(dgvThanhPhan, "Diem", "Điểm đạt");
                Dat(dgvThanhPhan, "DiemToiDa", "Điểm tối đa");
                Dat(dgvThanhPhan, "Diem10", "Quy thang 10");

                if (loi.Count > 0)
                {
                    MessageBox.Show(
                        "Không tải được một số phần:\n"
                        + string.Join("\n", loi),
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }

            private void BangDiem_CellFormatting(
                object sender, DataGridViewCellFormattingEventArgs e)
            {
                if (e.RowIndex < 0
                    || !dgvBangDiem.Columns.Contains("KetQuaMon"))
                    return;

                string kq = dgvBangDiem.Rows[e.RowIndex]
                    .Cells["KetQuaMon"].Value?.ToString();

                if (kq == "Rớt")
                {
                    e.CellStyle.ForeColor = Color.DarkRed;
                    e.CellStyle.BackColor = Color.FromArgb(255, 235, 235);
                }
                else if (kq == "Chưa có điểm")
                {
                    e.CellStyle.ForeColor = Color.Gray;
                }
            }

            private void CLO_CellFormatting(
                object sender, DataGridViewCellFormattingEventArgs e)
            {
                if (e.RowIndex < 0
                    || !dgvCLO.Columns.Contains("KetLuan")
                    || dgvCLO.Columns[e.ColumnIndex].Name != "KetLuan")
                    return;

                string v = e.Value?.ToString() ?? "";

                if (v == "ĐẠT")
                {
                    e.CellStyle.ForeColor = Color.DarkGreen;
                    e.CellStyle.Font = new Font(dgvCLO.Font, FontStyle.Bold);
                }
                else if (v == "KHÔNG ĐẠT")
                {
                    e.CellStyle.ForeColor = Color.DarkRed;
                    e.CellStyle.Font = new Font(dgvCLO.Font, FontStyle.Bold);
                }
            }
        }
    }
}
