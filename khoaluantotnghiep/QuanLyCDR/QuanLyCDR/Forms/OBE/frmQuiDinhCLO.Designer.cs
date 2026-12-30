using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.OBE
{
    partial class frmQuiDinhCLO
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.panelFilter = new Panel();
            this.lblLocCTDT = new Label(); this.cboLocCTDT = new ComboBox();
            this.labelHP = new Label(); this.cboHocPhan = new ComboBox();
            this.lblLocBoMon = new Label(); this.cboLocBoMon = new ComboBox();
            this.lblLocTen = new Label(); this.txtLocTen = new TextBox();
            this.btnXoaLoc = new Button();
            this.dgvCLO = new DataGridView();
            this.gbxEditor = new GroupBox();
            this.labelDanhSach = new Label(); this.txtDanhSachMaCLO = new TextBox();
            this.lblHuongDan = new Label();
            this.btnTuSinh = new Button();
            this.btnLuu = new Button(); this.btnLamMoi = new Button();
            this.panelFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCLO)).BeginInit();
            this.gbxEditor.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelFilter (+ bộ lọc CTĐT, học phần, bộ môn, tìm môn)
            // 
            this.panelFilter.Dock = DockStyle.Top; this.panelFilter.Height = 50;
            this.panelFilter.Controls.Add(this.lblLocCTDT); this.panelFilter.Controls.Add(this.cboLocCTDT);
            this.panelFilter.Controls.Add(this.labelHP); this.panelFilter.Controls.Add(this.cboHocPhan);
            this.panelFilter.Controls.Add(this.lblLocBoMon); this.panelFilter.Controls.Add(this.cboLocBoMon);
            this.panelFilter.Controls.Add(this.lblLocTen); this.panelFilter.Controls.Add(this.txtLocTen);
            this.panelFilter.Controls.Add(this.btnXoaLoc);
            // 
            this.lblLocCTDT.AutoSize = true; this.lblLocCTDT.Location = new Point(10, 15); this.lblLocCTDT.Text = "CTĐT:";
            this.cboLocCTDT.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLocCTDT.Location = new Point(52, 12); this.cboLocCTDT.Size = new Size(145, 24);
            this.cboLocCTDT.SelectedIndexChanged += new System.EventHandler(this.cboLocCTDT_SelectedIndexChanged);
            // 
            this.labelHP.AutoSize = true; this.labelHP.Location = new Point(206, 15); this.labelHP.Text = "Học phần:";
            this.cboHocPhan.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboHocPhan.Location = new Point(272, 12); this.cboHocPhan.Size = new Size(245, 24);
            this.cboHocPhan.SelectedIndexChanged += new System.EventHandler(this.cboHocPhan_SelectedIndexChanged);
            // 
            this.lblLocBoMon.AutoSize = true; this.lblLocBoMon.Location = new Point(526, 15); this.lblLocBoMon.Text = "Bộ môn:";
            this.cboLocBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLocBoMon.Location = new Point(584, 12); this.cboLocBoMon.Size = new Size(150, 24);
            this.cboLocBoMon.SelectedIndexChanged += new System.EventHandler(this.cboLocBoMon_SelectedIndexChanged);
            // 
            this.lblLocTen.AutoSize = true; this.lblLocTen.Location = new Point(742, 15); this.lblLocTen.Text = "Tìm môn:";
            this.txtLocTen.Location = new Point(802, 12); this.txtLocTen.Size = new Size(115, 22);
            this.txtLocTen.TextChanged += new System.EventHandler(this.txtLocTen_TextChanged);
            // 
            this.btnXoaLoc.Location = new Point(925, 10); this.btnXoaLoc.Size = new Size(65, 26);
            this.btnXoaLoc.Text = "Xóa"; this.btnXoaLoc.UseVisualStyleBackColor = true;
            this.btnXoaLoc.Click += new System.EventHandler(this.btnXoaLoc_Click);
            // 
            // dgvCLO
            // 
            this.dgvCLO.Dock = DockStyle.Fill; this.dgvCLO.ReadOnly = true;
            this.dgvCLO.AllowUserToAddRows = false;
            this.dgvCLO.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCLO.BackgroundColor = Color.White; this.dgvCLO.Name = "dgvCLO";
            // 
            // gbxEditor
            // 
            this.gbxEditor.Dock = DockStyle.Bottom; this.gbxEditor.Height = 130;
            this.gbxEditor.Text = "Quy định danh sách CLO";
            this.gbxEditor.Controls.Add(this.labelDanhSach);
            this.gbxEditor.Controls.Add(this.txtDanhSachMaCLO);
            this.gbxEditor.Controls.Add(this.lblHuongDan);
            this.gbxEditor.Controls.Add(this.btnLuu);
            this.gbxEditor.Controls.Add(this.btnLamMoi);
            this.gbxEditor.Controls.Add(this.btnTuSinh);
            // 
            this.labelDanhSach.AutoSize = true; this.labelDanhSach.Location = new Point(20, 30); this.labelDanhSach.Text = "Danh sách mã CLO:";
            this.txtDanhSachMaCLO.Location = new Point(160, 27); this.txtDanhSachMaCLO.Size = new Size(420, 22);
            this.btnLuu.Location = new Point(600, 25); this.btnLuu.Size = new Size(170, 34); this.btnLuu.Text = "Lưu danh sách CLO";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            this.btnLamMoi.Location = new Point(780, 25); this.btnLamMoi.Size = new Size(90, 34); this.btnLamMoi.Text = "Nạp lại";
            this.btnLamMoi.Click += new System.EventHandler(this.btnNapLai_Click);
            // 
            this.lblHuongDan.Location = new Point(20, 68);
            this.lblHuongDan.Size = new Size(560, 42);
            this.lblHuongDan.ForeColor = Color.FromArgb(22, 73, 126);
            this.lblHuongDan.Text = "Ví dụ: CLO1, CLO2, CLO3 — cách nhau dấu phẩy. Cột \"TC đang dùng\" > 0 nghĩa là CLO đã bị khóa, không gỡ được.";
            // 
            this.btnTuSinh.BackColor = Color.LightGreen;
            this.btnTuSinh.FlatStyle = FlatStyle.Flat;
            this.btnTuSinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnTuSinh.Location = new Point(600, 65);
            this.btnTuSinh.Size = new Size(270, 34);
            this.btnTuSinh.Text = "Tự động sinh CLO từ Ma trận PLO";
            this.btnTuSinh.UseVisualStyleBackColor = false;
            this.btnTuSinh.Click += new System.EventHandler(this.btnTuSinh_Click);
            this.btnTuSinh.BringToFront();
            // 
            // form
            // 
            this.ClientSize = new Size(1000, 600);
            this.Controls.Add(this.dgvCLO); this.Controls.Add(this.gbxEditor); this.Controls.Add(this.panelFilter);
            this.Name = "frmQuiDinhCLO"; this.Text = "Quy Định Danh Sách CLO";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.panelFilter.ResumeLayout(false); this.panelFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCLO)).EndInit();
            this.gbxEditor.ResumeLayout(false); this.gbxEditor.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private Panel panelFilter; private Label lblLocCTDT, labelHP; private ComboBox cboLocCTDT, cboHocPhan;
        private Label lblLocBoMon, lblLocTen; private ComboBox cboLocBoMon; private TextBox txtLocTen; private Button btnXoaLoc;
        private DataGridView dgvCLO;
        private GroupBox gbxEditor;
        private Label labelDanhSach, lblHuongDan;
        private TextBox txtDanhSachMaCLO;
        private Button btnTuSinh, btnLuu, btnLamMoi;
    }
}