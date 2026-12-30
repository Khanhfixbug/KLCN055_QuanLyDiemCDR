using System.Windows.Forms;
using System.Drawing;        

namespace QuanLyCDR.Forms.OBE
{
    partial class frmBCN_CongBoDiem
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool d) { if (d && components != null) components.Dispose(); base.Dispose(d); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.splitMain = new SplitContainer();
            this.panelLeft = new Panel();
            this.dgvLop = new DataGridView();
            this.lblLeftTitle = new Label();
            this.panelRight = new Panel();
            this.tabControl = new TabControl();
            this.tabGPA = new TabPage();
            this.dgvGPA = new DataGridView();
            this.tabCLO = new TabPage();
            this.dgvCLO = new DataGridView();
            this.tabCDR = new TabPage();
            this.dgvCDR = new DataGridView();
            this.panelHeader = new Panel();
            this.lblThongTinLop = new Label();
            this.lblTrangThai = new Label();
            this.btnCongBo = new Button();
            this.btnLamMoi = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).BeginInit();
            this.panelRight.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabGPA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGPA)).BeginInit();
            this.tabCLO.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCLO)).BeginInit();
            this.tabCDR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCDR)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();

            // splitMain
            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.FixedPanel = FixedPanel.Panel1;
            this.splitMain.SplitterDistance = 380;

            // panelLeft
            this.panelLeft.Dock = DockStyle.Fill;
            this.panelLeft.Controls.Add(this.dgvLop);
            this.panelLeft.Controls.Add(this.lblLeftTitle);

            this.lblLeftTitle.Dock = DockStyle.Top;
            this.lblLeftTitle.Height = 32;
            this.lblLeftTitle.BackColor = Color.SteelBlue;
            this.lblLeftTitle.ForeColor = Color.White;
            this.lblLeftTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblLeftTitle.TextAlign = ContentAlignment.MiddleLeft;
            this.lblLeftTitle.Padding = new Padding(10, 0, 0, 0);
            this.lblLeftTitle.Text = "Danh sách lớp TBM đã ký";

            this.dgvLop.Dock = DockStyle.Fill;
            this.dgvLop.ReadOnly = true;
            this.dgvLop.AllowUserToAddRows = false;
            this.dgvLop.AllowUserToDeleteRows = false;
            this.dgvLop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvLop.MultiSelect = false;
            this.dgvLop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLop.BackgroundColor = Color.White;

            // panelRight
            this.panelRight.Dock = DockStyle.Fill;
            this.panelRight.Controls.Add(this.tabControl);
            this.panelRight.Controls.Add(this.panelHeader);

            // panelHeader
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 70;
            this.panelHeader.BackColor = Color.WhiteSmoke;
            this.panelHeader.Controls.Add(this.lblThongTinLop);
            this.panelHeader.Controls.Add(this.lblTrangThai);
            this.panelHeader.Controls.Add(this.btnCongBo);
            this.panelHeader.Controls.Add(this.btnLamMoi);

            this.lblThongTinLop.Location = new Point(12, 10);
            this.lblThongTinLop.Size = new Size(600, 22);
            this.lblThongTinLop.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblThongTinLop.ForeColor = Color.DarkBlue;
            this.lblThongTinLop.Text = "(Chọn lớp ở danh sách bên trái)";

            this.lblTrangThai.Location = new Point(12, 34);
            this.lblTrangThai.Size = new Size(400, 20);
            this.lblTrangThai.ForeColor = Color.DarkOrange;

            this.btnCongBo.Location = new Point(630, 20);
            this.btnCongBo.Size = new Size(180, 36);
            this.btnCongBo.BackColor = Color.SeaGreen;
            this.btnCongBo.ForeColor = Color.White;
            this.btnCongBo.FlatStyle = FlatStyle.Flat;
            this.btnCongBo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCongBo.Text = "CÔNG BỐ ĐIỂM";
            this.btnCongBo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnCongBo.Enabled = false;

            this.btnLamMoi.Location = new Point(820, 20);
            this.btnLamMoi.Size = new Size(90, 36);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // tabControl
            this.tabControl.Dock = DockStyle.Fill;
            this.tabControl.Font = new Font("Segoe UI", 10F);

            // tabGPA
            this.tabGPA.Text = "Bảng điểm GPA";
            this.tabGPA.Controls.Add(this.dgvGPA);
            this.dgvGPA.Dock = DockStyle.Fill;
            this.dgvGPA.ReadOnly = true;
            this.dgvGPA.AllowUserToAddRows = false;
            this.dgvGPA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGPA.BackgroundColor = Color.White;

            // tabCLO
            this.tabCLO.Text = "Thống kê CLO";
            this.tabCLO.Controls.Add(this.dgvCLO);
            this.dgvCLO.Dock = DockStyle.Fill;
            this.dgvCLO.ReadOnly = true;
            this.dgvCLO.AllowUserToAddRows = false;
            this.dgvCLO.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCLO.BackgroundColor = Color.White;

            // tabCDR
            this.tabCDR.Text = "Chuẩn đầu ra (CDR)";
            this.tabCDR.Controls.Add(this.dgvCDR);
            this.dgvCDR.Dock = DockStyle.Fill;
            this.dgvCDR.ReadOnly = true;
            this.dgvCDR.AllowUserToAddRows = false;
            this.dgvCDR.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCDR.BackgroundColor = Color.White;

            // splitMain panels
            this.splitMain.Panel1.Controls.Add(this.panelLeft);
            this.splitMain.Panel2.Controls.Add(this.panelRight);

            // Form
            this.ClientSize = new Size(1280, 720);
            this.Controls.Add(this.splitMain);
            this.Name = "frmBCN_CongBoDiem";
            this.Text = "BCN Khoa — Công Bố Điểm & Kết Quả CDR";
            this.StartPosition = FormStartPosition.CenterScreen;

            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabGPA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGPA)).EndInit();
            this.tabCLO.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCLO)).EndInit();
            this.tabCDR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCDR)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        #endregion

        private SplitContainer splitMain;
        private Panel panelLeft, panelRight, panelHeader;
        private Label lblLeftTitle, lblThongTinLop, lblTrangThai;
        private DataGridView dgvLop, dgvGPA, dgvCLO, dgvCDR;
        private TabControl tabControl;
        private TabPage tabGPA, tabCLO, tabCDR;
        private Button btnCongBo, btnLamMoi;
    }
}