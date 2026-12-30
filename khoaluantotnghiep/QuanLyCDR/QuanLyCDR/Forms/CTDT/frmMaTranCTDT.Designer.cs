using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.CTDT
{
    partial class frmMaTranCTDT
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.panelFilter = new Panel();
            this.labelCTDT = new Label();
            this.cboCTDT = new ComboBox();
            this.lblLocKhoi = new Label(); this.cboLocKhoi = new ComboBox();
            this.lblLocLoai = new Label(); this.cboLocLoai = new ComboBox();
            this.lblLocTen = new Label(); this.txtLocTen = new TextBox();
            this.btnXoaLoc = new Button();
            this.dgvMain = new DataGridView();
            this.gbxEditor = new GroupBox();
            this.lblHuongDan = new Label();
            this.btnThemHP = new Button();
            this.btnXuatPdf = new Button();
            this.panelFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            this.gbxEditor.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelFilter (+ BỘ LỌC MỚI)
            // 
            this.panelFilter.Controls.Add(this.labelCTDT);
            this.panelFilter.Controls.Add(this.cboCTDT);
            this.panelFilter.Controls.Add(this.lblLocKhoi);
            this.panelFilter.Controls.Add(this.cboLocKhoi);
            this.panelFilter.Controls.Add(this.lblLocLoai);
            this.panelFilter.Controls.Add(this.cboLocLoai);
            this.panelFilter.Controls.Add(this.lblLocTen);
            this.panelFilter.Controls.Add(this.txtLocTen);
            this.panelFilter.Controls.Add(this.btnXoaLoc);
            this.panelFilter.Dock = DockStyle.Top;
            this.panelFilter.Location = new Point(0, 0);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new Size(1200, 50);
            this.panelFilter.TabIndex = 2;
            // 
            this.labelCTDT.AutoSize = true;
            this.labelCTDT.Location = new Point(10, 15);
            this.labelCTDT.Text = "Chọn CTĐT:";
            this.cboCTDT.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboCTDT.Location = new Point(100, 12);
            this.cboCTDT.Size = new Size(320, 24);
            this.cboCTDT.SelectedIndexChanged += new System.EventHandler(this.cboCTDT_SelectedIndexChanged);
            // 
            this.lblLocKhoi.AutoSize = true; this.lblLocKhoi.Location = new Point(440, 15); this.lblLocKhoi.Text = "Khối KT:";
            this.cboLocKhoi.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLocKhoi.Location = new Point(500, 12); this.cboLocKhoi.Size = new Size(140, 24);
            this.cboLocKhoi.SelectedIndexChanged += new System.EventHandler(this.cboLocKhoi_SelectedIndexChanged);
            // 
            this.lblLocLoai.AutoSize = true; this.lblLocLoai.Location = new Point(655, 15); this.lblLocLoai.Text = "Loại HP:";
            this.cboLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLocLoai.Location = new Point(710, 12); this.cboLocLoai.Size = new Size(110, 24);
            this.cboLocLoai.SelectedIndexChanged += new System.EventHandler(this.cboLocLoai_SelectedIndexChanged);
            // 
            this.lblLocTen.AutoSize = true; this.lblLocTen.Location = new Point(835, 15); this.lblLocTen.Text = "Tìm tên/mã:";
            this.txtLocTen.Location = new Point(900, 12); this.txtLocTen.Size = new Size(160, 22);
            this.txtLocTen.TextChanged += new System.EventHandler(this.txtLocTen_TextChanged);
            // 
            this.btnXoaLoc.Location = new Point(1070, 10); this.btnXoaLoc.Size = new Size(90, 26);
            this.btnXoaLoc.Text = "Xóa lọc"; this.btnXoaLoc.UseVisualStyleBackColor = true;
            this.btnXoaLoc.Click += new System.EventHandler(this.btnXoaLoc_Click);
            // 
            // dgvMain
            // 
            this.dgvMain.AllowUserToAddRows = false;
            this.dgvMain.AllowUserToDeleteRows = false;
            this.dgvMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvMain.BackgroundColor = Color.White;
            this.dgvMain.ColumnHeadersHeight = 29;
            this.dgvMain.Dock = DockStyle.Fill;
            this.dgvMain.Location = new Point(0, 50);
            this.dgvMain.Name = "dgvMain";
            this.dgvMain.RowHeadersWidth = 51;
            this.dgvMain.SelectionMode = DataGridViewSelectionMode.CellSelect;
            this.dgvMain.Size = new Size(1200, 519);
            this.dgvMain.TabIndex = 0;
            this.dgvMain.DataSourceChanged += new System.EventHandler(this.dgvMain_DataSourceChanged);
            this.dgvMain.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMain_CellValueChanged);
            this.dgvMain.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvMain_CurrentCellDirtyStateChanged);
            this.dgvMain.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvMain_DataError);
            this.dgvMain.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvMain_KeyDown);
            // 
            // gbxEditor
            // 
            this.gbxEditor.Controls.Add(this.lblHuongDan);
            this.gbxEditor.Controls.Add(this.btnThemHP);
            this.gbxEditor.Controls.Add(this.btnXuatPdf);
            this.gbxEditor.Dock = DockStyle.Bottom;
            this.gbxEditor.Location = new Point(0, 569);
            this.gbxEditor.Name = "gbxEditor";
            this.gbxEditor.Size = new Size(1200, 75);
            this.gbxEditor.TabIndex = 1;
            this.gbxEditor.TabStop = false;
            this.gbxEditor.Text = "Thao tác nhanh";
            // 
            this.lblHuongDan.AutoSize = true;
            this.lblHuongDan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblHuongDan.ForeColor = Color.FromArgb(22, 73, 126);
            this.lblHuongDan.Location = new Point(20, 30);
            this.lblHuongDan.Text = "Click mũi tên ở ô PLO để THÊM/SỬA ký hiệu  •  Chọn dòng trống (hoặc nhấn Delete) để XÓA liên kết";
            // 
            this.btnThemHP.Location = new Point(758, 24);
            this.btnThemHP.Size = new Size(170, 34);
            this.btnThemHP.Text = "Thêm học phần mới";
            this.btnThemHP.UseVisualStyleBackColor = true;
            this.btnThemHP.Click += new System.EventHandler(this.btnThemHP_Click);
            // 
            this.btnXuatPdf.BackColor = Color.FromArgb(220, 53, 69);
            this.btnXuatPdf.FlatAppearance.BorderSize = 0;
            this.btnXuatPdf.FlatStyle = FlatStyle.Flat;
            this.btnXuatPdf.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnXuatPdf.ForeColor = Color.White;
            this.btnXuatPdf.Location = new Point(962, 24);
            this.btnXuatPdf.Size = new Size(170, 34);
            this.btnXuatPdf.Text = "Xuất ma trận PDF";
            this.btnXuatPdf.UseVisualStyleBackColor = false;
            this.btnXuatPdf.Click += new System.EventHandler(this.btnXuatPdf_Click);
            // 
            // frmMaTranCTDT
            // 
            this.ClientSize = new Size(1200, 644);
            this.Controls.Add(this.dgvMain);
            this.Controls.Add(this.gbxEditor);
            this.Controls.Add(this.panelFilter);
            this.Name = "frmMaTranCTDT";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Ma Trận Học Phần - PLO";
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            this.gbxEditor.ResumeLayout(false);
            this.gbxEditor.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private Panel panelFilter;
        private ComboBox cboCTDT;
        private Label labelCTDT;
        private Label lblLocKhoi, lblLocLoai, lblLocTen;
        private ComboBox cboLocKhoi, cboLocLoai;
        private TextBox txtLocTen;
        private Button btnXoaLoc;
        private DataGridView dgvMain;
        private GroupBox gbxEditor;
        private Label lblHuongDan;
        private Button btnThemHP, btnXuatPdf;
    }
}