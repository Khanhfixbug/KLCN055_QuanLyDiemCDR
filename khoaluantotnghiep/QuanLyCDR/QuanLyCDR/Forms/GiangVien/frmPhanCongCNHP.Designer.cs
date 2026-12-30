namespace QuanLyCDR.Forms.GiangVien
{
    partial class frmPhanCongCNHP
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
            this.gbxEditor = new System.Windows.Forms.GroupBox();
            this.lblCTDT = new System.Windows.Forms.Label();
            this.cboCTDT = new System.Windows.Forms.ComboBox();
            this.lblHocPhan = new System.Windows.Forms.Label();
            this.cboHocPhan = new System.Windows.Forms.ComboBox();
            this.lblGV = new System.Windows.Forms.Label();
            this.cboGV = new System.Windows.Forms.ComboBox();
            this.btnGanCNHP = new System.Windows.Forms.Button();
            this.btnBoCNHP = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.dgvMain = new System.Windows.Forms.DataGridView();
            this.gbxEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            this.SuspendLayout();
            // 
            // gbxEditor
            // 
            this.gbxEditor.Controls.Add(this.lblCTDT);
            this.gbxEditor.Controls.Add(this.cboCTDT);
            this.gbxEditor.Controls.Add(this.lblHocPhan);
            this.gbxEditor.Controls.Add(this.cboHocPhan);
            this.gbxEditor.Controls.Add(this.lblGV);
            this.gbxEditor.Controls.Add(this.cboGV);
            this.gbxEditor.Controls.Add(this.btnGanCNHP);
            this.gbxEditor.Controls.Add(this.btnBoCNHP);
            this.gbxEditor.Controls.Add(this.btnLamMoi);
            this.gbxEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbxEditor.Location = new System.Drawing.Point(0, 0);
            this.gbxEditor.Size = new System.Drawing.Size(900, 140);
            this.gbxEditor.TabIndex = 0;
            this.gbxEditor.TabStop = false;
            this.gbxEditor.Text = "Phân công Chủ nhiệm học phần (TBM)";
            // 
            // lblCTDT / cboCTDT
            // 
            this.lblCTDT.AutoSize = true;
            this.lblCTDT.Location = new System.Drawing.Point(16, 30);
            this.lblCTDT.Text = "Chương trình ĐT:";
            this.cboCTDT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCTDT.Location = new System.Drawing.Point(140, 27);
            this.cboCTDT.Size = new System.Drawing.Size(320, 21);
            // 
            // lblHocPhan / cboHocPhan
            // 
            this.lblHocPhan.AutoSize = true;
            this.lblHocPhan.Location = new System.Drawing.Point(16, 64);
            this.lblHocPhan.Text = "Học phần:";
            this.cboHocPhan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocPhan.Location = new System.Drawing.Point(140, 61);
            this.cboHocPhan.Size = new System.Drawing.Size(320, 21);
            // 
            // lblGV / cboGV
            // 
            this.lblGV.AutoSize = true;
            this.lblGV.Location = new System.Drawing.Point(16, 98);
            this.lblGV.Text = "Giảng viên:";
            this.cboGV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGV.Location = new System.Drawing.Point(140, 95);
            this.cboGV.Size = new System.Drawing.Size(320, 21);
            // 
            // btnGanCNHP / btnBoCNHP / btnLamMoi
            // 
            this.btnGanCNHP.Location = new System.Drawing.Point(480, 58);
            this.btnGanCNHP.Size = new System.Drawing.Size(150, 30);
            this.btnGanCNHP.Text = "Gán CNHP";
            this.btnGanCNHP.UseVisualStyleBackColor = true;
            this.btnGanCNHP.Click += new System.EventHandler(this.btnGanCNHP_Click);
            this.btnBoCNHP.Location = new System.Drawing.Point(480, 93);
            this.btnBoCNHP.Size = new System.Drawing.Size(150, 30);
            this.btnBoCNHP.Text = "Gỡ CNHP";
            this.btnBoCNHP.UseVisualStyleBackColor = true;
            this.btnBoCNHP.Click += new System.EventHandler(this.btnBoCNHP_Click);
            this.btnLamMoi.Location = new System.Drawing.Point(650, 58);
            this.btnLamMoi.Size = new System.Drawing.Size(100, 30);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // dgvMain
            // 
            this.dgvMain.AllowUserToAddRows = false;
            this.dgvMain.AllowUserToDeleteRows = false;
            this.dgvMain.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMain.Location = new System.Drawing.Point(0, 140);
            this.dgvMain.MultiSelect = false;
            this.dgvMain.ReadOnly = true;
            this.dgvMain.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMain.Size = new System.Drawing.Size(900, 360);
            this.dgvMain.TabIndex = 1;
            this.dgvMain.SelectionChanged += new System.EventHandler(this.dgvMain_SelectionChanged);
            // 
            // frmPhanCongCNHP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.dgvMain);
            this.Controls.Add(this.gbxEditor);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "frmPhanCongCNHP";
            this.Text = "Phân công Chủ nhiệm học phần";
            this.gbxEditor.ResumeLayout(false);
            this.gbxEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox gbxEditor;
        private System.Windows.Forms.Label lblCTDT;
        private System.Windows.Forms.ComboBox cboCTDT;
        private System.Windows.Forms.Label lblHocPhan;
        private System.Windows.Forms.ComboBox cboHocPhan;
        private System.Windows.Forms.Label lblGV;
        private System.Windows.Forms.ComboBox cboGV;
        private System.Windows.Forms.Button btnGanCNHP;
        private System.Windows.Forms.Button btnBoCNHP;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.DataGridView dgvMain;
    }
}
