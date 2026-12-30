using System.Drawing;
using System.Windows.Forms;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.CTDT
{
    partial class frmLop
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.dgvMain = new System.Windows.Forms.DataGridView();
            this.gbxEditor = new System.Windows.Forms.GroupBox();
            this.labelMaLop = new System.Windows.Forms.Label();
            this.txtMaLop = new System.Windows.Forms.TextBox();
            this.labelTenLop = new System.Windows.Forms.Label();
            this.txtTenLop = new System.Windows.Forms.TextBox();
            this.labelCTDT_Lop = new System.Windows.Forms.Label();
            this.cboCTDT_Lop = new System.Windows.Forms.ComboBox();
            this.labelNienKhoa = new System.Windows.Forms.Label();
            this.txtNienKhoa = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            this.gbxEditor.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvMain
            // 
            this.dgvMain.ColumnHeadersHeight = 29;
            this.dgvMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvMain.Location = new System.Drawing.Point(0, 0);
            this.dgvMain.Name = "dgvMain";
            this.dgvMain.RowHeadersWidth = 51;
            this.dgvMain.Size = new System.Drawing.Size(1150, 400);
            this.dgvMain.TabIndex = 1;
            // 
            // gbxEditor
            // 
            this.gbxEditor.Controls.Add(this.labelMaLop);
            this.gbxEditor.Controls.Add(this.txtMaLop);
            this.gbxEditor.Controls.Add(this.labelTenLop);
            this.gbxEditor.Controls.Add(this.txtTenLop);
            this.gbxEditor.Controls.Add(this.labelCTDT_Lop);
            this.gbxEditor.Controls.Add(this.cboCTDT_Lop);
            this.gbxEditor.Controls.Add(this.labelNienKhoa);
            this.gbxEditor.Controls.Add(this.txtNienKhoa);
            this.gbxEditor.Controls.Add(this.btnThem);
            this.gbxEditor.Controls.Add(this.btnSua);
            this.gbxEditor.Controls.Add(this.btnXoa);
            this.gbxEditor.Controls.Add(this.btnLamMoi);
            this.gbxEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbxEditor.Location = new System.Drawing.Point(0, 400);
            this.gbxEditor.Name = "gbxEditor";
            this.gbxEditor.Size = new System.Drawing.Size(1150, 240);
            this.gbxEditor.TabIndex = 0;
            this.gbxEditor.TabStop = false;
            this.gbxEditor.Text = "Chỉnh sửa";
            // 
            // labelMaLop
            // 
            this.labelMaLop.Location = new System.Drawing.Point(0, 0);
            this.labelMaLop.Name = "labelMaLop";
            this.labelMaLop.Size = new System.Drawing.Size(100, 23);
            this.labelMaLop.TabIndex = 0;
            // 
            // txtMaLop
            // 
            this.txtMaLop.Location = new System.Drawing.Point(0, 0);
            this.txtMaLop.Name = "txtMaLop";
            this.txtMaLop.Size = new System.Drawing.Size(100, 22);
            this.txtMaLop.TabIndex = 1;
            // 
            // labelTenLop
            // 
            this.labelTenLop.Location = new System.Drawing.Point(0, 0);
            this.labelTenLop.Name = "labelTenLop";
            this.labelTenLop.Size = new System.Drawing.Size(100, 23);
            this.labelTenLop.TabIndex = 2;
            // 
            // txtTenLop
            // 
            this.txtTenLop.Location = new System.Drawing.Point(0, 0);
            this.txtTenLop.Name = "txtTenLop";
            this.txtTenLop.Size = new System.Drawing.Size(100, 22);
            this.txtTenLop.TabIndex = 3;
            // 
            // labelCTDT_Lop
            // 
            this.labelCTDT_Lop.Location = new System.Drawing.Point(0, 0);
            this.labelCTDT_Lop.Name = "labelCTDT_Lop";
            this.labelCTDT_Lop.Size = new System.Drawing.Size(100, 23);
            this.labelCTDT_Lop.TabIndex = 4;
            // 
            // cboCTDT_Lop
            // 
            this.cboCTDT_Lop.Location = new System.Drawing.Point(0, 0);
            this.cboCTDT_Lop.Name = "cboCTDT_Lop";
            this.cboCTDT_Lop.Size = new System.Drawing.Size(121, 24);
            this.cboCTDT_Lop.TabIndex = 5;
            // 
            // labelNienKhoa
            // 
            this.labelNienKhoa.Location = new System.Drawing.Point(0, 0);
            this.labelNienKhoa.Name = "labelNienKhoa";
            this.labelNienKhoa.Size = new System.Drawing.Size(100, 23);
            this.labelNienKhoa.TabIndex = 6;
            // 
            // txtNienKhoa
            // 
            this.txtNienKhoa.Location = new System.Drawing.Point(0, 0);
            this.txtNienKhoa.Name = "txtNienKhoa";
            this.txtNienKhoa.Size = new System.Drawing.Size(100, 22);
            this.txtNienKhoa.TabIndex = 7;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(0, 0);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 23);
            this.btnThem.TabIndex = 8;
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(0, 0);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 23);
            this.btnSua.TabIndex = 9;
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(0, 0);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 23);
            this.btnXoa.TabIndex = 10;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(0, 0);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(75, 23);
            this.btnLamMoi.TabIndex = 11;
            // 
            // frmLop
            // 
            this.ClientSize = new System.Drawing.Size(1150, 640);
            this.Controls.Add(this.gbxEditor);
            this.Controls.Add(this.dgvMain);
            this.Name = "frmLop";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Danh Sách Lớp – Khóa Học";
           // this.Load += new System.EventHandler(this.frmLop_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            this.gbxEditor.ResumeLayout(false);
            this.gbxEditor.PerformLayout();
            this.ResumeLayout(false);

        }
        #endregion
        private DataGridView dgvMain; private GroupBox gbxEditor;
        private Label labelMaLop, labelTenLop, labelCTDT_Lop, labelNienKhoa; private TextBox txtMaLop, txtTenLop, txtNienKhoa; private ComboBox cboCTDT_Lop;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
    }
}