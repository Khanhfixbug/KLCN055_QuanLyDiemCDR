using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.CTDT
{
    partial class frmChuongTrinh
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.dgvMain = new DataGridView();
            this.gbxEditor = new GroupBox();
            this.labelMaCT = new Label(); this.txtMaCT = new TextBox();
            this.labelTenCT = new Label(); this.txtTenCT = new TextBox();
            this.labelKhoaCT = new Label(); this.cboKhoaCT = new ComboBox();
            this.labelNamBatDau = new Label(); this.txtNamBatDau = new TextBox();
            this.btnThem = new Button(); this.btnSua = new Button();
            this.btnXoa = new Button(); this.btnLamMoi = new Button(); this.btnImport = new Button();
            this.btnHocPhan = new Button(); this.btnMaTranPLO = new Button();
            this.btnQuyDinhCLO = new Button(); this.btnYeuCau = new Button();
            this.btnKhoa = new Button();
            this.gbxEditor.Controls.Add(this.btnKhoa);

            this.btnKhoa.Location = new Point(460, 180);
            this.btnKhoa.Size = new Size(120, 34);
            this.btnKhoa.Text = "Khóa CTĐT";
            this.btnKhoa.BackColor = Color.LightCoral;
            this.btnKhoa.UseVisualStyleBackColor = false;
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            this.gbxEditor.SuspendLayout();
            this.SuspendLayout();

            // dgvMain
            this.dgvMain.AllowUserToAddRows = false;
            this.dgvMain.ReadOnly = true;
            this.dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMain.BackgroundColor = Color.White;
            this.dgvMain.Dock = DockStyle.Top;
            this.dgvMain.Height = 360;
            this.dgvMain.Name = "dgvMain";

            // gbxEditor
            this.gbxEditor.Dock = DockStyle.Fill;
            this.gbxEditor.TabStop = false;
            this.gbxEditor.Text = "Chỉnh sửa Chương Trình Đào Tạo";
            this.gbxEditor.Controls.Add(this.labelMaCT); this.gbxEditor.Controls.Add(this.txtMaCT);
            this.gbxEditor.Controls.Add(this.labelTenCT); this.gbxEditor.Controls.Add(this.txtTenCT);
            this.gbxEditor.Controls.Add(this.labelKhoaCT); this.gbxEditor.Controls.Add(this.cboKhoaCT);
            this.gbxEditor.Controls.Add(this.labelNamBatDau); this.gbxEditor.Controls.Add(this.txtNamBatDau);
            this.gbxEditor.Controls.Add(this.btnThem); this.gbxEditor.Controls.Add(this.btnSua);
            this.gbxEditor.Controls.Add(this.btnXoa); this.gbxEditor.Controls.Add(this.btnLamMoi);
            this.gbxEditor.Controls.Add(this.btnImport);
            this.gbxEditor.Controls.Add(this.btnHocPhan); this.gbxEditor.Controls.Add(this.btnMaTranPLO);
            this.gbxEditor.Controls.Add(this.btnQuyDinhCLO); this.gbxEditor.Controls.Add(this.btnYeuCau);

            this.labelMaCT.AutoSize = true; this.labelMaCT.Location = new Point(20, 30); this.labelMaCT.Text = "Mã CTĐT:";
            this.txtMaCT.Location = new Point(150, 27); this.txtMaCT.Size = new Size(250, 22);

            this.labelTenCT.AutoSize = true; this.labelTenCT.Location = new Point(20, 65); this.labelTenCT.Text = "Tên CTĐT:";
            this.txtTenCT.Location = new Point(150, 62); this.txtTenCT.Size = new Size(400, 22);

            this.labelKhoaCT.AutoSize = true; this.labelKhoaCT.Location = new Point(20, 100); this.labelKhoaCT.Text = "Khóa áp dụng:";
            this.cboKhoaCT.DropDownStyle = ComboBoxStyle.DropDown;
            this.cboKhoaCT.Location = new Point(150, 97); this.cboKhoaCT.Size = new Size(220, 24);

            this.labelNamBatDau.AutoSize = true; this.labelNamBatDau.Location = new Point(20, 135); this.labelNamBatDau.Text = "Năm ban hành:";
            this.txtNamBatDau.Location = new Point(150, 132); this.txtNamBatDau.Size = new Size(250, 22);

            // Hàng nút 1
            this.btnImport.Location = new Point(600, 27); this.btnImport.Size = new Size(220, 34);
            this.btnImport.Text = "Import CTĐT"; this.btnImport.UseVisualStyleBackColor = true;

            this.btnThem.Location = new Point(20, 180); this.btnThem.Size = new Size(100, 34); this.btnThem.Text = "Thêm"; this.btnThem.UseVisualStyleBackColor = true;
            this.btnSua.Location = new Point(130, 180); this.btnSua.Size = new Size(100, 34); this.btnSua.Text = "Sửa"; this.btnSua.UseVisualStyleBackColor = true;
            this.btnXoa.Location = new Point(240, 180); this.btnXoa.Size = new Size(100, 34); this.btnXoa.Text = "Xóa"; this.btnXoa.UseVisualStyleBackColor = true;
            this.btnLamMoi.Location = new Point(350, 180); this.btnLamMoi.Size = new Size(100, 34); this.btnLamMoi.Text = "Làm Mới"; this.btnLamMoi.UseVisualStyleBackColor = true;

            // Hàng nút 2 
            this.btnHocPhan.Location = new Point(20, 228); this.btnHocPhan.Size = new Size(130, 34);
            this.btnHocPhan.Text = "Học phần"; this.btnHocPhan.UseVisualStyleBackColor = true;

            this.btnMaTranPLO.Location = new Point(160, 228); this.btnMaTranPLO.Size = new Size(130, 34);
            this.btnMaTranPLO.Text = "Ma trận PLO"; this.btnMaTranPLO.UseVisualStyleBackColor = true;

            this.btnQuyDinhCLO.Location = new Point(300, 228); this.btnQuyDinhCLO.Size = new Size(140, 34);
            this.btnQuyDinhCLO.Text = "Quy định CLO"; this.btnQuyDinhCLO.UseVisualStyleBackColor = true;

            this.btnYeuCau.BackColor = Color.LightBlue; this.btnYeuCau.FlatStyle = FlatStyle.Flat;
            this.btnYeuCau.Location = new Point(450, 228); this.btnYeuCau.Size = new Size(170, 34);
            this.btnYeuCau.Text = "Yêu cầu thay đổi";

            // form
            this.ClientSize = new Size(1150, 680);
            this.Controls.Add(this.gbxEditor);
            this.Controls.Add(this.dgvMain);
            this.Name = "frmChuongTrinh";
            this.Text = "Quản Lý Chương Trình Đào Tạo";
            this.StartPosition = FormStartPosition.CenterScreen;

            // sự kiện
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            this.btnHocPhan.Click += new System.EventHandler(this.btnHocPhan_Click);
            this.btnMaTranPLO.Click += new System.EventHandler(this.btnMaTranPLO_Click);
            this.btnQuyDinhCLO.Click += new System.EventHandler(this.btnQuyDinhCLO_Click);
            this.btnYeuCau.Click += new System.EventHandler(this.btnYeuCau_Click);
            this.btnKhoa.Click += new System.EventHandler(this.btnKhoa_Click);
            this.dgvMain.DataBindingComplete += new DataGridViewBindingCompleteEventHandler(this.dgvMain_DataBindingComplete);
            this.dgvMain.SelectionChanged += new System.EventHandler(this.dgvMain_SelectionChanged);

            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            this.gbxEditor.ResumeLayout(false);
            this.gbxEditor.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private DataGridView dgvMain;
        private GroupBox gbxEditor;
        private Label labelMaCT, labelTenCT, labelKhoaCT, labelNamBatDau;
        private TextBox txtMaCT, txtTenCT, txtNamBatDau;
        private ComboBox cboKhoaCT;
        private Button btnThem, btnSua, btnXoa, btnLamMoi, btnImport, btnKhoa;
        private Button btnHocPhan, btnMaTranPLO, btnQuyDinhCLO, btnYeuCau;
    }
}