
namespace QuanLyCDR.Forms.OBE
{
    partial class frmTBM_ImportLopHocPhan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblBoMonHienTai = new System.Windows.Forms.Label();

            // CTĐT
            this.lblCTDT = new System.Windows.Forms.Label();
            this.cboCTDT = new System.Windows.Forms.ComboBox();

            // Chọn file
            this.btnChonFile = new System.Windows.Forms.Button();
            this.lblTenFile = new System.Windows.Forms.Label();

            // Học kỳ
            this.lblHocKy = new System.Windows.Forms.Label();
            this.cboHocKy = new System.Windows.Forms.ComboBox();

            this.lblThongKe = new System.Windows.Forms.Label();
            this.dgvPreview = new System.Windows.Forms.DataGridView();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnImport = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();

            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();

            // ===== PANEL TOP =====
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 190;
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlTop.Padding = new System.Windows.Forms.Padding(15);

            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblBoMonHienTai);

            this.pnlTop.Controls.Add(this.lblCTDT);
            this.pnlTop.Controls.Add(this.cboCTDT);

            this.pnlTop.Controls.Add(this.btnChonFile);
            this.pnlTop.Controls.Add(this.lblTenFile);

            this.pnlTop.Controls.Add(this.lblHocKy);
            this.pnlTop.Controls.Add(this.cboHocKy);

            this.pnlTop.Controls.Add(this.lblThongKe);

            // ===== TITLE =====
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.lblTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTitle.Text = "Import Danh Sách Lớp Học Phần";

            // ===== BỘ MÔN =====
            this.lblBoMonHienTai.AutoSize = true;
            this.lblBoMonHienTai.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBoMonHienTai.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblBoMonHienTai.Location = new System.Drawing.Point(15, 40);
            this.lblBoMonHienTai.Text = "Bộ môn: ...";

            // ===== CTĐT =====
            this.lblCTDT.AutoSize = true;
            this.lblCTDT.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCTDT.Location = new System.Drawing.Point(15, 78);
            this.lblCTDT.Text = "CTĐT:";

            this.cboCTDT.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCTDT.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboCTDT.Location = new System.Drawing.Point(65, 75);
            this.cboCTDT.Size = new System.Drawing.Size(340, 24);

            // ===== HỌC KỲ =====
            this.lblHocKy.AutoSize = true;
            this.lblHocKy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHocKy.Location = new System.Drawing.Point(480, 78);
            this.lblHocKy.Text = "Học kỳ:";

            this.cboHocKy.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocKy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboHocKy.Location = new System.Drawing.Point(545, 75);
            this.cboHocKy.Size = new System.Drawing.Size(200, 24);

            // ===== CHỌN FILE =====
            this.btnChonFile.Location = new System.Drawing.Point(15, 115);
            this.btnChonFile.Size = new System.Drawing.Size(150, 35);
            this.btnChonFile.Text = "Chọn file Excel";
            this.btnChonFile.UseVisualStyleBackColor = true;
            this.btnChonFile.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnChonFile.Click += new System.EventHandler(
                this.btnChonFile_Click);

            // ===== TÊN FILE =====
            this.lblTenFile.AutoSize = true;
            this.lblTenFile.Location = new System.Drawing.Point(180, 125);
            this.lblTenFile.Text = "(chưa chọn file)";
            this.lblTenFile.ForeColor = System.Drawing.Color.DimGray;

            // ===== THỐNG KÊ =====
            this.lblThongKe.AutoSize = true;
            this.lblThongKe.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblThongKe.ForeColor =
                System.Drawing.Color.FromArgb(25, 118, 210);
            this.lblThongKe.Location = new System.Drawing.Point(15, 155);
            this.lblThongKe.Text = "Chọn file để xem thống kê...";

            // ===== DATA GRID =====
            this.dgvPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPreview.ReadOnly = true;
            this.dgvPreview.AllowUserToAddRows = false;
            this.dgvPreview.AllowUserToDeleteRows = false;
            this.dgvPreview.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPreview.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPreview.BackgroundColor = System.Drawing.Color.White;
            this.dgvPreview.RowHeadersVisible = false;
            this.dgvPreview.CellFormatting +=
                new System.Windows.Forms.DataGridViewCellFormattingEventHandler(
                    this.dgvPreview_CellFormatting);

            // ===== PANEL BOTTOM =====
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Height = 60;
            this.pnlBottom.BackColor = System.Drawing.Color.WhiteSmoke;

            this.pnlBottom.Controls.Add(this.btnImport);
            this.pnlBottom.Controls.Add(this.btnDong);

            // ===== IMPORT =====
            this.btnImport.Location = new System.Drawing.Point(15, 12);
            this.btnImport.Size = new System.Drawing.Size(200, 36);
            this.btnImport.Text = "Import vào hệ thống";
            this.btnImport.BackColor =
                System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnImport.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnImport.Enabled = false;
            this.btnImport.Click += new System.EventHandler(
                this.btnImport_Click);

            // ===== ĐÓNG =====
            this.btnDong.Location = new System.Drawing.Point(230, 12);
            this.btnDong.Size = new System.Drawing.Size(100, 36);
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(
                this.btnDong_Click);

            // ===== FORM =====
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.dgvPreview);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);

            this.Name = "frmTBM_ImportLopHocPhan";
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Import Lớp Học Phần Từ File Excel";

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).EndInit();

            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblBoMonHienTai;

        // CTĐT
        private System.Windows.Forms.Label lblCTDT;
        private System.Windows.Forms.ComboBox cboCTDT;

        // Chọn file
        private System.Windows.Forms.Button btnChonFile;
        private System.Windows.Forms.Label lblTenFile;

        // Học kỳ
        private System.Windows.Forms.Label lblHocKy;
        private System.Windows.Forms.ComboBox cboHocKy;

        private System.Windows.Forms.Label lblThongKe;
        private System.Windows.Forms.DataGridView dgvPreview;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Button btnDong;
    }
}
