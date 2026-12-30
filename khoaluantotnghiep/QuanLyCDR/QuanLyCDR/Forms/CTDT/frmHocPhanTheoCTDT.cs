using System.Net.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.CTDT
{
    public partial class frmHocPhanTheoCTDT : Form
    {
        private readonly string _maCTDT;
        private Label lblTitle, lblInfo;
        private DataGridView dgvHocPhan, dgvMaTran;
        private Button btnThem, btnSua, btnXoa, btnLamMoi, btnXemCauTruc;

        public frmHocPhanTheoCTDT(string maCTDT)
        {
            _maCTDT = maCTDT;
            InitializeComponent();       
            KhoiTaoGiaoDien();
            this.Load += (s, e) => { TaiThongTin(); TaiHocPhan(); TaiMaTranPLO(); };
        }

        private void KhoiTaoGiaoDien()
        {
            this.Text = "Học phần theo chương trình đào tạo";
            this.Size = new Size(1200, 760);
            this.StartPosition = FormStartPosition.CenterScreen;

            // ===== HEADER =====
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 75, BackColor = Color.White };
            lblTitle = new Label
            {
                AutoSize = true,
                Location = new Point(12, 10),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            lblInfo = new Label { AutoSize = true, Location = new Point(12, 42) };
            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblInfo });

            // ===== ACTIONS =====
            var pnlActions = new Panel { Dock = DockStyle.Bottom, Height = 58, BackColor = Color.WhiteSmoke };

            btnThem = new Button { Text = "Thêm", Width = 95, Location = new Point(12, 14) };
            btnSua = new Button { Text = "Sửa", Width = 95, Location = new Point(115, 14) };
            btnXoa = new Button { Text = "Xóa", Width = 95, Location = new Point(218, 14) };
            btnLamMoi = new Button { Text = "Làm Mới", Width = 95, Location = new Point(321, 14) };
            btnXemCauTruc = new Button
            {
                Text = "Xem cấu trúc",
                Width = 140,
                Location = new Point(424, 14),
                BackColor = Color.FromArgb(220, 235, 250),
                FlatStyle = FlatStyle.Flat
            };

            // Phân quyền: CHỈ TBM / Admin được Thêm/Sửa/Xóa
            bool duocSua = AppSession.LaNguoiNhapHocPhan;
            btnThem.Visible = duocSua;
            btnSua.Visible = duocSua;
            btnXoa.Visible = duocSua;
            // Nút Xem cấu trúc & Làm Mới thì ai cũng thấy
            btnXemCauTruc.Visible = true;
            btnLamMoi.Visible = true;

            btnThem.Click += (s, e) => MoFormThemSua(null);
            btnSua.Click += (s, e) => MoFormThemSua(LayMaDangChon());
            btnXoa.Click += (s, e) => XoaHocPhan();
            btnLamMoi.Click += (s, e) => { TaiHocPhan(); TaiMaTranPLO(); };
            btnXemCauTruc.Click += (s, e) => MoXemChiTiet();

            pnlActions.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi, btnXemCauTruc });

            // ===== TAB CONTROL =====
            var tab = new TabControl { Dock = DockStyle.Fill };
            var pageHP = new TabPage("Danh sách học phần");
            dgvHocPhan = TaoGrid(); pageHP.Controls.Add(dgvHocPhan);

            var pageMT = new TabPage("Ma trận PLO");
            dgvMaTran = TaoGrid(); pageMT.Controls.Add(dgvMaTran);

            tab.TabPages.Add(pageHP);
            tab.TabPages.Add(pageMT);

            this.Controls.Add(tab);
            this.Controls.Add(pnlActions);
            this.Controls.Add(pnlHeader);

            // Double-click = mở CHỈ XEM (readonly, kể cả môn đã Duyệt/Từ chối)
            dgvHocPhan.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) MoXemChiTiet();
            };
        }

        private DataGridView TaoGrid() => new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White,
            RowHeadersVisible = false
        };

        // ====== LOAD THÔNG TIN CTĐT (ĐÃ BỎ CỘT Nganh) ======
        private void TaiThongTin()
        {
            var dt = ApiClient.LayBang("api/ctdt/" + Uri.EscapeDataString(_maCTDT) + "/thongtin");
            if (dt.Rows.Count > 0)
            {
                var r = dt.Rows[0];
                lblTitle.Text = r["MaCTDT"] + "  –  " + r["TenCTDT"];
                lblInfo.Text = "Khoa quản lý: " + r["TenKhoa"] +
                               "   |   Áp dụng: " + r["KhoaApDung"] +
                               "   |   Năm: " + r["NamBanHanh"];
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // frmHocPhanTheoCTDT
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "frmHocPhanTheoCTDT";
            this.ResumeLayout(false);

        }

        private void TaiHocPhan()
        {
            dgvHocPhan.DataSource = ApiClient.LayBang("api/hocphan/theoctdt?maCTDT=" + Uri.EscapeDataString(_maCTDT));
        }

        private void TaiMaTranPLO()
        {
            dgvMaTran.DataSource = ApiClient.LayBang("api/hocphan/matran-theoctdt?maCTDT=" + Uri.EscapeDataString(_maCTDT));
        }

        private string LayMaDangChon()
        {
            if (dgvHocPhan.CurrentRow == null || dgvHocPhan.CurrentRow.IsNewRow ||
                dgvHocPhan.CurrentRow.Cells["MaHocPhan"].Value == null)
            {
                MessageBox.Show("Vui lòng chọn một học phần trong lưới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return dgvHocPhan.CurrentRow.Cells["MaHocPhan"].Value.ToString();
        }

        // ====== MỞ FORM CHỈ XEM (READONLY) ======
        private void MoXemChiTiet()
        {
            var ma = LayMaDangChon();
            if (ma == null) return;
            var dt = ApiClient.LayBang("api/hocphan/id?ma=" + Uri.EscapeDataString(ma) + "&maCTDT=" + Uri.EscapeDataString(_maCTDT));
            if (dt.Rows.Count == 0) return;
            int hpId = Convert.ToInt32(dt.Rows[0]["HocPhanId"]);
            using (var f = new frmXemChiTietHocPhan(hpId))
                f.ShowDialog();
        }

        // ====== THÊM / SỬA HỌC PHẦN ======
        private void MoFormThemSua(string maHocPhan)
        {
            if (!AppSession.LaNguoiNhapHocPhan)
            {
                MessageBox.Show("Chỉ Trưởng bộ môn (TBM) / Admin được thao tác học phần.",
                    "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRow row = null;
            string maTranText = "";
            int thuTuMoi = 1;

            var dtGrid = dgvHocPhan.DataSource as DataTable;
            if (dtGrid != null)
                foreach (DataRow r in dtGrid.Rows)
                    if (int.TryParse(r["STT"]?.ToString(), out int v) && v >= thuTuMoi)
                        thuTuMoi = v + 1;

            if (maHocPhan != null)
            {
                if (dtGrid != null)
                    foreach (DataRow r in dtGrid.Rows)
                        if (r["MaHocPhan"].ToString() == maHocPhan) { row = r; break; }
                if (row == null) return;

                var mt = ApiClient.LayBang("api/hocphan/matran-text?ma=" + Uri.EscapeDataString(maHocPhan) + "&maCTDT=" + Uri.EscapeDataString(_maCTDT));
                var ds = new List<string>();
                foreach (DataRow r in mt.Rows) ds.Add(r["T"].ToString());
                maTranText = string.Join("; ", ds);
            }

            using (var dlg = new frmHocPhanEdit(row, maTranText, thuTuMoi))
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    if (maHocPhan == null)
                    {
                        ApiClient.Gui<object>(HttpMethod.Post, "api/hocphan/them", new
                        {
                            MaCTDT = _maCTDT,
                            ThuTu = dlg.ThuTu,
                            MaHocPhan = dlg.MaHocPhan,
                            MaTuQuan = dlg.MaTuQuan,
                            TenMonHoc = dlg.TenMonHoc,
                            KhoiKienThuc = dlg.KhoiKienThuc,
                            SoTinChi = dlg.SoTinChi,
                            LoaiHP = dlg.LoaiHP,
                            LaHocPhanCotLoi = dlg.LaCotLoi,
                            BoMonId = (int?)null,
                            MaKhoaQuanLy = "KHCNTT",
                            SoTinChiLyThuyet = dlg.SoTinChi,
                            SoTinChiThucHanh = 0,
                            MaTranPLO = dlg.MaTranPLOJson
                        });
                    }
                    else
                    {
                        ApiClient.Gui<object>(HttpMethod.Put, "api/hocphan/sua", new
                        {
                            MaCTDT = _maCTDT,   // mã học phần chỉ duy nhất trong một CTĐT
                            MaHocPhan = maHocPhan,
                            TenMonHoc = dlg.TenMonHoc,
                            MaTuQuan = dlg.MaTuQuan,
                            KhoiKienThuc = dlg.KhoiKienThuc,
                            SoTinChi = dlg.SoTinChi,
                            LoaiHP = dlg.LoaiHP,
                            LaHocPhanCotLoi = dlg.LaCotLoi,
                            BoMonId = (int?)null,
                            SoTinChiLyThuyet = dlg.SoTinChi,
                            SoTinChiThucHanh = 0
                        });

                        if (!string.IsNullOrEmpty(dlg.MaTranPLOJson))
                        {
                            if (AppSession.LaTBM)   // TBM không sửa ma trận học phần – PLO
                                MessageBox.Show("Đã lưu thông tin học phần. Ma trận PLO không được lưu vì TBM không có quyền sửa ma trận.", "Thông báo");
                            else
                                ApiClient.Gui<object>(HttpMethod.Put, "api/hocphan/matran",
                                    new { MaHocPhan = maHocPhan, MaTranPLO = dlg.MaTranPLOJson, MaCTDT = _maCTDT });
                        }
                    }
                    TaiHocPhan(); TaiMaTranPLO();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ====== XÓA HỌC PHẦN ======
        private void XoaHocPhan()
        {
            if (!AppSession.LaNguoiNhapHocPhan) return;
            var ma = LayMaDangChon();
            if (ma == null) return;
            if (MessageBox.Show("Xóa học phần " + ma + " khỏi " + _maCTDT + "?\n" +
                "(Ma trận PLO, CLO, đề cương sẽ bị xóa theo)",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                ApiClient.Gui<object>(HttpMethod.Delete, "api/hocphan/xoa/" + Uri.EscapeDataString(ma) + "?maCTDT=" + Uri.EscapeDataString(_maCTDT), null);
                TaiHocPhan(); TaiMaTranPLO();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}