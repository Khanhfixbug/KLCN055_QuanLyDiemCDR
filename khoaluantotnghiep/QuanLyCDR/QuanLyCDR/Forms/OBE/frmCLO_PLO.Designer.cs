using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.OBE
{
    partial class frmCLO_PLO
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.dgvMain = new DataGridView();
            this.gbxEditor = new GroupBox();
            this.labelCLO = new Label(); this.cboCLO = new ComboBox();
            this.labelPLO = new Label(); this.cboPLO = new ComboBox();
            this.btnThem = new Button(); this.btnXoa = new Button(); this.btnLamMoi = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            this.gbxEditor.SuspendLayout();
            this.SuspendLayout();
            // ===== LƯỚI =====
            this.dgvMain.Dock = DockStyle.Top; this.dgvMain.Height = 360; this.dgvMain.Name = "dgvMain";
            this.dgvMain.ReadOnly = true; this.dgvMain.AllowUserToAddRows = false;
            this.dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // ===== KHUNG THIẾT LẬP =====
            this.gbxEditor.Dock = DockStyle.Fill; this.gbxEditor.TabStop = false;
            this.gbxEditor.Text = "Thiết lập quan hệ CLO – PLO";
            this.gbxEditor.Controls.Add(this.labelCLO); this.gbxEditor.Controls.Add(this.cboCLO);
            this.gbxEditor.Controls.Add(this.labelPLO); this.gbxEditor.Controls.Add(this.cboPLO);
            this.gbxEditor.Controls.Add(this.btnThem); this.gbxEditor.Controls.Add(this.btnXoa); this.gbxEditor.Controls.Add(this.btnLamMoi);
            this.labelCLO.AutoSize = true; this.labelCLO.Location = new Point(20, 32); this.labelCLO.Text = "CLO:";
            this.cboCLO.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboCLO.Location = new Point(70, 28); this.cboCLO.Size = new Size(300, 24);
            this.cboCLO.SelectedIndexChanged += new System.EventHandler(this.cboCLO_SelectedIndexChanged);
            this.labelPLO.AutoSize = true; this.labelPLO.Location = new Point(400, 32); this.labelPLO.Text = "PLO:";
            this.cboPLO.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboPLO.Location = new Point(450, 28); this.cboPLO.Size = new Size(140, 24);
            this.btnThem.Location = new Point(20, 75); this.btnThem.Size = new Size(140, 34); this.btnThem.Text = "Thêm liên kết";
            this.btnXoa.Location = new Point(170, 75); this.btnXoa.Size = new Size(140, 34); this.btnXoa.Text = "Xóa liên kết";
            this.btnLamMoi.Location = new Point(320, 75); this.btnLamMoi.Size = new Size(100, 34); this.btnLamMoi.Text = "Làm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // form
            this.ClientSize = new Size(1000, 620);
            this.Controls.Add(this.gbxEditor); this.Controls.Add(this.dgvMain);
            this.Name = "frmCLO_PLO"; this.Text = "Ma Trận CLO – PLO"; this.StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            this.gbxEditor.ResumeLayout(false); this.gbxEditor.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private DataGridView dgvMain; private GroupBox gbxEditor;
        private Label labelCLO, labelPLO; private ComboBox cboCLO, cboPLO;
        private Button btnThem, btnXoa, btnLamMoi;
    }
}