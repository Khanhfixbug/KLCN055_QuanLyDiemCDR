using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.OBE
{
    partial class frmDuyetDeCuong
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.splitContainer = new SplitContainer();
            this.panelFilter = new Panel();
            this.lblFilter = new Label(); this.cboTrangThai = new ComboBox();
            this.lblBoMon = new Label(); this.cboBoMon = new ComboBox();
            this.lblHocKy = new Label(); this.cboApDungHK = new ComboBox();
            this.dgvDanhSach = new DataGridView();

            this.pnlChiTietScroll = new Panel();
            this.pnlAlert = new Panel();
            this.lblGhiChuTuChoi = new Label();

            this.pnlSec1 = new Panel();
            this.lblSec1Title = new Label();
            this.gridInfo = new DataGridView();

            this.pnlSec2 = new Panel();
            this.lblSec2Title = new Label();
            this.dgvCLO = new DataGridView();
            this.lblCLOTrong = new Label();

            this.pnlSec3 = new Panel();
            this.lblSec3Title = new Label();
            this.dgvChuong = new DataGridView();
            this.lblChuongTrong = new Label();

            this.pnlSec4 = new Panel();
            this.lblSec4Title = new Label();
            this.dgvPhuongPhap = new DataGridView();
            this.lblPPTrong = new Label();

            this.pnlSec5 = new Panel();
            this.lblSec5Title = new Label();
            this.dgvTaiLieu = new DataGridView();
            this.lblTaiLieuTrong = new Label();

            this.pnlSec6 = new Panel();
            this.lblSec6Title = new Label();
            this.lblDanhGiaNote = new Label();
            this.dgvDanhGia = new DataGridView();
            this.lblDanhGiaTrong = new Label();

            this.pnlSec7 = new Panel();
            this.lblSec7Title = new Label();
            this.lblLichSuTomTat = new Label();
            this.dgvLichSu = new DataGridView();
            this.lblLichSuTrong = new Label();

            this.gbxAction = new GroupBox();
            this.lblLyDo = new Label(); this.txtLyDo = new TextBox();
            this.lblGhiChu = new Label(); this.txtGhiChu = new TextBox();
            this.btnDuyet = new Button(); this.btnTuChoi = new Button();
            this.btnGuiLenBCN = new Button(); this.btnTraVeCNHP = new Button();
            this.btnLamMoi = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout(); this.splitContainer.Panel2.SuspendLayout(); this.splitContainer.SuspendLayout();
            this.panelFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).BeginInit();
            this.pnlChiTietScroll.SuspendLayout();
            this.pnlAlert.SuspendLayout();
            this.pnlSec1.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.gridInfo)).BeginInit();
            this.pnlSec2.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgvCLO)).BeginInit();
            this.pnlSec3.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgvChuong)).BeginInit();
            this.pnlSec4.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgvPhuongPhap)).BeginInit();
            this.pnlSec5.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgvTaiLieu)).BeginInit();
            this.pnlSec6.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgvDanhGia)).BeginInit();
            this.pnlSec7.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
            this.gbxAction.SuspendLayout();
            this.SuspendLayout();

            // panelFilter
            this.panelFilter.Dock = DockStyle.Top; this.panelFilter.Height = 44;
            this.panelFilter.BackColor = Color.FromArgb(245, 247, 250);
            this.panelFilter.Controls.Add(this.lblFilter); this.panelFilter.Controls.Add(this.cboTrangThai);
            this.panelFilter.Controls.Add(this.lblBoMon); this.panelFilter.Controls.Add(this.cboBoMon);
            this.panelFilter.Controls.Add(this.lblHocKy); this.panelFilter.Controls.Add(this.cboApDungHK);

            this.lblFilter.AutoSize = true; this.lblFilter.Location = new Point(15, 12); this.lblFilter.Text = "Trạng thái:";
            this.cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboTrangThai.Location = new Point(90, 9); this.cboTrangThai.Size = new Size(135, 24);

            this.lblBoMon.AutoSize = true; this.lblBoMon.Location = new Point(240, 12); this.lblBoMon.Text = "Bộ môn:";
            this.cboBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboBoMon.Location = new Point(300, 9); this.cboBoMon.Size = new Size(205, 24);

            this.lblHocKy.AutoSize = true; this.lblHocKy.Location = new Point(520, 12); this.lblHocKy.Text = "Học kỳ áp dụng:";
            this.cboApDungHK.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboApDungHK.Location = new Point(630, 9); this.cboApDungHK.Size = new Size(210, 24);

            // dgvDanhSach
            this.dgvDanhSach.Dock = DockStyle.Fill; this.dgvDanhSach.ReadOnly = true;
            this.dgvDanhSach.AllowUserToAddRows = false;
            this.dgvDanhSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSach.MultiSelect = false;
            this.dgvDanhSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgvDanhSach.RowHeadersVisible = false; this.dgvDanhSach.BackgroundColor = Color.White;
            this.splitContainer.Panel1.Controls.Add(this.dgvDanhSach);
            this.splitContainer.Panel1.Controls.Add(this.panelFilter);

            // pnlChiTietScroll
            this.pnlChiTietScroll.Dock = DockStyle.Fill;
            this.pnlChiTietScroll.AutoScroll = true;
            this.pnlChiTietScroll.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlChiTietScroll.Resize += (s, e) => SapXepCacKhoiChiTiet();

            // Alert banner
            this.pnlAlert.Visible = false;
            this.lblGhiChuTuChoi.AutoSize = false;
            this.lblGhiChuTuChoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.pnlAlert.Controls.Add(this.lblGhiChuTuChoi);

            CauHinhTieuDeKhoi(this.lblSec1Title, "1. THÔNG TIN CHUNG");
            this.gridInfo.ColumnCount = 4;
            this.gridInfo.ReadOnly = true;
            this.gridInfo.AllowUserToAddRows = false;
            this.gridInfo.AllowUserToDeleteRows = false;
            this.gridInfo.RowHeadersVisible = false;
            this.gridInfo.ColumnHeadersVisible = false;
            this.gridInfo.ScrollBars = ScrollBars.None;
            this.gridInfo.BackgroundColor = Color.White;
            this.gridInfo.BorderStyle = BorderStyle.FixedSingle;
            this.gridInfo.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            this.gridInfo.GridColor = Color.FromArgb(222, 226, 230);
            this.gridInfo.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            this.gridInfo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.gridInfo.Columns[0].Width = 210;
            this.gridInfo.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.gridInfo.Columns[2].Width = 190;
            this.gridInfo.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.gridInfo.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (e.ColumnIndex == 0 || e.ColumnIndex == 2)
                {
                    e.CellStyle.BackColor = Color.FromArgb(241, 245, 249);
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    e.CellStyle.ForeColor = Color.FromArgb(30, 41, 59);
                }
                else if (e.RowIndex == 3 && e.ColumnIndex == 1)
                {
                    e.CellStyle.BackColor = Color.FromArgb(243, 232, 255);
                    e.CellStyle.ForeColor = Color.FromArgb(107, 33, 168);
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.BackColor = Color.White;
                    e.CellStyle.ForeColor = Color.FromArgb(15, 23, 42);
                }
            };
            this.pnlSec1.Controls.Add(this.lblSec1Title);
            this.pnlSec1.Controls.Add(this.gridInfo);

            CauHinhTieuDeKhoi(this.lblSec2Title, "2. Chuẩn đầu ra CLO + ánh xạ PLO");
            CauHinhNhanTrong(this.lblCLOTrong, "Chưa có dữ liệu CLO.");
            this.pnlSec2.Controls.AddRange(new Control[] { this.lblSec2Title, this.dgvCLO, this.lblCLOTrong });

            CauHinhTieuDeKhoi(this.lblSec3Title, "3. Chương học");
            CauHinhNhanTrong(this.lblChuongTrong, "Chưa có chương học.");
            this.pnlSec3.Controls.AddRange(new Control[] { this.lblSec3Title, this.dgvChuong, this.lblChuongTrong });

            CauHinhTieuDeKhoi(this.lblSec4Title, "4. Phương pháp dạy & học");
            CauHinhNhanTrong(this.lblPPTrong, "Chưa có phương pháp dạy & học.");
            this.pnlSec4.Controls.AddRange(new Control[] { this.lblSec4Title, this.dgvPhuongPhap, this.lblPPTrong });

            CauHinhTieuDeKhoi(this.lblSec5Title, "5. Tài liệu học liệu");
            CauHinhNhanTrong(this.lblTaiLieuTrong, "Chưa có tài liệu học liệu.");
            this.pnlSec5.Controls.AddRange(new Control[] { this.lblSec5Title, this.dgvTaiLieu, this.lblTaiLieuTrong });

            CauHinhTieuDeKhoi(this.lblSec6Title, "6. Kế hoạch đánh giá");
            this.lblDanhGiaNote.Text = "Tỷ lệ nhóm được tính một lần cho cả nhóm, không cộng lại theo số bài kiểm tra.";
            this.lblDanhGiaNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            this.lblDanhGiaNote.ForeColor = Color.DimGray;
            CauHinhNhanTrong(this.lblDanhGiaTrong, "Chưa có kế hoạch đánh giá.");
            this.pnlSec6.Controls.AddRange(new Control[] { this.lblSec6Title, this.lblDanhGiaNote, this.dgvDanhGia, this.lblDanhGiaTrong });

            CauHinhTieuDeKhoi(this.lblSec7Title, "7. Lịch sử duyệt / từ chối");
            this.lblLichSuTomTat.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            this.lblLichSuTomTat.ForeColor = Color.DarkSlateGray;
            CauHinhNhanTrong(this.lblLichSuTrong, "Chưa có lịch sử.");
            this.pnlSec7.Controls.AddRange(new Control[] { this.lblSec7Title, this.lblLichSuTomTat, this.dgvLichSu, this.lblLichSuTrong });

            this.pnlChiTietScroll.Controls.AddRange(new Control[]
            {
                this.pnlAlert, this.pnlSec1, this.pnlSec2, this.pnlSec3,
                this.pnlSec4, this.pnlSec5, this.pnlSec6, this.pnlSec7
            });

            // gbxAction
            this.gbxAction.Text = "Thao tác";
            this.gbxAction.Dock = DockStyle.Bottom; this.gbxAction.Height = 136;
            this.gbxAction.Controls.Add(this.lblLyDo); this.gbxAction.Controls.Add(this.txtLyDo);
            this.gbxAction.Controls.Add(this.lblGhiChu); this.gbxAction.Controls.Add(this.txtGhiChu);
            this.gbxAction.Controls.Add(this.btnDuyet); this.gbxAction.Controls.Add(this.btnTuChoi);
            this.gbxAction.Controls.Add(this.btnGuiLenBCN); this.gbxAction.Controls.Add(this.btnTraVeCNHP);
            this.gbxAction.Controls.Add(this.btnLamMoi);

            this.lblLyDo.AutoSize = true; this.lblLyDo.Location = new Point(20, 26); this.lblLyDo.Text = "Lý do từ chối:";
            this.txtLyDo.Location = new Point(140, 23); this.txtLyDo.Size = new Size(900, 22);
            this.txtLyDo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblGhiChu.AutoSize = true; this.lblGhiChu.Location = new Point(20, 58); this.lblGhiChu.Text = "Ghi chú duyệt:";
            this.txtGhiChu.Location = new Point(140, 55); this.txtGhiChu.Size = new Size(900, 22);
            this.txtGhiChu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.btnDuyet.Location = new Point(20, 90); this.btnDuyet.Size = new Size(140, 34);
            this.btnDuyet.Text = "DUYỆT"; this.btnDuyet.BackColor = Color.FromArgb(200, 230, 201); this.btnDuyet.UseVisualStyleBackColor = false;
            this.btnTuChoi.Location = new Point(170, 90); this.btnTuChoi.Size = new Size(140, 34);
            this.btnTuChoi.Text = "TỪ CHỐI"; this.btnTuChoi.BackColor = Color.FromArgb(255, 205, 205); this.btnTuChoi.UseVisualStyleBackColor = false;
            this.btnGuiLenBCN.Location = new Point(320, 90); this.btnGuiLenBCN.Size = new Size(180, 34);
            this.btnGuiLenBCN.Text = "GỬI LÊN BCN KHOA"; this.btnGuiLenBCN.BackColor = Color.FromArgb(200, 220, 255); this.btnGuiLenBCN.UseVisualStyleBackColor = false;
            this.btnGuiLenBCN.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnTraVeCNHP.Location = new Point(510, 90); this.btnTraVeCNHP.Size = new Size(220, 34);
            this.btnTraVeCNHP.Text = "TRẢ VỀ CNHP"; this.btnTraVeCNHP.BackColor = Color.FromArgb(255, 220, 200); this.btnTraVeCNHP.UseVisualStyleBackColor = false;
            this.btnTraVeCNHP.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnLamMoi.Location = new Point(740, 90); this.btnLamMoi.Size = new Size(110, 34);
            this.btnLamMoi.Text = "Làm mới";

            // split + form
            this.splitContainer.Panel2.Controls.Add(this.pnlChiTietScroll);
            this.splitContainer.Dock = DockStyle.Fill;
            this.splitContainer.Orientation = Orientation.Horizontal;
            this.ClientSize = new Size(1280, 820);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.gbxAction);
            this.Name = "frmDuyetDeCuong";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Chi tiết đề cương học phần & Duyệt đề cương";

            // sự kiện
            this.Load += new System.EventHandler(this.frmDuyetDeCuong_Load);
            this.cboTrangThai.SelectedIndexChanged += new System.EventHandler(this.cboTrangThai_SelectedIndexChanged);
            this.cboBoMon.SelectedIndexChanged += new System.EventHandler(this.cboBoMon_SelectedIndexChanged);
            this.dgvDanhSach.SelectionChanged += new System.EventHandler(this.dgvDanhSach_SelectionChanged);
            this.dgvDanhSach.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgvDanhSach_CellFormatting);
            this.dgvLichSu.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgvLichSu_CellFormatting);
            this.btnDuyet.Click += new System.EventHandler(this.btnDuyet_Click);
            this.btnTuChoi.Click += new System.EventHandler(this.btnTuChoi_Click);
            this.btnGuiLenBCN.Click += new System.EventHandler(this.btnGuiLenBCN_Click);
            this.btnTraVeCNHP.Click += new System.EventHandler(this.btnTraVeCNHP_Click);
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.panelFilter.ResumeLayout(false); this.panelFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).EndInit();
            this.pnlAlert.ResumeLayout(false);
            this.pnlSec1.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.gridInfo)).EndInit();
            this.pnlSec2.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.dgvCLO)).EndInit();
            this.pnlSec3.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.dgvChuong)).EndInit();
            this.pnlSec4.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.dgvPhuongPhap)).EndInit();
            this.pnlSec5.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.dgvTaiLieu)).EndInit();
            this.pnlSec6.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.dgvDanhGia)).EndInit();
            this.pnlSec7.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
            this.pnlChiTietScroll.ResumeLayout(false);
            this.gbxAction.ResumeLayout(false); this.gbxAction.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private static void CauHinhTieuDeKhoi(Label lbl, string text)
        {
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(30, 41, 59);
            lbl.BackColor = Color.FromArgb(226, 232, 240);
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.Padding = new Padding(8, 0, 0, 0);
        }

        private static void CauHinhNhanTrong(Label lbl, string text)
        {
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lbl.ForeColor = Color.Gray;
            lbl.BackColor = Color.White;
            lbl.BorderStyle = BorderStyle.FixedSingle;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
        }
        #endregion

        private readonly TextBox txtTenMonAn = new TextBox();
        private SplitContainer splitContainer;
        private Panel panelFilter;
        private Label lblFilter, lblHocKy, lblBoMon;
        private ComboBox cboTrangThai, cboApDungHK, cboBoMon;
        private DataGridView dgvDanhSach;

        private Panel pnlChiTietScroll, pnlAlert;
        private Panel pnlSec1, pnlSec2, pnlSec3, pnlSec4, pnlSec5, pnlSec6, pnlSec7;
        private Label lblSec1Title, lblSec2Title, lblSec3Title, lblSec4Title, lblSec5Title, lblSec6Title, lblSec7Title;
        private Label lblGhiChuTuChoi, lblLichSuTomTat, lblDanhGiaNote;
        private Label lblCLOTrong, lblChuongTrong, lblPPTrong, lblTaiLieuTrong, lblDanhGiaTrong, lblLichSuTrong;
        private DataGridView gridInfo, dgvCLO, dgvChuong, dgvPhuongPhap, dgvTaiLieu, dgvDanhGia, dgvLichSu;

        private GroupBox gbxAction;
        private Label lblLyDo, lblGhiChu;
        private TextBox txtLyDo, txtGhiChu;
        private Button btnDuyet, btnTuChoi, btnLamMoi;
        private Button btnGuiLenBCN, btnTraVeCNHP;
    }
}