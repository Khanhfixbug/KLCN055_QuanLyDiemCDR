namespace QuanLyCDR.Forms.Login
{
    partial class frmDangNhap
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlCard = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblChaoMung = new System.Windows.Forms.Label();
            this.pnlSeparator = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblDangNhap = new System.Windows.Forms.Label();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.txtTaiKhoan = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.chkHienMatKhau = new System.Windows.Forms.CheckBox();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.btnKiemTraKetNoi = new System.Windows.Forms.LinkLabel();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnThuNho = new System.Windows.Forms.Button();
            this.pnlCard.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // pnlCard
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Size = new System.Drawing.Size(840, 520);
            this.pnlCard.Location = new System.Drawing.Point(220, 100);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Controls.Add(this.pnlLeft);
            this.pnlCard.Controls.Add(this.pnlSeparator);
            this.pnlCard.Controls.Add(this.picLogo);
            this.pnlCard.Controls.Add(this.lblDangNhap);
            this.pnlCard.Controls.Add(this.lblTenDangNhap);
            this.pnlCard.Controls.Add(this.txtTaiKhoan);
            this.pnlCard.Controls.Add(this.lblMatKhau);
            this.pnlCard.Controls.Add(this.txtMatKhau);
            this.pnlCard.Controls.Add(this.chkHienMatKhau);
            this.pnlCard.Controls.Add(this.btnDangNhap);
            this.pnlCard.Controls.Add(this.btnKiemTraKetNoi);
            // pnlLeft + lblChaoMung
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Size = new System.Drawing.Size(420, 520);
            this.pnlLeft.Controls.Add(this.lblChaoMung);
            this.lblChaoMung.Location = new System.Drawing.Point(20, 220);
            this.lblChaoMung.Size = new System.Drawing.Size(380, 80);
            this.lblChaoMung.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblChaoMung.ForeColor = System.Drawing.Color.FromArgb(22, 73, 126);
            this.lblChaoMung.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblChaoMung.Text = "CHÀO MỪNG BẠN ĐẾN HỆ THỐNG\nTÍNH CHUẨN ĐẦU RA OBE";
            // pnlSeparator
            this.pnlSeparator.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlSeparator.Location = new System.Drawing.Point(420, 20);
            this.pnlSeparator.Size = new System.Drawing.Size(1, 480);
            // picLogo
            this.picLogo.Location = new System.Drawing.Point(545, 20);
            this.picLogo.Size = new System.Drawing.Size(170, 170);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.Name = "picLogo";
            // lblDangNhap
            this.lblDangNhap.Location = new System.Drawing.Point(490, 195);
            this.lblDangNhap.Size = new System.Drawing.Size(280, 32);
            this.lblDangNhap.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblDangNhap.ForeColor = System.Drawing.Color.FromArgb(22, 73, 126);
            this.lblDangNhap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDangNhap.Text = "ĐĂNG NHẬP";
            // lblTenDangNhap + txtTaiKhoan
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Location = new System.Drawing.Point(480, 235);
            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTenDangNhap.ForeColor = System.Drawing.Color.FromArgb(22, 73, 126);
            this.lblTenDangNhap.Text = "Tên đăng nhập";
            this.txtTaiKhoan.Location = new System.Drawing.Point(480, 258);
            this.txtTaiKhoan.Size = new System.Drawing.Size(300, 30);
            this.txtTaiKhoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10F);
            // lblMatKhau + txtMatKhau
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Location = new System.Drawing.Point(480, 300);
            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMatKhau.ForeColor = System.Drawing.Color.FromArgb(22, 73, 126);
            this.lblMatKhau.Text = "Mật khẩu";
            this.txtMatKhau.Location = new System.Drawing.Point(480, 323);
            this.txtMatKhau.Size = new System.Drawing.Size(300, 30);
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMatKhau.PasswordChar = '*';
            // chkHienMatKhau
            this.chkHienMatKhau.AutoSize = true;
            this.chkHienMatKhau.Location = new System.Drawing.Point(480, 358);
            this.chkHienMatKhau.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkHienMatKhau.ForeColor = System.Drawing.Color.Gray;
            this.chkHienMatKhau.Text = "Hiển thị mật khẩu";
            this.chkHienMatKhau.CheckedChanged += new System.EventHandler(this.chkHienMatKhau_CheckedChanged);
            // btnDangNhap
            this.btnDangNhap.Location = new System.Drawing.Point(480, 390);
            this.btnDangNhap.Size = new System.Drawing.Size(300, 42);
            this.btnDangNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangNhap.FlatAppearance.BorderSize = 0;
            this.btnDangNhap.BackColor = System.Drawing.Color.FromArgb(0, 174, 239);
            this.btnDangNhap.ForeColor = System.Drawing.Color.White;
            this.btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDangNhap.Text = "ĐĂNG NHẬP";
            this.btnDangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            // btnKiemTraKetNoi
            this.btnKiemTraKetNoi.AutoSize = true;
            this.btnKiemTraKetNoi.Location = new System.Drawing.Point(480, 448);
            this.btnKiemTraKetNoi.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnKiemTraKetNoi.LinkColor = System.Drawing.Color.Gray;
            this.btnKiemTraKetNoi.Text = "Kiểm tra kết nối CSDL";
            this.btnKiemTraKetNoi.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.btnKiemTraKetNoi_Click);
            // btnThoat
            this.btnThoat.Text = "X";
            this.btnThoat.Size = new System.Drawing.Size(36, 36);
            this.btnThoat.Location = new System.Drawing.Point(1230, 12);
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.FlatAppearance.BorderSize = 0;
            this.btnThoat.ForeColor = System.Drawing.Color.Red;
            this.btnThoat.BackColor = System.Drawing.Color.Transparent;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnThoat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // btnThuNho  👈 TỌA ĐỘ CỐ ĐỊNH, không tham chiếu btnThoat
            this.btnThuNho.Text = "–";
            this.btnThuNho.Size = new System.Drawing.Size(36, 36);
            this.btnThuNho.Location = new System.Drawing.Point(1190, 12);
            this.btnThuNho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThuNho.FlatAppearance.BorderSize = 0;
            this.btnThuNho.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(60, 255, 255, 255);
            this.btnThuNho.ForeColor = System.Drawing.Color.Black;
            this.btnThuNho.BackColor = System.Drawing.Color.Transparent;
            this.btnThuNho.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnThuNho.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnThuNho.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThuNho.Click += new System.EventHandler(this.btnThuNho_Click);
            // frmDangNhap
            this.AcceptButton = this.btnDangNhap;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "frmDangNhap";
            this.Text = "Đăng Nhập - Đảm Bảo Chất Lượng";
            this.Controls.Add(this.btnThuNho);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.pnlCard);
            this.pnlCard.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlCard, pnlLeft, pnlSeparator;
        private System.Windows.Forms.Label lblChaoMung, lblDangNhap, lblTenDangNhap, lblMatKhau;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.TextBox txtTaiKhoan, txtMatKhau;
        private System.Windows.Forms.CheckBox chkHienMatKhau;
        private System.Windows.Forms.Button btnDangNhap, btnThoat, btnThuNho;
        private System.Windows.Forms.LinkLabel btnKiemTraKetNoi;
    }
}