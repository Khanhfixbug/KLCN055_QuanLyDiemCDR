using QuanLyCDR.Forms.TBMBCN;
using QuanLyCDR.Forms.BaoCao;
using QuanLyCDR.Forms.CTDT;
using QuanLyCDR.Forms.Diem;
using QuanLyCDR.Forms.GiangVien;
using QuanLyCDR.Forms.HeSo;
using QuanLyCDR.Forms.OBE;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Http;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCDR
{
    public partial class Form1 : Form
    {
        private ToolStripMenuItem mKhoaMoi, mMaTran, mCNHP, mTraCuu, mQuiDinh, mDuyetDeCuong, mQuiDinhCLO, mnuCongBoDiem, mnuImportLopHocPhan, mnuDoiMatKhau;
        private ToolStripMenuItem mnuThongBao;
        private Font _fontThongBaoThuong, _fontThongBaoDam;   // dùng lại font, không tạo mới mỗi phút
        private System.Windows.Forms.Timer tmrThongBao;
        private bool _dangMoThongBao = false;
        private Image logoTruong = null;
        public bool YeuCauDangXuat = false;

        public Form1() { InitializeComponent(); }

        private void MoForm<T>() where T : Form, new()
        {
            var tonTai = this.MdiChildren.OfType<T>().FirstOrDefault();
            if (tonTai != null) tonTai.Activate();
            else { T f = new T(); f.MdiParent = this; f.Show(); }
        }

        private void MoForm(Form f)
        {
            var tonTai = this.MdiChildren.FirstOrDefault(x => x.GetType() == f.GetType());
            if (tonTai != null) { tonTai.Activate(); f.Dispose(); }
            else { f.MdiParent = this; f.Show(); }
        }

        private void TaiLogoTruong()
        {
            try
            {
                string thuMuc = Path.Combine(Application.StartupPath, "Resources");
                if (!Directory.Exists(thuMuc))
                    thuMuc = Path.Combine(Directory.GetParent(Application.StartupPath).Parent.Parent.FullName, "Resources");
                if (!Directory.Exists(thuMuc)) return;
                var fileLogo = Directory.GetFiles(thuMuc).FirstOrDefault(f => Path.GetFileName(f).ToLower().Contains("logo"));
                if (fileLogo != null)
                    using (var stream = new FileStream(fileLogo, FileMode.Open, FileAccess.Read))
                        logoTruong = Image.FromStream(stream);
            }
            catch { }
        }

        private void DoiMauNenMdiClient(Color mauNen)
        {
            TaiLogoTruong();
            foreach (Control ctl in this.Controls)
                if (ctl is MdiClient mdi)
                {
                    mdi.BackColor = mauNen;
                    mdi.Paint += MdiClient_Paint;
                    mdi.Resize += (s, e) => mdi.Invalidate();
                    break;
                }
        }

        private void MdiClient_Paint(object sender, PaintEventArgs e)
        {
            if (logoTruong == null) return;
            var mdi = sender as MdiClient; if (mdi == null) return;
            int width = 420, height = 420;
            int x = (mdi.ClientSize.Width - width) / 2;
            int y = (mdi.ClientSize.Height - height) / 2;
            using (var alphaBrush = new ImageAttributes())
            {
                var colorMatrix = new ColorMatrix { Matrix33 = 0.5f };
                alphaBrush.SetColorMatrix(colorMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.DrawImage(logoTruong, new Rectangle(x, y, width, height),
                    0, 0, logoTruong.Width, logoTruong.Height, GraphicsUnit.Pixel, alphaBrush);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DoiMauNenMdiClient(Color.FromArgb(245, 247, 250));
            ThemMenuMoi();

            string vt = (AppSession.VaiTro ?? "").Trim();
            bool admin = vt == "Admin", tbm = vt == "TBM", bcn = vt == "BCNKhoa",
                 cnhp = vt == "CNHP", giaovu = vt == "GiaoVu", gv = vt == "GiangVien",
                 sv = vt == "SinhVien";

            this.Text = "Quản Lý Chương Trình Đào Tạo - OBE — " + AppSession.HoTen + " [" + vt + "]";

            // ===== ẨN TẤT CẢ =====
            mnuDanhMuc.Visible = mnuGiangVien.Visible = mnuOBE.Visible = mnuDiem.Visible = mnuBaoCao.Visible = mnuHeSo.Visible = false;
            mnuCTDT.Visible = mnuHocPhan.Visible = mnuHPCL.Visible = mnuLop.Visible = false;
            mnuGV.Visible = false;
            mnuPLO.Visible = mnuCLO.Visible = mnuCLOPLO.Visible = mnuDanhGia.Visible = false;
            mnuNhapDiem.Visible = mnuKetQua.Visible = false;
            if (mnuKhoa != null) mnuKhoa.Visible = false;
            mKhoaMoi.Visible = mMaTran.Visible = mCNHP.Visible = mTraCuu.Visible = mQuiDinh.Visible = mDuyetDeCuong.Visible = mQuiDinhCLO.Visible = false;

            // ===== BẬT THEO VAI TRÒ =====
            if (admin)
            {
                mnuDanhMuc.Visible = true;
                mnuGiangVien.Visible = true;
                mnuGV.Visible = true;
                mnuCTDT.Visible = mnuHocPhan.Visible = mnuHPCL.Visible = mnuLop.Visible = false;
                mKhoaMoi.Visible = mMaTran.Visible = false;
                mCNHP.Visible = mTraCuu.Visible = false;

                mnuOBE.Visible = mnuDiem.Visible = mnuBaoCao.Visible = mnuHeSo.Visible = false;
            }
            else if (bcn)
            {
                mnuDanhMuc.Visible = true;
                mnuCTDT.Visible = true;
                mnuHocPhan.Visible = true;
                mMaTran.Visible = true;

                mnuOBE.Visible = mnuPLO.Visible = true; mnuCLO.Visible = true; mnuCLOPLO.Visible = true;
                mQuiDinhCLO.Visible = true;
                mDuyetDeCuong.Visible = true;
                mnuDiem.Visible = mQuiDinh.Visible = mnuKetQua.Visible = true;
                mnuBaoCao.Visible = true;

                if (mnuCongBoDiem == null)
                {
                    mnuCongBoDiem = new ToolStripMenuItem("Công Bố Điểm");
                    mnuCongBoDiem.Click += (s2, e2) =>
                    {
                        var frm = new frmBCN_CongBoDiem();
                        frm.MdiParent = this;
                        frm.Show();
                    };
                    mnuDiem.DropDownItems.Add(mnuCongBoDiem);
                }

                mnuCongBoDiem.Visible = true;
            }
            else if (tbm)
            {
                mnuDanhMuc.Visible = true;
                mnuCTDT.Visible = false;
                mnuHocPhan.Visible = true;
                mMaTran.Visible = true;

                mnuGiangVien.Visible = true; mCNHP.Visible = true; mTraCuu.Visible = false;
                mnuOBE.Visible = mnuPLO.Visible = mnuCLO.Visible = mnuCLOPLO.Visible = true;
                mDuyetDeCuong.Visible = mQuiDinhCLO.Visible = true;
                mnuDiem.Visible = mQuiDinh.Visible = mnuKetQua.Visible = true;
                mnuBaoCao.Visible = true;
                if (mnuImportLopHocPhan == null)
                {
                    mnuImportLopHocPhan = new ToolStripMenuItem(" Import Lớp HP từ Excel");
                    mnuImportLopHocPhan.Click += (s2, e2) =>
                    {
                        var f = new frmTBM_ImportLopHocPhan();
                        f.MdiParent = this;
                        f.Show();
                    };
                    mnuGiangVien.DropDownItems.Add(mnuImportLopHocPhan);
                }
                mnuImportLopHocPhan.Visible = true;
            }
            else if (cnhp || gv)
            {
                mnuGiangVien.Visible = true; mTraCuu.Visible = true;
                mnuDiem.Visible = mnuNhapDiem.Visible = true;
                mnuBaoCao.Visible = true;
            }
            else if (giaovu)
            {
                mnuGiangVien.Visible = true; mTraCuu.Visible = true;
                mnuBaoCao.Visible = true;
            }
            else if (sv)
            {
                mnuDiem.Visible = mnuKetQua.Visible = true;
            }

            ThemMenuDongBoWeb(tbm, bcn);

            // Admin chỉ quản lý tài khoản/sao lưu nên không có thông báo
            if (!admin) KhoiTaoThongBao();
        }

        private void ThemMenuDongBoWeb(bool tbm, bool bcn)
        {
            if (!(tbm || bcn)) return;
            ToolStripMenuItem Moi(string t, Action mo) { var m = new ToolStripMenuItem(t); m.Click += (s, e) => mo(); return m; }
            if (tbm) mnuDiem.DropDownItems.Add(Moi("Hạn nhập điểm", () => MoForm<frmHanNhapDiem>()));
            mnuDiem.DropDownItems.Add(Moi(bcn ? "Công bố điểm thi tập trung" : "Duyệt điểm thi tập trung", () => MoForm<frmDotThiDuyet>()));
            mnuBaoCao.DropDownItems.Add(Moi("Kết quả PLO theo khóa", () => MoForm<frmKetQuaPLO>()));
            if (bcn)
            {
                mnuBaoCao.DropDownItems.Add(Moi("Sinh viên dự kiến tốt nghiệp", () => MoForm<frmDuKienTotNghiep>()));
                mnuDanhMuc.DropDownItems.Add(Moi("Yêu cầu sửa học phần (TBM gửi)", () => MoForm<frmYeuCauSuaHPWeb>()));
            }
            if (tbm)
            {
                mnuDanhMuc.DropDownItems.Add(Moi("Yêu cầu sửa học phần của bộ môn", () => MoForm<frmYeuCauSuaHPWeb>()));
            }
        }

        private void ThemMenuMoi()
        {
            mKhoaMoi = new ToolStripMenuItem("Danh Sách Khoa");
            mKhoaMoi.Click += (s, e) => MoForm<frmKhoa>();
            mMaTran = new ToolStripMenuItem("Ma Trận Học Phần – PLO");
            mMaTran.Click += (s, e) => MoForm<frmMaTranCTDT>();
            mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mKhoaMoi, mMaTran });

            mCNHP = new ToolStripMenuItem("Phân Công CNHP (TBM)");
            mCNHP.Click += (s, e) => MoForm<frmPhanCongCNHP>();
            mTraCuu = new ToolStripMenuItem("Tra Cứu HP Theo Bộ Môn");
            mTraCuu.Click += (s, e) => MoForm<frmTraCuuBoMon>();

            mnuGiangVien.DropDownItems.AddRange(new ToolStripItem[] { mCNHP, mTraCuu });

            mQuiDinh = new ToolStripMenuItem("Qui Định Điểm & Ký Duyệt");
            mQuiDinh.Click += (s, e) => MoForm<frmQuiDinhDiem>();
            mnuDiem.DropDownItems.Add(mQuiDinh);

            mDuyetDeCuong = new ToolStripMenuItem("Duyệt Đề Cương");
            mDuyetDeCuong.Click += (s, e) => MoForm<frmDuyetDeCuong>();
            mQuiDinhCLO = new ToolStripMenuItem("Qui Định Danh Sách CLO");
            mQuiDinhCLO.Click += (s, e) => MoForm<frmQuiDinhCLO>();
            mnuOBE.DropDownItems.AddRange(new ToolStripItem[] { new ToolStripSeparator(), mDuyetDeCuong, mQuiDinhCLO });

            var mnuSaoLuu = new ToolStripMenuItem("Sao lưu && phục hồi CSDL");
            mnuSaoLuu.Visible = AppSession.LaAdmin;
            mnuSaoLuu.Click += (s, e) => MoForm<QuanLyCDR.Forms.HeThong.frmSaoLuuPhucHoi>();
            mnuDanhMuc.DropDownItems.Add(mnuSaoLuu);

            // Đổi mật khẩu cho mọi vai trò, đặt trước "Đăng xuất"
            if (mnuDoiMatKhau == null)
            {
                mnuDoiMatKhau = new ToolStripMenuItem("Đổi mật khẩu");
                mnuDoiMatKhau.Click += (s, e) => { using (var f = new QuanLyCDR.Forms.HeThong.frmDoiMatKhau()) f.ShowDialog(this); };
                mnuHeThong.DropDownItems.Insert(0, mnuDoiMatKhau);
            }
        }

        // ====== THÔNG BÁO ======
        private void KhoiTaoThongBao()
        {
            var ms = mnuHeThong.Owner as MenuStrip;
            if (ms == null) return;

            mnuThongBao = new ToolStripMenuItem("Thông báo") { Alignment = ToolStripItemAlignment.Right };
            mnuThongBao.Click += (s, e) => MoHopThongBao();
            ms.Items.Add(mnuThongBao);

            tmrThongBao = new System.Windows.Forms.Timer { Interval = 60000 };   // kiểm tra lại mỗi phút
            tmrThongBao.Tick += (s, e) => CapNhatThongBao(false);
            tmrThongBao.Start();
            this.FormClosed += (s, e) => { if (tmrThongBao != null) tmrThongBao.Stop(); };

            // Lúc vừa đăng nhập xong: có thông báo chưa đọc thì mở hộp thông báo
            this.Shown += (s, e) => CapNhatThongBao(true);
        }

        private void CapNhatThongBao(bool moKhiCo)
        {
            if (mnuThongBao == null || _dangMoThongBao) return;
            try
            {
                var dt = ApiClient.LayBang("api/thongbao?chiChuaDoc=true");
                int n = dt.Rows.Count;
                mnuThongBao.Text = n > 0 ? $"Thông báo ({n})" : "Thông báo";
                mnuThongBao.ForeColor = n > 0 ? Color.Red : SystemColors.ControlText;
                if (_fontThongBaoThuong == null)
                {
                    _fontThongBaoThuong = new Font(mnuThongBao.Font, FontStyle.Regular);
                    _fontThongBaoDam = new Font(mnuThongBao.Font, FontStyle.Bold);
                }
                mnuThongBao.Font = n > 0 ? _fontThongBaoDam : _fontThongBaoThuong;
                if (n > 0 && moKhiCo) MoHopThongBao();
            }
            catch { /* mất kết nối tạm thời: bỏ qua, lần sau thử lại */ }
        }

        private void MoHopThongBao()
        {
            if (_dangMoThongBao) return;
            _dangMoThongBao = true;
            string dich = null;
            try
            {
                using (var f = new frmThongBao())
                {
                    f.ShowDialog(this);
                    dich = f.DichMo;
                }
            }
            finally { _dangMoThongBao = false; }

            string vt = (AppSession.VaiTro ?? "").Trim();
            if (dich == "DeCuong" && (vt == "TBM" || vt == "BCNKhoa")) MoForm<frmDuyetDeCuong>();
            else if (dich == "Diem" && (vt == "TBM" || vt == "BCNKhoa")) MoForm<frmQuiDinhDiem>();

            CapNhatThongBao(false);
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            var kq = MessageBox.Show("Bạn muốn đăng xuất khỏi tài khoản hiện tại?\n.",
                "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes) { YeuCauDangXuat = true; this.Close(); }
        }

        private void mnuKhoa_Click(object sender, EventArgs e) { MoForm<frmKhoa>(); }
        private void mnuCTDT_Click(object sender, EventArgs e) { MoForm<frmChuongTrinh>(); }
        private void mnuHocPhan_Click(object sender, EventArgs e) { MoForm<frmHocPhan>(); }
        private void mnuLop_Click(object sender, EventArgs e) { MoForm<frmLop>(); }
        private void mnuGV_Click(object sender, EventArgs e) { MoForm<QuanLyCDR.Forms.HeThong.frmTaiKhoan>(); }   // Quản lý tài khoản (Admin)
        private void mnuPLO_Click(object sender, EventArgs e) { MoForm<frmPLO>(); }
        private void mnuCLO_Click(object sender, EventArgs e) { MoForm<frmCLO>(); }
        private void mnuCLOPLO_Click(object sender, EventArgs e) { MoForm<frmCLO_PLO>(); }
        private void mnuDanhGia_Click(object sender, EventArgs e) { MoForm<frmDanhGia>(); }
        private void mnuNhapDiem_Click(object sender, EventArgs e) { MoForm<frmNhapDiem>(); }
        private void mnuKetQua_Click(object sender, EventArgs e) { MoForm<frmKetQuaOBE>(); }
        private void mnuBaoCaoTK_Click(object sender, EventArgs e) { MoForm<frmBaoCao>(); }
        private void mnuHeSo_Click(object sender, EventArgs e) { MoForm<frmHeSo>(); }
    }
}

namespace QuanLyCDR.Forms.OBE
{
    /// <summary>
    /// Hộp thông báo trên WinForms: dùng chung API thông báo với web, không thay đổi dữ liệu / CSDL.
    /// Nằm chung file Form1.cs nên không cần thêm file mới vào project.
    /// </summary>
    public class frmThongBao : Form
    {
        private readonly DataGridView dgv = new DataGridView();
        private readonly CheckBox chkTatCa = new CheckBox();
        private readonly Button btnDoc = new Button(), btnDocTatCa = new Button(), btnMo = new Button(), btnDong = new Button();
        private Font _fontDam;

        /// <summary>"DeCuong" hoặc "Diem": màn hình Form1 cần mở sau khi đóng hộp thông báo (null = không mở).</summary>
        public string DichMo { get; private set; }

        public frmThongBao()
        {
            Name = "frmThongBao";
            Text = "Thông báo";
            ClientSize = new Size(900, 480);
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false; MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;

            chkTatCa.Text = "Hiện cả thông báo đã đọc";
            chkTatCa.Left = 12; chkTatCa.Top = 10; chkTatCa.AutoSize = true;
            chkTatCa.CheckedChanged += (s, e) => Tai();

            dgv.Left = 12; dgv.Top = 38; dgv.Width = 876; dgv.Height = 380;
            dgv.ReadOnly = true; dgv.AllowUserToAddRows = false; dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgv.MultiSelect = false;
            dgv.BackgroundColor = Color.White;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv.CellFormatting += Dgv_CellFormatting;
            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) MoChucNang(); };

            btnDoc.Text = "Đánh dấu đã đọc"; btnDoc.SetBounds(12, 430, 140, 34);
            btnDocTatCa.Text = "Đã đọc tất cả"; btnDocTatCa.SetBounds(160, 430, 120, 34);
            btnMo.Text = "Mở chức năng liên quan"; btnMo.SetBounds(288, 430, 170, 34);
            btnDong.Text = "Đóng"; btnDong.SetBounds(788, 430, 100, 34);

            // Chỉ TBM / BCN Khoa có màn hình đề cương & duyệt điểm trong WinForms để mở
            string vt = (AppSession.VaiTro ?? "").Trim();
            btnMo.Visible = vt == "TBM" || vt == "BCNKhoa";

            btnDoc.Click += (s, e) => DanhDauDong(true);
            btnDocTatCa.Click += (s, e) => DocTatCa();
            btnMo.Click += (s, e) => MoChucNang();
            btnDong.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { chkTatCa, dgv, btnDoc, btnDocTatCa, btnMo, btnDong });
            Load += (s, e) => Tai();
        }

        private static bool CoGiaTri(DataGridViewCell c) { return c != null && c.Value != null && c.Value != DBNull.Value; }

        // Thông báo chưa đọc: nền cam nhạt + chữ đậm (tô trong CellFormatting nên vẫn đúng khi sắp xếp cột)
        private void Dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgv.Rows.Count || !dgv.Columns.Contains("DaDoc")) return;
            var cell = dgv.Rows[e.RowIndex].Cells["DaDoc"];
            bool daDoc = CoGiaTri(cell) && Convert.ToBoolean(cell.Value);
            if (daDoc) return;
            if (_fontDam == null) _fontDam = new Font(dgv.Font, FontStyle.Bold);
            e.CellStyle.Font = _fontDam;
            e.CellStyle.BackColor = Color.FromArgb(255, 245, 230);
        }

        private void Tai()
        {
            try
            {
                var dt = ApiClient.LayBang("api/thongbao?chiChuaDoc=" + (chkTatCa.Checked ? "false" : "true"));
                dgv.DataSource = dt;
                foreach (var c in new[] { "ThongBaoId", "LoaiThongBao", "LopHocPhanId", "DeCuongId" })
                    if (dgv.Columns.Contains(c)) dgv.Columns[c].Visible = false;
                if (dgv.Columns.Contains("NoiDung"))
                {
                    dgv.Columns["NoiDung"].HeaderText = "Nội dung";
                    dgv.Columns["NoiDung"].Width = 600;
                    dgv.Columns["NoiDung"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                }
                if (dgv.Columns.Contains("NgayGui"))
                {
                    dgv.Columns["NgayGui"].HeaderText = "Thời điểm";
                    dgv.Columns["NgayGui"].Width = 130;
                    dgv.Columns["NgayGui"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgv.Columns.Contains("DaDoc")) { dgv.Columns["DaDoc"].HeaderText = "Đã đọc"; dgv.Columns["DaDoc"].Width = 60; }

                Text = "Thông báo" + (dt.Rows.Count > 0 ? " (" + dt.Rows.Count + ")" : "");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải thông báo:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private int? IdDongChon()
        {
            if (dgv.CurrentRow == null || !dgv.Columns.Contains("ThongBaoId")) return null;
            return Convert.ToInt32(dgv.CurrentRow.Cells["ThongBaoId"].Value);
        }

        private void DanhDauDong(bool taiLai)
        {
            var id = IdDongChon();
            if (id == null) return;
            try
            {
                ApiClient.GuiVoid(HttpMethod.Post, "api/thongbao/" + id.Value + "/doc", new { });
                if (taiLai) Tai();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void DocTatCa()
        {
            try { ApiClient.GuiVoid(HttpMethod.Post, "api/thongbao/doc-tat-ca", new { }); Tai(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        // Đánh dấu đã đọc, rồi báo Form1 mở màn hình liên quan nếu thông báo gắn với đề cương hoặc lớp học phần
        private void MoChucNang()
        {
            if (dgv.CurrentRow == null) return;
            string dich = null;
            if (btnMo.Visible)
            {
                if (dgv.Columns.Contains("DeCuongId") && CoGiaTri(dgv.CurrentRow.Cells["DeCuongId"])) dich = "DeCuong";
                else if (dgv.Columns.Contains("LopHocPhanId") && CoGiaTri(dgv.CurrentRow.Cells["LopHocPhanId"])) dich = "Diem";
            }

            DanhDauDong(false);
            if (dich != null) { DichMo = dich; Close(); }
            else Tai();
        }
    }
}
