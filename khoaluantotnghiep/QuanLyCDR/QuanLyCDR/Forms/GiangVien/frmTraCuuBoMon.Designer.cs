using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.GiangVien
{
    partial class frmTraCuuBoMon
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.panelFilter = new Panel();
            this.dgvMain = new DataGridView();
            this.cboKhoa = new ComboBox();
            this.labelKhoa = new Label();
            this.panelFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            this.SuspendLayout();
            // panelFilter
            this.panelFilter.Dock = DockStyle.Top;
            this.panelFilter.Height = 50;
            this.panelFilter.Controls.Add(this.labelKhoa);
            this.panelFilter.Controls.Add(this.cboKhoa);
            this.labelKhoa.AutoSize = true; this.labelKhoa.Location = new Point(10, 15);
            this.labelKhoa.Text = "Lọc theo Khoa (Bộ môn) quản lý:";
            this.cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboKhoa.Location = new Point(200, 12); this.cboKhoa.Size = new Size(250, 24);
            this.cboKhoa.SelectedIndexChanged += new System.EventHandler(this.cboKhoa_SelectedIndexChanged);
            // dgvMain
            this.dgvMain.AllowUserToAddRows = false;
            this.dgvMain.ReadOnly = true;
            this.dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMain.BackgroundColor = Color.White;
            this.dgvMain.Dock = DockStyle.Fill;
            this.dgvMain.Name = "dgvMain";
            // form
            this.ClientSize = new Size(900, 550);
            this.Controls.Add(this.dgvMain);
            this.Controls.Add(this.panelFilter);
            this.Name = "frmTraCuuBoMon";
            this.Text = "Tra Cứu Học Phần Theo Bộ Môn";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private Panel panelFilter;
        private DataGridView dgvMain;
        private ComboBox cboKhoa;
        private Label labelKhoa;
    }
}