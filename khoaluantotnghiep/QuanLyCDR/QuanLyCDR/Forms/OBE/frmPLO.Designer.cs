using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.OBE
{
    partial class frmPLO
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlLocCTDT = new Panel();
            this.labelLocCTDT = new Label();
            this.cboLocCTDT = new ComboBox();
            this.dgvMain = new DataGridView();
            this.gbxEditor = new GroupBox();
            this.labelCTDT = new Label(); this.cboCTDT = new ComboBox();
            this.labelMaPLO = new Label(); this.txtMaPLO = new TextBox();
            this.labelThuTu = new Label(); this.txtThuTu = new TextBox();
            this.labelNoiDung = new Label(); this.txtNoiDung = new TextBox();
            this.labelMucCN = new Label(); this.cboMucCN = new ComboBox();
            this.labelMucKS = new Label(); this.cboMucKS = new ComboBox();
            this.btnThem = new Button(); this.btnSua = new Button(); this.btnXoa = new Button(); this.btnLamMoi = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            this.pnlLocCTDT.SuspendLayout();
            this.gbxEditor.SuspendLayout();
            this.SuspendLayout();

            // ===== THANH LỌC THEO CTĐT (TRÊN CÙNG) =====
            this.pnlLocCTDT.Dock = DockStyle.Top;
            this.pnlLocCTDT.Height = 42;
            this.pnlLocCTDT.BackColor = Color.WhiteSmoke;
            this.pnlLocCTDT.Controls.Add(this.labelLocCTDT);
            this.pnlLocCTDT.Controls.Add(this.cboLocCTDT);

            this.labelLocCTDT.AutoSize = true;
            this.labelLocCTDT.Location = new Point(12, 12);
            this.labelLocCTDT.Text = "Lọc theo CTĐT:";

            this.cboLocCTDT.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLocCTDT.Location = new Point(110, 8);
            this.cboLocCTDT.Size = new Size(450, 24);
            this.cboLocCTDT.SelectedIndexChanged += new System.EventHandler(this.cboLocCTDT_SelectedIndexChanged);

            // ===== LƯỚI =====
            this.dgvMain.Dock = DockStyle.Top;
            this.dgvMain.Height = 320;
            this.dgvMain.Name = "dgvMain";
            this.dgvMain.ReadOnly = true;
            this.dgvMain.AllowUserToAddRows = false;
            this.dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ===== KHUNG CHỈNH SỬA =====
            this.gbxEditor.Dock = DockStyle.Fill;
            this.gbxEditor.TabStop = false;
            this.gbxEditor.Text = "Chỉnh sửa PLO";
            this.gbxEditor.Controls.Add(this.labelCTDT); this.gbxEditor.Controls.Add(this.cboCTDT);
            this.gbxEditor.Controls.Add(this.labelMaPLO); this.gbxEditor.Controls.Add(this.txtMaPLO);
            this.gbxEditor.Controls.Add(this.labelThuTu); this.gbxEditor.Controls.Add(this.txtThuTu);
            this.gbxEditor.Controls.Add(this.labelNoiDung); this.gbxEditor.Controls.Add(this.txtNoiDung);
            this.gbxEditor.Controls.Add(this.labelMucCN); this.gbxEditor.Controls.Add(this.cboMucCN);
            this.gbxEditor.Controls.Add(this.labelMucKS); this.gbxEditor.Controls.Add(this.cboMucKS);
            this.gbxEditor.Controls.Add(this.btnThem); this.gbxEditor.Controls.Add(this.btnSua);
            this.gbxEditor.Controls.Add(this.btnXoa); this.gbxEditor.Controls.Add(this.btnLamMoi);

            // hàng 1
            this.labelCTDT.AutoSize = true; this.labelCTDT.Location = new Point(20, 32); this.labelCTDT.Text = "Thuộc CTĐT:";
            this.cboCTDT.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboCTDT.Location = new Point(110, 28); this.cboCTDT.Size = new Size(300, 24);
            this.labelMaPLO.AutoSize = true; this.labelMaPLO.Location = new Point(430, 32); this.labelMaPLO.Text = "Mã PLO:";
            this.txtMaPLO.Location = new Point(500, 28); this.txtMaPLO.Size = new Size(90, 22);
            this.labelThuTu.AutoSize = true; this.labelThuTu.Location = new Point(610, 32); this.labelThuTu.Text = "Thứ tự:";
            this.txtThuTu.Location = new Point(670, 28); this.txtThuTu.Size = new Size(60, 22);
            // hàng 2
            this.labelNoiDung.AutoSize = true; this.labelNoiDung.Location = new Point(20, 68); this.labelNoiDung.Text = "Nội dung PLO:";
            this.txtNoiDung.Location = new Point(120, 64); this.txtNoiDung.Size = new Size(700, 22);
            // hàng 3
            this.labelMucCN.AutoSize = true; this.labelMucCN.Location = new Point(20, 104); this.labelMucCN.Text = "MĐNL cử nhân:";
            this.cboMucCN.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboMucCN.Location = new Point(130, 100); this.cboMucCN.Size = new Size(140, 24);
            this.labelMucKS.AutoSize = true; this.labelMucKS.Location = new Point(290, 104); this.labelMucKS.Text = "MĐNL kỹ sư:";
            this.cboMucKS.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboMucKS.Location = new Point(390, 100); this.cboMucKS.Size = new Size(140, 24);
            // hàng 4: nút
            this.btnThem.Location = new Point(20, 145); this.btnThem.Size = new Size(100, 34); this.btnThem.Text = "Thêm";
            this.btnSua.Location = new Point(130, 145); this.btnSua.Size = new Size(100, 34); this.btnSua.Text = "Sửa";
            this.btnXoa.Location = new Point(240, 145); this.btnXoa.Size = new Size(100, 34); this.btnXoa.Text = "Xóa";
            this.btnLamMoi.Location = new Point(350, 145); this.btnLamMoi.Size = new Size(100, 34); this.btnLamMoi.Text = "Làm mới";

            // sự kiện
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            this.dgvMain.SelectionChanged += new System.EventHandler(this.dgvMain_SelectionChanged);

           
            this.ClientSize = new Size(1100, 680);
            this.Controls.Add(this.gbxEditor);
            this.Controls.Add(this.dgvMain);
            this.Controls.Add(this.pnlLocCTDT);
            this.Name = "frmPLO";
            this.Text = "Chuẩn Đầu Ra PLO";
            this.StartPosition = FormStartPosition.CenterScreen;

            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            this.pnlLocCTDT.ResumeLayout(false);
            this.pnlLocCTDT.PerformLayout();
            this.gbxEditor.ResumeLayout(false);
            this.gbxEditor.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private Panel pnlLocCTDT;
        private Label labelLocCTDT;
        private ComboBox cboLocCTDT;
        private DataGridView dgvMain; private GroupBox gbxEditor;
        private Label labelCTDT, labelMaPLO, labelThuTu, labelNoiDung, labelMucCN, labelMucKS;
        private ComboBox cboCTDT, cboMucCN, cboMucKS;
        private TextBox txtMaPLO, txtThuTu, txtNoiDung;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
    }
}