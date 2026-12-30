using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.BaoCao
{
    partial class frmKetQuaOBE
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.panelFilter = new System.Windows.Forms.Panel();
            this.labelLop = new System.Windows.Forms.Label();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.btnTaiLai = new System.Windows.Forms.Button();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.gbxThongKe = new System.Windows.Forms.GroupBox();
            this.dgvThongKe = new System.Windows.Forms.DataGridView();
            this.panelFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.gbxThongKe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKe)).BeginInit();
            this.SuspendLayout();
            // 
            // panelFilter
            // 
            this.panelFilter.Controls.Add(this.labelLop);
            this.panelFilter.Controls.Add(this.cboLop);
            this.panelFilter.Controls.Add(this.btnTaiLai);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(1150, 55);
            this.panelFilter.TabIndex = 2;
            // 
            // labelLop
            // 
            this.labelLop.AutoSize = true;
            this.labelLop.Location = new System.Drawing.Point(12, 17);
            this.labelLop.Name = "labelLop";
            this.labelLop.Size = new System.Drawing.Size(91, 16);
            this.labelLop.TabIndex = 0;
            this.labelLop.Text = "Lớp học phần:";
            // 
            // cboLop
            // 
            this.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop.Location = new System.Drawing.Point(110, 13);
            this.cboLop.Name = "cboLop";
            this.cboLop.Size = new System.Drawing.Size(380, 24);
            this.cboLop.TabIndex = 1;
            this.cboLop.SelectedIndexChanged += new System.EventHandler(this.cboLop_SelectedIndexChanged);
            // 
            // btnTaiLai
            // 
            this.btnTaiLai.Location = new System.Drawing.Point(510, 10);
            this.btnTaiLai.Name = "btnTaiLai";
            this.btnTaiLai.Size = new System.Drawing.Size(110, 30);
            this.btnTaiLai.TabIndex = 2;
            this.btnTaiLai.Text = "Tải lại";
            this.btnTaiLai.Click += new System.EventHandler(this.btnTaiLai_Click);
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.ColumnHeadersHeight = 29;
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.Location = new System.Drawing.Point(0, 55);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersWidth = 51;
            this.dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTiet.Size = new System.Drawing.Size(1150, 366);
            this.dgvChiTiet.TabIndex = 0;
            // 
            // gbxThongKe
            // 
            this.gbxThongKe.Controls.Add(this.dgvThongKe);
            this.gbxThongKe.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gbxThongKe.Location = new System.Drawing.Point(0, 421);
            this.gbxThongKe.Name = "gbxThongKe";
            this.gbxThongKe.Size = new System.Drawing.Size(1150, 230);
            this.gbxThongKe.TabIndex = 1;
            this.gbxThongKe.TabStop = false;
            this.gbxThongKe.Text = "Thống kê đạt chuẩn CLO (Mẫu 5B)";
            // 
            // dgvThongKe
            // 
            this.dgvThongKe.AllowUserToAddRows = false;
            this.dgvThongKe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThongKe.ColumnHeadersHeight = 29;
            this.dgvThongKe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvThongKe.Location = new System.Drawing.Point(3, 18);
            this.dgvThongKe.Name = "dgvThongKe";
            this.dgvThongKe.ReadOnly = true;
            this.dgvThongKe.RowHeadersWidth = 51;
            this.dgvThongKe.Size = new System.Drawing.Size(1144, 209);
            this.dgvThongKe.TabIndex = 0;
            // 
            // frmKetQuaOBE
            // 
            this.ClientSize = new System.Drawing.Size(1150, 651);
            this.Controls.Add(this.dgvChiTiet);
            this.Controls.Add(this.gbxThongKe);
            this.Controls.Add(this.panelFilter);
            this.Name = "frmKetQuaOBE";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tổng Hợp Kết Quả OBE";
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.gbxThongKe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKe)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        private Panel panelFilter; private Label labelLop; private ComboBox cboLop; private Button btnTaiLai;
        private DataGridView dgvChiTiet, dgvThongKe; private GroupBox gbxThongKe;
    }
}