// Forms/CTDT/frmKhoa.Designer.cs
using System.Drawing;
using System.Windows.Forms;
using QuanLyCDR.Helpers;
namespace QuanLyCDR.Forms.CTDT
{
    partial class frmKhoa
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        #region
        private void InitializeComponent()
        {
            this.dgvMain = new DataGridView(); this.gbxEditor = new GroupBox();
            this.labelMaKhoa = new Label(); this.txtMaKhoa = new TextBox(); this.labelTenKhoa = new Label(); this.txtTenKhoa = new TextBox();
            this.labelMoTa = new Label(); this.txtMoTa = new TextBox();
            this.btnThem = new Button(); this.btnSua = new Button(); this.btnXoa = new Button(); this.btnLamMoi = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit(); this.SuspendLayout();
            this.dgvMain.Dock = DockStyle.Top; this.dgvMain.Height = 380; this.dgvMain.Name = "dgvMain"; UIHelper.CfgGrid(this.dgvMain);
            this.gbxEditor.Dock = DockStyle.Fill; this.gbxEditor.Text = "Chỉnh sửa"; this.gbxEditor.TabStop = false;
            this.gbxEditor.Controls.AddRange(new Control[] { this.labelMaKhoa, this.txtMaKhoa, this.labelTenKhoa, this.txtTenKhoa, this.labelMoTa, this.txtMoTa, this.btnThem, this.btnSua, this.btnXoa, this.btnLamMoi });
            UIHelper.Lbl(this.labelMaKhoa, "Mã khoa:", 20, 30); UIHelper.Txt(this.txtMaKhoa, 150, 27);
            UIHelper.Lbl(this.labelTenKhoa, "Tên khoa:", 20, 65); UIHelper.Txt(this.txtTenKhoa, 150, 62, 400);
            UIHelper.Lbl(this.labelMoTa, "Mô tả:", 20, 100); UIHelper.Txt(this.txtMoTa, 150, 97, 400);
            UIHelper.Btn(this.btnThem, "Thêm", 20, 140); UIHelper.Btn(this.btnSua, "Sửa", 130, 140); UIHelper.Btn(this.btnXoa, "Xóa", 240, 140); UIHelper.Btn(this.btnLamMoi, "Làm Mới", 350, 140);
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click); this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click); this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            this.dgvMain.SelectionChanged += new System.EventHandler(this.dgvMain_SelectionChanged);
            this.ClientSize = new Size(1150, 640); this.Controls.Add(this.gbxEditor); this.Controls.Add(this.dgvMain);
            this.Name = "frmKhoa"; this.Text = "Danh Sách Khoa"; this.StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit(); this.ResumeLayout(false);
        }
        #endregion
        private DataGridView dgvMain; private GroupBox gbxEditor;
        private Label labelMaKhoa, labelTenKhoa, labelMoTa; private TextBox txtMaKhoa, txtTenKhoa, txtMoTa;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
    }
}