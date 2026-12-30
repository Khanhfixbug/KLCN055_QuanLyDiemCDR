using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.BaoCao
{
    partial class frmBaoCao
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.dgvMain = new DataGridView();
            this.panelFilter = new Panel();
            this.labelMauBC = new Label(); this.cboMauBC = new ComboBox(); this.btnXuatBaoCao = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            this.panelFilter.SuspendLayout();
            this.SuspendLayout();
            // dgvMain
            this.dgvMain.AllowUserToAddRows = false;
            this.dgvMain.ReadOnly = true;
            this.dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMain.BackgroundColor = Color.White;
            this.dgvMain.Dock = DockStyle.Fill;
            this.dgvMain.Name = "dgvMain";
            // panelFilter
            this.panelFilter.Dock = DockStyle.Top;
            this.panelFilter.Height = 55;
            this.panelFilter.Controls.Add(this.labelMauBC);
            this.panelFilter.Controls.Add(this.cboMauBC);
            this.panelFilter.Controls.Add(this.btnXuatBaoCao);
            // labelMauBC / cboMauBC / btnXuatBaoCao
            this.labelMauBC.AutoSize = true; this.labelMauBC.Location = new Point(10, 18); this.labelMauBC.Text = "Mẫu báo cáo:";
            this.cboMauBC.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboMauBC.Location = new Point(110, 15); this.cboMauBC.Size = new Size(350, 24);
            this.btnXuatBaoCao.Location = new Point(480, 12); this.btnXuatBaoCao.Size = new Size(140, 34);
            this.btnXuatBaoCao.Text = "Xuất Báo Cáo"; this.btnXuatBaoCao.UseVisualStyleBackColor = true;
            // form
            this.ClientSize = new Size(1150, 640);
            this.Controls.Add(this.dgvMain);
            this.Controls.Add(this.panelFilter);
            this.Name = "frmBaoCao";
            this.Text = "Báo Cáo – Thống Kê";
            this.StartPosition = FormStartPosition.CenterScreen;
            // sự kiện
            this.cboMauBC.SelectedIndexChanged += new System.EventHandler(this.cboMauBC_SelectedIndexChanged);
            this.btnXuatBaoCao.Click += new System.EventHandler(this.btnXuatBaoCao_Click);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private DataGridView dgvMain;
        private Panel panelFilter;
        private Label labelMauBC;
        private ComboBox cboMauBC;
        private Button btnXuatBaoCao;
    }
}