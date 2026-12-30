using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.OBE
{
    partial class frmCLO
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
            this.dgvMain = new System.Windows.Forms.DataGridView();
            this.gbxEditor = new System.Windows.Forms.GroupBox();
            this.labelMaCLO = new System.Windows.Forms.Label();
            this.txtMaCLO = new System.Windows.Forms.TextBox();
            this.labelNguong = new System.Windows.Forms.Label();
            this.nudNguong = new System.Windows.Forms.NumericUpDown();
            this.labelMoTa = new System.Windows.Forms.Label();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.labelMucCN = new System.Windows.Forms.Label();
            this.cboMucCN = new System.Windows.Forms.ComboBox();
            this.labelMucKS = new System.Windows.Forms.Label();
            this.cboMucKS = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.pnlLocCTDT = new System.Windows.Forms.Panel();
            this.labelLocCTDT = new System.Windows.Forms.Label();
            this.cboLocCTDT = new System.Windows.Forms.ComboBox();

            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            this.gbxEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNguong)).BeginInit();
            this.pnlLocCTDT.SuspendLayout();
            this.SuspendLayout();

            // ===== LƯỚI DỮ LIỆU =====
            this.dgvMain.AllowUserToAddRows = false;
            this.dgvMain.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMain.ColumnHeadersHeight = 29;
            this.dgvMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvMain.Location = new System.Drawing.Point(0, 42);
            this.dgvMain.Name = "dgvMain";
            this.dgvMain.ReadOnly = true;
            this.dgvMain.RowHeadersWidth = 51;
            this.dgvMain.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMain.Size = new System.Drawing.Size(1100, 320);
            this.dgvMain.TabIndex = 1;
            this.dgvMain.SelectionChanged += new System.EventHandler(this.dgvMain_SelectionChanged);

            // ===== KHUNG CHỈNH SỬA =====
            this.gbxEditor.Controls.Add(this.labelMaCLO);
            this.gbxEditor.Controls.Add(this.txtMaCLO);
            this.gbxEditor.Controls.Add(this.labelNguong);
            this.gbxEditor.Controls.Add(this.nudNguong);
            this.gbxEditor.Controls.Add(this.labelMoTa);
            this.gbxEditor.Controls.Add(this.txtMoTa);
            this.gbxEditor.Controls.Add(this.labelMucCN);
            this.gbxEditor.Controls.Add(this.cboMucCN);
            this.gbxEditor.Controls.Add(this.labelMucKS);
            this.gbxEditor.Controls.Add(this.cboMucKS);
            this.gbxEditor.Controls.Add(this.btnThem);
            this.gbxEditor.Controls.Add(this.btnSua);
            this.gbxEditor.Controls.Add(this.btnXoa);
            this.gbxEditor.Controls.Add(this.btnLamMoi);
            this.gbxEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbxEditor.Location = new System.Drawing.Point(0, 362);
            this.gbxEditor.Name = "gbxEditor";
            this.gbxEditor.Size = new System.Drawing.Size(1100, 318);
            this.gbxEditor.TabIndex = 0;
            this.gbxEditor.TabStop = false;
            this.gbxEditor.Text = "Chỉnh sửa CLO";

            // ===== HÀNG 1: Mã CLO & Ngưỡng =====
            this.labelMaCLO.AutoSize = true;
            this.labelMaCLO.Location = new System.Drawing.Point(20, 32);
            this.labelMaCLO.Name = "labelMaCLO";
            this.labelMaCLO.TabIndex = 0;
            this.labelMaCLO.Text = "Mã CLO:";

            this.txtMaCLO.Location = new System.Drawing.Point(100, 28);
            this.txtMaCLO.Name = "txtMaCLO";
            this.txtMaCLO.ReadOnly = true;
            this.txtMaCLO.Size = new System.Drawing.Size(90, 22);
            this.txtMaCLO.TabIndex = 1;

            this.labelNguong.AutoSize = true;
            this.labelNguong.Location = new System.Drawing.Point(210, 32);
            this.labelNguong.Name = "labelNguong";
            this.labelNguong.TabIndex = 2;
            this.labelNguong.Text = "Ngưỡng đạt (%):";

            this.nudNguong.Location = new System.Drawing.Point(320, 28);
            this.nudNguong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudNguong.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.nudNguong.Name = "nudNguong";
            this.nudNguong.Size = new System.Drawing.Size(80, 22);
            this.nudNguong.TabIndex = 3;
            this.nudNguong.Value = new decimal(new int[] { 40, 0, 0, 0 });

            // ===== HÀNG 2: Mô tả (nhiều dòng) =====
            this.labelMoTa.AutoSize = true;
            this.labelMoTa.Location = new System.Drawing.Point(20, 68);
            this.labelMoTa.Name = "labelMoTa";
            this.labelMoTa.TabIndex = 4;
            this.labelMoTa.Text = "Mô tả:";

            this.txtMoTa.Location = new System.Drawing.Point(100, 64);
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMoTa.Size = new System.Drawing.Size(720, 50);
            this.txtMoTa.TabIndex = 5;

            // ===== HÀNG 3: Mức năng lực =====
            this.labelMucCN.AutoSize = true;
            this.labelMucCN.Location = new System.Drawing.Point(20, 135);
            this.labelMucCN.Name = "labelMucCN";
            this.labelMucCN.TabIndex = 6;
            this.labelMucCN.Text = "MĐNL cử nhân:";

            this.cboMucCN.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMucCN.Location = new System.Drawing.Point(130, 131);
            this.cboMucCN.Name = "cboMucCN";
            this.cboMucCN.Size = new System.Drawing.Size(140, 24);
            this.cboMucCN.TabIndex = 7;

            this.labelMucKS.AutoSize = true;
            this.labelMucKS.Location = new System.Drawing.Point(290, 135);
            this.labelMucKS.Name = "labelMucKS";
            this.labelMucKS.TabIndex = 8;
            this.labelMucKS.Text = "MĐNL kỹ sư:";

            this.cboMucKS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMucKS.Location = new System.Drawing.Point(390, 131);
            this.cboMucKS.Name = "cboMucKS";
            this.cboMucKS.Size = new System.Drawing.Size(140, 24);
            this.cboMucKS.TabIndex = 9;

            // ===== HÀNG 4: Nút bấm =====
            this.btnThem.Location = new System.Drawing.Point(20, 185);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(100, 34);
            this.btnThem.TabIndex = 10;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            // Nút Sửa rộng hơn vì chữ "Lưu ngưỡng + mức NL" khá dài
            this.btnSua.Location = new System.Drawing.Point(130, 185);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(180, 34);
            this.btnSua.TabIndex = 11;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.Location = new System.Drawing.Point(320, 185);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 34);
            this.btnXoa.TabIndex = 12;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.Location = new System.Drawing.Point(430, 185);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(100, 34);
            this.btnLamMoi.TabIndex = 13;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            // ===== THANH LỌC THEO CTĐT (TRÊN CÙNG) =====
            this.pnlLocCTDT.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlLocCTDT.Controls.Add(this.labelLocCTDT);
            this.pnlLocCTDT.Controls.Add(this.cboLocCTDT);
            this.pnlLocCTDT.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLocCTDT.Location = new System.Drawing.Point(0, 0);
            this.pnlLocCTDT.Name = "pnlLocCTDT";
            this.pnlLocCTDT.Size = new System.Drawing.Size(1100, 42);
            this.pnlLocCTDT.TabIndex = 14;

            this.labelLocCTDT.AutoSize = true;
            this.labelLocCTDT.Location = new System.Drawing.Point(12, 12);
            this.labelLocCTDT.Name = "labelLocCTDT";
            this.labelLocCTDT.TabIndex = 0;
            this.labelLocCTDT.Text = "Lọc theo CTĐT:";

            this.cboLocCTDT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocCTDT.Location = new System.Drawing.Point(110, 8);
            this.cboLocCTDT.Name = "cboLocCTDT";
            this.cboLocCTDT.Size = new System.Drawing.Size(500, 24);
            this.cboLocCTDT.TabIndex = 1;

            // ===== FORM CHÍNH =====
            this.ClientSize = new System.Drawing.Size(1100, 680);
            // Thứ tự Add: gbxEditor (Fill) -> dgvMain (Top) -> pnlLocCTDT (Top, trên cùng)
            this.Controls.Add(this.gbxEditor);
            this.Controls.Add(this.dgvMain);
            this.Controls.Add(this.pnlLocCTDT);
            this.Name = "frmCLO";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chuẩn Đầu Ra CLO";

            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            this.gbxEditor.ResumeLayout(false);
            this.gbxEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNguong)).EndInit();
            this.pnlLocCTDT.ResumeLayout(false);
            this.pnlLocCTDT.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private DataGridView dgvMain;
        private GroupBox gbxEditor;
        private Panel pnlLocCTDT;
        private Label labelLocCTDT;
        private ComboBox cboLocCTDT;

        private Label labelMaCLO, labelMoTa, labelMucCN, labelMucKS, labelNguong;
        private ComboBox cboMucCN, cboMucKS;
        private TextBox txtMaCLO, txtMoTa;
        private NumericUpDown nudNguong;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
    }
}