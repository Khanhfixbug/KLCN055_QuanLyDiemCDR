using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.OBE
{
    partial class frmDanhGia
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.dgvMain = new DataGridView();
            this.gbxEditor = new GroupBox();
            this.labelHP_DG = new Label(); this.cboHocPhan_DG = new ComboBox();
            this.labelCLO_DG = new Label(); this.cboCLO_DG = new ComboBox();
            this.labelHinhThucDG = new Label(); this.txtHinhThucDG = new TextBox();
            this.labelTyLe = new Label(); this.txtTyLe = new TextBox();
            this.btnThem = new Button(); this.btnSua = new Button(); this.btnXoa = new Button(); this.btnLamMoi = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            this.gbxEditor.SuspendLayout();
            this.SuspendLayout();
            // dgvMain
            this.dgvMain.Dock = DockStyle.Top; this.dgvMain.Height = 400;
            this.dgvMain.ReadOnly = true; this.dgvMain.AllowUserToAddRows = false;
            this.dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMain.BackgroundColor = Color.White; this.dgvMain.Name = "dgvMain";
            // gbxEditor
            this.gbxEditor.Dock = DockStyle.Fill; this.gbxEditor.TabStop = false; this.gbxEditor.Text = "Chỉnh sửa kế hoạch đánh giá";
            this.gbxEditor.Controls.Add(this.labelHP_DG); this.gbxEditor.Controls.Add(this.cboHocPhan_DG);
            this.gbxEditor.Controls.Add(this.labelCLO_DG); this.gbxEditor.Controls.Add(this.cboCLO_DG);
            this.gbxEditor.Controls.Add(this.labelHinhThucDG); this.gbxEditor.Controls.Add(this.txtHinhThucDG);
            this.gbxEditor.Controls.Add(this.labelTyLe); this.gbxEditor.Controls.Add(this.txtTyLe);
            this.gbxEditor.Controls.Add(this.btnThem); this.gbxEditor.Controls.Add(this.btnSua);
            this.gbxEditor.Controls.Add(this.btnXoa); this.gbxEditor.Controls.Add(this.btnLamMoi);
            this.labelHP_DG.AutoSize = true; this.labelHP_DG.Location = new Point(20, 30); this.labelHP_DG.Text = "Học phần:";
            this.cboHocPhan_DG.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboHocPhan_DG.Location = new Point(150, 27); this.cboHocPhan_DG.Size = new Size(300, 24);
            this.cboHocPhan_DG.SelectedIndexChanged += new System.EventHandler(this.cboHocPhan_DG_SelectedIndexChanged);
            this.labelCLO_DG.AutoSize = true; this.labelCLO_DG.Location = new Point(20, 65); this.labelCLO_DG.Text = "CLO:";
            this.cboCLO_DG.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboCLO_DG.Location = new Point(150, 62); this.cboCLO_DG.Size = new Size(300, 24);
            this.labelHinhThucDG.AutoSize = true; this.labelHinhThucDG.Location = new Point(20, 100); this.labelHinhThucDG.Text = "Hình thức ĐG:";
            this.txtHinhThucDG.Location = new Point(150, 97); this.txtHinhThucDG.Size = new Size(200, 22);
            this.labelTyLe.AutoSize = true; this.labelTyLe.Location = new Point(20, 135); this.labelTyLe.Text = "Tỷ lệ (%):";
            this.txtTyLe.Location = new Point(150, 132); this.txtTyLe.Size = new Size(200, 22);
            this.btnThem.Location = new Point(20, 180); this.btnThem.Size = new Size(100, 34); this.btnThem.Text = "Thêm";
            this.btnSua.Location = new Point(130, 180); this.btnSua.Size = new Size(100, 34); this.btnSua.Text = "Sửa";
            this.btnXoa.Location = new Point(240, 180); this.btnXoa.Size = new Size(100, 34); this.btnXoa.Text = "Xóa";
            this.btnLamMoi.Location = new Point(350, 180); this.btnLamMoi.Size = new Size(100, 34); this.btnLamMoi.Text = "Làm Mới";
            // form
            this.ClientSize = new Size(1150, 640);
            this.Controls.Add(this.gbxEditor); this.Controls.Add(this.dgvMain);
            this.Name = "frmDanhGia"; this.Text = "Kế Hoạch Đánh Giá OBE";
            this.StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            this.gbxEditor.ResumeLayout(false); this.gbxEditor.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion
        private DataGridView dgvMain; private GroupBox gbxEditor;
        private Label labelHP_DG, labelCLO_DG, labelHinhThucDG, labelTyLe;
        private TextBox txtHinhThucDG, txtTyLe;
        private ComboBox cboHocPhan_DG, cboCLO_DG;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
    }
}