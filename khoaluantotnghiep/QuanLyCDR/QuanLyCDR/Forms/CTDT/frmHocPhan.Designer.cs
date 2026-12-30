using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.CTDT
{
    partial class frmHocPhan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvMain = new DataGridView();
            this.gbxEditor = new GroupBox();
            this.panelFilter = new Panel();

            // Thanh lọc (trên cùng)
            this.labelCTDT_HP = new Label(); this.cboCTDT_HP = new ComboBox();
            this.chkChiHienCotLoi = new CheckBox();
            this.labelLocBoMon = new Label(); this.cboLocBoMon = new ComboBox();
            this.labelLocTen = new Label(); this.txtLocTen = new TextBox();
            this.btnXoaLoc = new Button();

            // Cột trái
            this.labelMaHP = new Label(); this.txtMaHP = new TextBox();
            this.labelTenHP = new Label(); this.txtTenHP = new TextBox();
            this.labelSoTinChi = new Label(); this.txtSoTinChi = new TextBox();
            this.labelTinChiLT = new Label(); this.txtTinChiLT = new TextBox();
            this.labelTinChiTH = new Label(); this.txtTinChiTH = new TextBox();
            this.labelKhoaQLHP = new Label(); this.cboKhoaQLHP = new ComboBox();
            this.chkCotLoi = new CheckBox();

            // Cột phải
            this.labelMaTuQuan = new Label(); this.txtMaTuQuan = new TextBox();
            this.labelBoMon = new Label(); this.cboBoMon = new ComboBox();
            this.labelKhoiKT = new Label(); this.cboKhoiKT = new ComboBox();
            this.labelLoaiHP = new Label(); this.cboLoaiHP = new ComboBox();
            this.labelThuTu = new Label(); this.nudThuTu = new NumericUpDown();

            // Buttons
            this.btnThem = new Button(); this.btnSua = new Button(); this.btnXoa = new Button();
            this.btnLamMoi = new Button(); this.btnImportExcel = new Button();
            this.btnGuiYeuCau = new Button(); this.btnXemYeuCau = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudThuTu)).BeginInit();
            this.panelFilter.SuspendLayout();
            this.gbxEditor.SuspendLayout();
            this.SuspendLayout();

            // ===== PANEL FILTER (trên cùng) =====
            this.panelFilter.Controls.Add(this.labelCTDT_HP);
            this.panelFilter.Controls.Add(this.cboCTDT_HP);
            this.panelFilter.Controls.Add(this.chkChiHienCotLoi);
            this.panelFilter.Controls.Add(this.labelLocBoMon);
            this.panelFilter.Controls.Add(this.cboLocBoMon);
            this.panelFilter.Controls.Add(this.labelLocTen);
            this.panelFilter.Controls.Add(this.txtLocTen);
            this.panelFilter.Controls.Add(this.btnXoaLoc);
            this.panelFilter.Dock = DockStyle.Top;
            this.panelFilter.Height = 40;

            this.labelCTDT_HP.AutoSize = true;
            this.labelCTDT_HP.Location = new Point(12, 13);
            this.labelCTDT_HP.Text = "Chương trình ĐT:";

            this.cboCTDT_HP.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboCTDT_HP.Location = new Point(125, 9);
            this.cboCTDT_HP.Size = new Size(300, 24);

            this.chkChiHienCotLoi.AutoSize = true;
            this.chkChiHienCotLoi.Location = new Point(440, 11);
            this.chkChiHienCotLoi.Text = "Chỉ hiện HP cốt lõi";
            this.chkChiHienCotLoi.CheckedChanged += new System.EventHandler(this.chkChiHienCotLoi_CheckedChanged);

            this.labelLocBoMon.AutoSize = true; this.labelLocBoMon.Location = new Point(590, 13); this.labelLocBoMon.Text = "Lọc bộ môn:";
            this.cboLocBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLocBoMon.Location = new Point(675, 9); this.cboLocBoMon.Size = new Size(200, 24);
            this.cboLocBoMon.SelectedIndexChanged += new System.EventHandler(this.cboLocBoMon_SelectedIndexChanged);

            this.labelLocTen.AutoSize = true; this.labelLocTen.Location = new Point(890, 13); this.labelLocTen.Text = "Tìm tên/mã:";
            this.txtLocTen.Location = new Point(970, 9); this.txtLocTen.Size = new Size(160, 22);
            this.txtLocTen.TextChanged += new System.EventHandler(this.txtLocTen_TextChanged);

            this.btnXoaLoc.Location = new Point(1140, 7); this.btnXoaLoc.Size = new Size(90, 26); this.btnXoaLoc.Text = "Xóa lọc";
            this.btnXoaLoc.UseVisualStyleBackColor = true;
            this.btnXoaLoc.Click += new System.EventHandler(this.btnXoaLoc_Click);

            // ===== DataGridView =====
            this.dgvMain.AllowUserToAddRows = false;
            this.dgvMain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMain.Dock = DockStyle.Top;
            this.dgvMain.Location = new Point(0, 40);
            this.dgvMain.Name = "dgvMain";
            this.dgvMain.ReadOnly = true;
            this.dgvMain.RowHeadersWidth = 51;
            this.dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMain.Size = new Size(1250, 320);
            this.dgvMain.TabIndex = 0;
            this.dgvMain.SelectionChanged += new System.EventHandler(this.dgvMain_SelectionChanged);
            this.dgvMain.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvMain_CellDoubleClick);

            // ===== GroupBox Editor =====
            this.gbxEditor.Controls.Add(this.labelMaHP); this.gbxEditor.Controls.Add(this.txtMaHP);
            this.gbxEditor.Controls.Add(this.labelTenHP); this.gbxEditor.Controls.Add(this.txtTenHP);
            this.gbxEditor.Controls.Add(this.labelSoTinChi); this.gbxEditor.Controls.Add(this.txtSoTinChi);
            this.gbxEditor.Controls.Add(this.labelTinChiLT); this.gbxEditor.Controls.Add(this.txtTinChiLT);
            this.gbxEditor.Controls.Add(this.labelTinChiTH); this.gbxEditor.Controls.Add(this.txtTinChiTH);
            this.gbxEditor.Controls.Add(this.labelKhoaQLHP); this.gbxEditor.Controls.Add(this.cboKhoaQLHP);
            this.gbxEditor.Controls.Add(this.labelMaTuQuan); this.gbxEditor.Controls.Add(this.txtMaTuQuan);
            this.gbxEditor.Controls.Add(this.labelBoMon); this.gbxEditor.Controls.Add(this.cboBoMon);
            this.gbxEditor.Controls.Add(this.labelKhoiKT); this.gbxEditor.Controls.Add(this.cboKhoiKT);
            this.gbxEditor.Controls.Add(this.labelLoaiHP); this.gbxEditor.Controls.Add(this.cboLoaiHP);
            this.gbxEditor.Controls.Add(this.labelThuTu); this.gbxEditor.Controls.Add(this.nudThuTu);
            this.gbxEditor.Controls.Add(this.chkCotLoi);
            this.gbxEditor.Controls.Add(this.btnThem); this.gbxEditor.Controls.Add(this.btnSua);
            this.gbxEditor.Controls.Add(this.btnXoa); this.gbxEditor.Controls.Add(this.btnLamMoi);
            this.gbxEditor.Controls.Add(this.btnImportExcel);
            this.gbxEditor.Controls.Add(this.btnGuiYeuCau);
            this.gbxEditor.Controls.Add(this.btnXemYeuCau);
            this.gbxEditor.Dock = DockStyle.Fill;
            this.gbxEditor.Name = "gbxEditor";
            this.gbxEditor.TabStop = false;
            this.gbxEditor.Text = "Chỉnh sửa Học phần";

            // ===== CỘT TRÁI =====
            this.labelMaHP.AutoSize = true; this.labelMaHP.Location = new Point(20, 30); this.labelMaHP.Text = "Mã học phần:";
            this.txtMaHP.Location = new Point(170, 27); this.txtMaHP.Size = new Size(200, 22);

            this.labelTenHP.AutoSize = true; this.labelTenHP.Location = new Point(20, 65); this.labelTenHP.Text = "Tên học phần:";
            this.txtTenHP.Location = new Point(170, 62); this.txtTenHP.Size = new Size(350, 22);

            this.labelSoTinChi.AutoSize = true; this.labelSoTinChi.Location = new Point(20, 100); this.labelSoTinChi.Text = "Số tín chỉ:";
            this.txtSoTinChi.Location = new Point(170, 97); this.txtSoTinChi.Size = new Size(70, 22);
            this.txtSoTinChi.TextChanged += new System.EventHandler(this.txtSoTinChi_TextChanged);

            this.labelTinChiLT.AutoSize = true; this.labelTinChiLT.Location = new Point(260, 100); this.labelTinChiLT.Text = "TC LT:";
            this.txtTinChiLT.Location = new Point(320, 97); this.txtTinChiLT.Size = new Size(60, 22);
            this.txtTinChiLT.TextChanged += new System.EventHandler(this.txtTinChiLT_TextChanged);

            this.labelTinChiTH.AutoSize = true; this.labelTinChiTH.Location = new Point(390, 100); this.labelTinChiTH.Text = "TC TH:";
            this.txtTinChiTH.Location = new Point(450, 97); this.txtTinChiTH.Size = new Size(60, 22);
            this.txtTinChiTH.TextChanged += new System.EventHandler(this.txtTinChiTH_TextChanged);

            this.labelKhoaQLHP.AutoSize = true; this.labelKhoaQLHP.Location = new Point(20, 135); this.labelKhoaQLHP.Text = "Khoa quản lý:";
            this.cboKhoaQLHP.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboKhoaQLHP.Location = new Point(170, 132); this.cboKhoaQLHP.Size = new Size(250, 24);

            this.chkCotLoi.AutoSize = true;
            this.chkCotLoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.chkCotLoi.ForeColor = Color.DarkRed;
            this.chkCotLoi.Location = new Point(20, 172);
            this.chkCotLoi.Text = "Học phần cốt lõi";

            // ===== CỘT PHẢI =====
            this.labelMaTuQuan.AutoSize = true; this.labelMaTuQuan.Location = new Point(600, 30); this.labelMaTuQuan.Text = "Mã tự quản:";
            this.txtMaTuQuan.Location = new Point(720, 27); this.txtMaTuQuan.Size = new Size(150, 22);

            this.labelBoMon.AutoSize = true; this.labelBoMon.Location = new Point(600, 65); this.labelBoMon.Text = "Bộ môn:";
            this.cboBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboBoMon.Location = new Point(720, 62); this.cboBoMon.Size = new Size(280, 24);

            this.labelKhoiKT.AutoSize = true; this.labelKhoiKT.Location = new Point(600, 100); this.labelKhoiKT.Text = "Khối KT:";
            this.cboKhoiKT.DropDownStyle = ComboBoxStyle.DropDown;
            this.cboKhoiKT.Location = new Point(720, 97); this.cboKhoiKT.Size = new Size(250, 24);
            this.cboKhoiKT.Items.AddRange(new object[] { "Đại cương", "Cơ sở ngành", "Chuyên ngành", "Thực tập/TN" });

            this.labelLoaiHP.AutoSize = true; this.labelLoaiHP.Location = new Point(600, 135); this.labelLoaiHP.Text = "Loại HP:";
            this.cboLoaiHP.DropDownStyle = ComboBoxStyle.DropDown;
            this.cboLoaiHP.Location = new Point(720, 132); this.cboLoaiHP.Size = new Size(250, 24);
            this.cboLoaiHP.Items.AddRange(new object[] { "Bắt buộc", "Tự chọn" });

            this.labelThuTu.AutoSize = true; this.labelThuTu.Location = new Point(600, 170); this.labelThuTu.Text = "Thứ tự:";
            this.nudThuTu.Location = new Point(720, 167); this.nudThuTu.Size = new Size(80, 22);
            this.nudThuTu.Minimum = 0; this.nudThuTu.Maximum = 999; this.nudThuTu.Value = 1;

            // ===== HÀNG NÚT 1 =====
            this.btnThem.Location = new Point(170, 215); this.btnThem.Size = new Size(90, 32); this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.Location = new Point(270, 215); this.btnSua.Size = new Size(90, 32); this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.Location = new Point(370, 215); this.btnXoa.Size = new Size(90, 32); this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.Location = new Point(470, 215); this.btnLamMoi.Size = new Size(90, 32); this.btnLamMoi.Text = "Làm Mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.btnImportExcel.BackColor = Color.FromArgb(220, 235, 250);
            this.btnImportExcel.Location = new Point(570, 215); this.btnImportExcel.Size = new Size(120, 32); this.btnImportExcel.Text = "Import";
            this.btnImportExcel.UseVisualStyleBackColor = false;
            this.btnImportExcel.Click += new System.EventHandler(this.btnImportExcel_Click);

            // ===== HÀNG NÚT 2 =====
            this.btnGuiYeuCau.BackColor = Color.LightYellow;
            this.btnGuiYeuCau.FlatStyle = FlatStyle.Flat;
            this.btnGuiYeuCau.Location = new Point(170, 262); this.btnGuiYeuCau.Size = new Size(160, 32);
            this.btnGuiYeuCau.Text = "Gửi yêu cầu sửa";
            this.btnGuiYeuCau.Click += new System.EventHandler(this.BtnGuiYeuCau_Click);

            this.btnXemYeuCau.BackColor = Color.LightBlue;
            this.btnXemYeuCau.FlatStyle = FlatStyle.Flat;
            this.btnXemYeuCau.Location = new Point(340, 262); this.btnXemYeuCau.Size = new Size(170, 32);
            this.btnXemYeuCau.Text = "Danh sách yêu cầu thay đổi";
            this.btnXemYeuCau.Click += new System.EventHandler(this.BtnXemYeuCau_Click);

            // ===== FORM =====
            this.ClientSize = new Size(1250, 680);
            this.Controls.Add(this.gbxEditor);
            this.Controls.Add(this.dgvMain);
            this.Controls.Add(this.panelFilter);
            this.Name = "frmHocPhan";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Danh Sách Học Phần";

            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudThuTu)).EndInit();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.gbxEditor.ResumeLayout(false);
            this.gbxEditor.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvMain;
        private GroupBox gbxEditor;
        private Panel panelFilter;
        private CheckBox chkChiHienCotLoi;
        private Label labelLocBoMon, labelLocTen, labelCTDT_HP;
        private ComboBox cboLocBoMon, cboCTDT_HP;
        private TextBox txtLocTen;
        private Button btnXoaLoc;

        private Label labelMaHP, labelTenHP, labelSoTinChi, labelTinChiLT, labelTinChiTH;
        private TextBox txtMaHP, txtTenHP, txtSoTinChi, txtTinChiLT, txtTinChiTH;

        private Label labelMaTuQuan, labelBoMon, labelKhoiKT, labelLoaiHP, labelThuTu, labelKhoaQLHP;
        private TextBox txtMaTuQuan;
        private ComboBox cboBoMon, cboKhoiKT, cboLoaiHP, cboKhoaQLHP;
        private NumericUpDown nudThuTu;
        private CheckBox chkCotLoi;

        private Button btnThem, btnSua, btnXoa, btnLamMoi, btnImportExcel;
        private Button btnGuiYeuCau, btnXemYeuCau;
    }
}