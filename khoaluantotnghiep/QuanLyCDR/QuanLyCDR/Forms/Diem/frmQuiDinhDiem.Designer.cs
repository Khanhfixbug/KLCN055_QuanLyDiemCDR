using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.Diem
{
    partial class frmQuiDinhDiem
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlScroll = new Panel();
            this.pnlHeaderLuoi = new Panel();
            this.lblTieuDeLuoi = new Label();
            this.lblBuoc1 = new Label(); this.lblBuoc2 = new Label(); this.lblBuoc3 = new Label(); this.lblBuoc4 = new Label();

            this.pnlBangDiemCard = new Panel();
            this.lblBangDiemHeader = new Label();
            this.dgvBangDiem = new DataGridView();
            this.lblBangDiemTrong = new Label();

            this.pnlLichSuCard = new Panel();
            this.lblLichSuHeader = new Label();
            this.dgvLichSu = new DataGridView();
            this.lblLichSuTrong = new Label();

            this.pnlThaoTacCard = new Panel();
            this.lblVaiTroThaoTac = new Label();
            this.lblThongBaoTrangThai = new Label();

            this.panelTop = new Panel();
            this.gbxThaoTac = new GroupBox();
            this.cboLop = new ComboBox(); this.labelLop = new Label(); this.labelTrangThai = new Label();
            this.btnGVGui = new Button(); this.btnTBMKy = new Button(); this.btnBCNCongBo = new Button(); this.btnTuChoi = new Button();
            this.btnXemChiTiet = new Button();
            this.txtLyDo = new TextBox(); this.labelLyDo = new Label();

            this.pnlScroll.SuspendLayout();
            this.pnlHeaderLuoi.SuspendLayout();
            this.pnlBangDiemCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBangDiem)).BeginInit();
            this.pnlLichSuCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
            this.pnlThaoTacCard.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.gbxThaoTac.SuspendLayout();
            this.SuspendLayout();

            // panelTop
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 48;
            this.panelTop.BackColor = Color.FromArgb(245, 247, 250);
            this.panelTop.Controls.Add(this.labelLop);
            this.panelTop.Controls.Add(this.cboLop);
            this.panelTop.Controls.Add(this.labelTrangThai);
            this.panelTop.Controls.Add(this.btnXemChiTiet);
            this.labelLop.AutoSize = true; this.labelLop.Location = new Point(12, 14); this.labelLop.Text = "Chọn Lớp HP:";
            this.cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLop.Location = new Point(102, 11); this.cboLop.Size = new Size(210, 24);
            this.cboLop.SelectedIndexChanged += new System.EventHandler(this.cboLop_SelectedIndexChanged);
            this.labelTrangThai.AutoSize = true; this.labelTrangThai.Location = new Point(328, 14);
            this.labelTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.labelTrangThai.ForeColor = Color.FromArgb(185, 28, 28);
            this.btnXemChiTiet.Location = new Point(820, 8); this.btnXemChiTiet.Size = new Size(165, 32);
            this.btnXemChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnXemChiTiet.Text = "Xem chi tiết điểm lớp";
            this.btnXemChiTiet.BackColor = Color.FromArgb(219, 234, 254); this.btnXemChiTiet.UseVisualStyleBackColor = false;
            this.btnXemChiTiet.Click += new System.EventHandler(this.btnXemChiTiet_Click);

            // gbxThaoTac
            this.gbxThaoTac.Dock = DockStyle.Top;
            this.gbxThaoTac.Height = 82;
            this.gbxThaoTac.Text = "Luồng ký duyệt điểm";
            this.gbxThaoTac.Controls.AddRange(new Control[] {
                btnGVGui, btnTBMKy, btnBCNCongBo, labelLyDo, txtLyDo, btnTuChoi
            });
            this.btnGVGui.Location = new Point(16, 26); this.btnGVGui.Size = new Size(120, 32); this.btnGVGui.Text = "1. GV Chốt"; this.btnGVGui.UseVisualStyleBackColor = true;
            this.btnTBMKy.Location = new Point(144, 26); this.btnTBMKy.Size = new Size(115, 32); this.btnTBMKy.Text = "3. TBM Duyệt"; this.btnTBMKy.UseVisualStyleBackColor = true;
            this.btnBCNCongBo.Location = new Point(267, 26); this.btnBCNCongBo.Size = new Size(130, 32); this.btnBCNCongBo.Text = "4. BCN Công Bố"; this.btnBCNCongBo.UseVisualStyleBackColor = true;
            this.labelLyDo.AutoSize = true; this.labelLyDo.Location = new Point(415, 32); this.labelLyDo.Text = "Lý do từ chối:";
            this.txtLyDo.Location = new Point(505, 29); this.txtLyDo.Size = new Size(290, 24);
            this.txtLyDo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.btnTuChoi.Location = new Point(805, 25); this.btnTuChoi.Size = new Size(165, 34);
            this.btnTuChoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnTuChoi.Text = "Từ Chối & Trả lại"; this.btnTuChoi.ForeColor = Color.FromArgb(185, 28, 28); this.btnTuChoi.UseVisualStyleBackColor = true;

            this.btnGVGui.Click += new System.EventHandler(this.btnGVGui_Click);
            this.btnTBMKy.Click += new System.EventHandler(this.btnTBMKy_Click);
            this.btnBCNCongBo.Click += new System.EventHandler(this.btnBCNCongBo_Click);
            this.btnTuChoi.Click += new System.EventHandler(this.btnTuChoi_Click);

            // pnlScroll (bố cục giống web)
            this.pnlScroll.Dock = DockStyle.Fill;
            this.pnlScroll.AutoScroll = true;
            this.pnlScroll.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlScroll.Padding = new Padding(14);

            this.pnlHeaderLuoi.Dock = DockStyle.Top;
            this.pnlHeaderLuoi.Height = 46;
            this.pnlHeaderLuoi.BackColor = Color.White;
            this.pnlHeaderLuoi.BorderStyle = BorderStyle.FixedSingle;
            this.lblTieuDeLuoi.Dock = DockStyle.Fill;
            this.lblTieuDeLuoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblTieuDeLuoi.TextAlign = ContentAlignment.MiddleLeft;
            this.lblTieuDeLuoi.Padding = new Padding(10, 0, 0, 0);

            CauHinhChipBuoc(this.lblBuoc1, "1. GV Chốt", 545);
            CauHinhChipBuoc(this.lblBuoc2, "2. CNHP Tổng hợp", 645);
            CauHinhChipBuoc(this.lblBuoc3, "3. TBM Duyệt", 765);
            CauHinhChipBuoc(this.lblBuoc4, "4. BCN Công bố", 875);
            this.pnlHeaderLuoi.Controls.AddRange(new Control[] { lblTieuDeLuoi, lblBuoc1, lblBuoc2, lblBuoc3, lblBuoc4 });

            // Card Bảng điểm chi tiết
            this.pnlBangDiemCard.Dock = DockStyle.Top;
            this.pnlBangDiemCard.Height = 200;
            this.pnlBangDiemCard.BackColor = Color.White;
            this.pnlBangDiemCard.BorderStyle = BorderStyle.FixedSingle;
            this.lblBangDiemHeader.Dock = DockStyle.Top;
            this.lblBangDiemHeader.Height = 32;
            this.lblBangDiemHeader.Text = "BẢNG ĐIỂM CHI TIẾT - XEM TRƯỚC KHI CÔNG BỐ";
            this.lblBangDiemHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblBangDiemHeader.ForeColor = Color.FromArgb(30, 58, 138);
            this.lblBangDiemHeader.BackColor = Color.FromArgb(224, 242, 254);
            this.lblBangDiemHeader.TextAlign = ContentAlignment.MiddleLeft;
            this.lblBangDiemHeader.Padding = new Padding(10, 0, 0, 0);
            this.lblBangDiemTrong.Dock = DockStyle.Fill;
            this.lblBangDiemTrong.Text = "Chưa có dữ liệu điểm cho lớp này.";
            this.lblBangDiemTrong.TextAlign = ContentAlignment.MiddleCenter;
            this.lblBangDiemTrong.ForeColor = Color.Gray;
            this.dgvBangDiem.Dock = DockStyle.Fill;
            this.dgvBangDiem.Visible = false;
            this.pnlBangDiemCard.Controls.AddRange(new Control[] { dgvBangDiem, lblBangDiemTrong, lblBangDiemHeader });

            // Card Lịch sử duyệt điểm
            this.pnlLichSuCard.Dock = DockStyle.Top;
            this.pnlLichSuCard.Height = 185;
            this.pnlLichSuCard.BackColor = Color.White;
            this.pnlLichSuCard.BorderStyle = BorderStyle.FixedSingle;
            this.lblLichSuHeader.Dock = DockStyle.Top;
            this.lblLichSuHeader.Height = 32;
            this.lblLichSuHeader.Text = "Lịch sử duyệt điểm";
            this.lblLichSuHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblLichSuHeader.BackColor = Color.FromArgb(248, 250, 252);
            this.lblLichSuHeader.TextAlign = ContentAlignment.MiddleLeft;
            this.lblLichSuHeader.Padding = new Padding(10, 0, 0, 0);
            this.lblLichSuTrong.Dock = DockStyle.Fill;
            this.lblLichSuTrong.Text = "Chưa có lịch sử.";
            this.lblLichSuTrong.TextAlign = ContentAlignment.MiddleCenter;
            this.lblLichSuTrong.ForeColor = Color.Gray;
            this.dgvLichSu.Dock = DockStyle.Fill;
            this.dgvLichSu.Visible = false;
            this.pnlLichSuCard.Controls.AddRange(new Control[] { dgvLichSu, lblLichSuTrong, lblLichSuHeader });

            // Card Thao tác
            this.pnlThaoTacCard.Dock = DockStyle.Top;
            this.pnlThaoTacCard.Height = 76;
            this.pnlThaoTacCard.BackColor = Color.White;
            this.pnlThaoTacCard.BorderStyle = BorderStyle.FixedSingle;
            this.lblVaiTroThaoTac.Dock = DockStyle.Top;
            this.lblVaiTroThaoTac.Height = 30;
            this.lblVaiTroThaoTac.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblVaiTroThaoTac.BackColor = Color.FromArgb(241, 245, 249);
            this.lblVaiTroThaoTac.TextAlign = ContentAlignment.MiddleLeft;
            this.lblVaiTroThaoTac.Padding = new Padding(10, 0, 0, 0);
            this.lblThongBaoTrangThai.Dock = DockStyle.Fill;
            this.lblThongBaoTrangThai.Font = new Font("Segoe UI", 9F);
            this.lblThongBaoTrangThai.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblThongBaoTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            this.lblThongBaoTrangThai.Padding = new Padding(10, 0, 0, 0);
            this.pnlThaoTacCard.Controls.AddRange(new Control[] { lblThongBaoTrangThai, lblVaiTroThaoTac });

            var sp1 = new Panel { Dock = DockStyle.Top, Height = 12 };
            var sp2 = new Panel { Dock = DockStyle.Top, Height = 12 };
            var sp3 = new Panel { Dock = DockStyle.Top, Height = 12 };

            this.pnlScroll.Controls.AddRange(new Control[] {
                pnlThaoTacCard, sp3, pnlLichSuCard, sp2, pnlBangDiemCard, sp1, pnlHeaderLuoi
            });

            // form
            this.ClientSize = new Size(1020, 680);
            this.Controls.Add(this.pnlScroll);
            this.Controls.Add(this.gbxThaoTac);
            this.Controls.Add(this.panelTop);
            this.Name = "frmQuiDinhDiem";
            this.Text = "Qui Định Điểm & Ký Duyệt";
            this.StartPosition = FormStartPosition.CenterScreen;

            this.pnlScroll.ResumeLayout(false);
            this.pnlHeaderLuoi.ResumeLayout(false);
            this.pnlBangDiemCard.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.dgvBangDiem)).EndInit();
            this.pnlLichSuCard.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
            this.pnlThaoTacCard.ResumeLayout(false);
            this.panelTop.ResumeLayout(false); this.panelTop.PerformLayout();
            this.gbxThaoTac.ResumeLayout(false); this.gbxThaoTac.PerformLayout();
            this.ResumeLayout(false);
        }

        private static void CauHinhChipBuoc(Label lbl, string text, int left)
        {
            lbl.Text = text;
            lbl.Location = new Point(left, 10);
            lbl.Size = new Size(105, 24);
            lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbl.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lbl.TextAlign = ContentAlignment.MiddleCenter;
        }
        #endregion

        private Panel panelTop, pnlScroll, pnlHeaderLuoi, pnlBangDiemCard, pnlLichSuCard, pnlThaoTacCard;
        private Label lblTieuDeLuoi, lblBuoc1, lblBuoc2, lblBuoc3, lblBuoc4;
        private Label lblBangDiemHeader, lblBangDiemTrong, lblLichSuHeader, lblLichSuTrong;
        private Label lblVaiTroThaoTac, lblThongBaoTrangThai;
        private DataGridView dgvBangDiem, dgvLichSu;
        private GroupBox gbxThaoTac;
        private ComboBox cboLop;
        private Label labelLop, labelTrangThai, labelLyDo;
        private Button btnGVGui, btnTBMKy, btnBCNCongBo, btnTuChoi, btnXemChiTiet;
        private TextBox txtLyDo;
    }
}