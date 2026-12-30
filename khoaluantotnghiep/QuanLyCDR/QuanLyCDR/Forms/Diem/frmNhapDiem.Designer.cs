using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.Diem
{
    partial class frmNhapDiem
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.dgvMain = new DataGridView();
            this.panelFilter = new Panel();
            this.labelHP_Diem = new Label(); this.cboHocPhan_Diem = new ComboBox();
            this.labelLop_Diem = new Label(); this.cboLop_Diem = new ComboBox();
            this.labelCLO_Diem = new Label(); this.cboCLO_Diem = new ComboBox();
            this.btnTaiDuLieu = new Button(); this.btnNhapExcel = new Button(); this.btnLuuDiem = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            this.panelFilter.SuspendLayout();
            this.SuspendLayout();
            // dgvMain (cho phép nhập điểm)
            this.dgvMain.Dock = DockStyle.Fill;
            this.dgvMain.Name = "dgvMain";
            this.dgvMain.ReadOnly = false;
            this.dgvMain.AllowUserToAddRows = false;
            this.dgvMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMain.BackgroundColor = Color.White;
            // panelFilter
            this.panelFilter.Dock = DockStyle.Top; this.panelFilter.Height = 55;
            this.panelFilter.Controls.Add(this.labelHP_Diem); this.panelFilter.Controls.Add(this.cboHocPhan_Diem);
            this.panelFilter.Controls.Add(this.labelLop_Diem); this.panelFilter.Controls.Add(this.cboLop_Diem);
            this.panelFilter.Controls.Add(this.labelCLO_Diem); this.panelFilter.Controls.Add(this.cboCLO_Diem);
            this.panelFilter.Controls.Add(this.btnTaiDuLieu); this.panelFilter.Controls.Add(this.btnNhapExcel); this.panelFilter.Controls.Add(this.btnLuuDiem);
            this.labelHP_Diem.AutoSize = true; this.labelHP_Diem.Location = new Point(10, 18); this.labelHP_Diem.Text = "Lớp học phần:";
            this.cboHocPhan_Diem.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboHocPhan_Diem.Location = new Point(110, 15); this.cboHocPhan_Diem.Size = new Size(220, 24);
            this.labelLop_Diem.AutoSize = true; this.labelLop_Diem.Location = new Point(345, 18); this.labelLop_Diem.Text = "Lớp:";
            this.cboLop_Diem.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLop_Diem.Location = new Point(380, 15); this.cboLop_Diem.Size = new Size(120, 24);
            this.labelCLO_Diem.AutoSize = true; this.labelCLO_Diem.Location = new Point(515, 18); this.labelCLO_Diem.Text = "CLO:";
            this.cboCLO_Diem.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboCLO_Diem.Location = new Point(550, 15); this.cboCLO_Diem.Size = new Size(120, 24);
            this.btnTaiDuLieu.Location = new Point(690, 12); this.btnTaiDuLieu.Size = new Size(90, 34); this.btnTaiDuLieu.Text = "Tải DS";
            this.btnNhapExcel.Location = new Point(800, 12); this.btnNhapExcel.Size = new Size(110, 34); this.btnNhapExcel.Text = "Nhập Excel";
            this.btnLuuDiem.Location = new Point(920, 12); this.btnLuuDiem.Size = new Size(90, 34); this.btnLuuDiem.Text = "Lưu";
            // form
            this.ClientSize = new Size(1150, 640);
            this.Controls.Add(this.dgvMain); this.Controls.Add(this.panelFilter);
            this.Name = "frmNhapDiem"; this.Text = "Nhập Điểm Chuẩn Đầu Ra";
            this.StartPosition = FormStartPosition.CenterScreen;
            // sự kiện
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            this.btnNhapExcel.Click += new System.EventHandler(this.btnNhapExcel_Click);
            this.btnLuuDiem.Click += new System.EventHandler(this.btnLuuDiem_Click);
            this.dgvMain.CellEndEdit += new DataGridViewCellEventHandler(this.dgvMain_CellEndEdit);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            this.panelFilter.ResumeLayout(false); this.panelFilter.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion
        private DataGridView dgvMain; private Panel panelFilter;
        private Label labelHP_Diem, labelLop_Diem, labelCLO_Diem;
        private ComboBox cboHocPhan_Diem, cboLop_Diem, cboCLO_Diem;
        private Button btnTaiDuLieu, btnNhapExcel, btnLuuDiem;
    }
}