using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.HeSo
{
    partial class frmHeSo
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.splitContainerHeSo = new SplitContainer();
            this.dgvHeSoDong = new DataGridView(); this.dgvHeSoThoiGian = new DataGridView();
            this.groupBoxHeSoDongEditor = new GroupBox();
            this.labelMaHSD = new Label(); this.txtMaHSD = new TextBox();
            this.labelSoSinhVien = new Label(); this.txtSoSinhVien = new TextBox();
            this.labelSoGioChuan = new Label(); this.txtSoGioChuan = new TextBox();
            this.labelNgayLap = new Label(); this.dtpNgayLap = new DateTimePicker();
            this.btnThemHSD = new Button(); this.btnSuaHSD = new Button(); this.btnXoaHSD = new Button(); this.btnLamMoiHSD = new Button();
            this.groupBoxHeSoTGEditor = new GroupBox();
            this.labelMaHSTG = new Label(); this.txtMaHSTG = new TextBox();
            this.labelTietBatDau = new Label(); this.txtTietBatDau = new TextBox();
            this.labelHeSoTG = new Label(); this.txtHeSoTG = new TextBox();
            this.btnThemHSTG = new Button(); this.btnSuaHSTG = new Button(); this.btnXoaHSTG = new Button(); this.btnLamMoiHSTG = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerHeSo)).BeginInit();
            this.splitContainerHeSo.SuspendLayout();
            this.splitContainerHeSo.Panel1.SuspendLayout(); this.splitContainerHeSo.Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHeSoDong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHeSoThoiGian)).BeginInit();
            this.SuspendLayout();
            // split
            this.splitContainerHeSo.Dock = DockStyle.Fill;
            this.splitContainerHeSo.Orientation = Orientation.Horizontal;
            this.splitContainerHeSo.SplitterDistance = 380;
            this.splitContainerHeSo.Panel1.Controls.Add(this.dgvHeSoThoiGian);
            this.splitContainerHeSo.Panel1.Controls.Add(this.dgvHeSoDong);
            this.splitContainerHeSo.Panel2.Controls.Add(this.groupBoxHeSoTGEditor);
            this.splitContainerHeSo.Panel2.Controls.Add(this.groupBoxHeSoDongEditor);
            // 2 lưới
            this.dgvHeSoDong.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvHeSoDong.Location = new Point(10, 10); this.dgvHeSoDong.Size = new Size(1120, 175);
            this.dgvHeSoDong.ReadOnly = true; this.dgvHeSoDong.AllowUserToAddRows = false;
            this.dgvHeSoDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHeSoDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHeSoDong.BackgroundColor = Color.White; this.dgvHeSoDong.Name = "dgvHeSoDong";
            this.dgvHeSoThoiGian.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvHeSoThoiGian.Location = new Point(10, 195); this.dgvHeSoThoiGian.Size = new Size(1120, 175);
            this.dgvHeSoThoiGian.ReadOnly = true; this.dgvHeSoThoiGian.AllowUserToAddRows = false;
            this.dgvHeSoThoiGian.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHeSoThoiGian.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHeSoThoiGian.BackgroundColor = Color.White; this.dgvHeSoThoiGian.Name = "dgvHeSoThoiGian";
            // nhóm Hệ số đóng
            this.groupBoxHeSoDongEditor.Location = new Point(10, 10); this.groupBoxHeSoDongEditor.Size = new Size(550, 240);
            this.groupBoxHeSoDongEditor.TabStop = false; this.groupBoxHeSoDongEditor.Text = "Hệ Số Đóng";
            this.groupBoxHeSoDongEditor.Controls.Add(this.labelMaHSD); this.groupBoxHeSoDongEditor.Controls.Add(this.txtMaHSD);
            this.groupBoxHeSoDongEditor.Controls.Add(this.labelSoSinhVien); this.groupBoxHeSoDongEditor.Controls.Add(this.txtSoSinhVien);
            this.groupBoxHeSoDongEditor.Controls.Add(this.labelSoGioChuan); this.groupBoxHeSoDongEditor.Controls.Add(this.txtSoGioChuan);
            this.groupBoxHeSoDongEditor.Controls.Add(this.labelNgayLap); this.groupBoxHeSoDongEditor.Controls.Add(this.dtpNgayLap);
            this.groupBoxHeSoDongEditor.Controls.Add(this.btnThemHSD); this.groupBoxHeSoDongEditor.Controls.Add(this.btnSuaHSD);
            this.groupBoxHeSoDongEditor.Controls.Add(this.btnXoaHSD); this.groupBoxHeSoDongEditor.Controls.Add(this.btnLamMoiHSD);
            this.labelMaHSD.AutoSize = true; this.labelMaHSD.Location = new Point(20, 30); this.labelMaHSD.Text = "Mã HSD:";
            this.txtMaHSD.Location = new Point(150, 27); this.txtMaHSD.Size = new Size(200, 22);
            this.labelSoSinhVien.AutoSize = true; this.labelSoSinhVien.Location = new Point(20, 65); this.labelSoSinhVien.Text = "Số SV:";
            this.txtSoSinhVien.Location = new Point(150, 62); this.txtSoSinhVien.Size = new Size(200, 22);
            this.labelSoGioChuan.AutoSize = true; this.labelSoGioChuan.Location = new Point(20, 100); this.labelSoGioChuan.Text = "Số giờ chuẩn:";
            this.txtSoGioChuan.Location = new Point(150, 97); this.txtSoGioChuan.Size = new Size(200, 22);
            this.labelNgayLap.AutoSize = true; this.labelNgayLap.Location = new Point(20, 135); this.labelNgayLap.Text = "Ngày lập:";
            this.dtpNgayLap.Format = DateTimePickerFormat.Short;
            this.dtpNgayLap.Location = new Point(150, 132); this.dtpNgayLap.Size = new Size(200, 22);
            this.btnThemHSD.Location = new Point(20, 175); this.btnThemHSD.Size = new Size(100, 32); this.btnThemHSD.Text = "Thêm";
            this.btnSuaHSD.Location = new Point(130, 175); this.btnSuaHSD.Size = new Size(100, 32); this.btnSuaHSD.Text = "Sửa";
            this.btnXoaHSD.Location = new Point(240, 175); this.btnXoaHSD.Size = new Size(100, 32); this.btnXoaHSD.Text = "Xóa";
            this.btnLamMoiHSD.Location = new Point(350, 175); this.btnLamMoiHSD.Size = new Size(100, 32); this.btnLamMoiHSD.Text = "Làm Mới";
            // nhóm Hệ số thời gian
            this.groupBoxHeSoTGEditor.Location = new Point(570, 10); this.groupBoxHeSoTGEditor.Size = new Size(550, 240);
            this.groupBoxHeSoTGEditor.TabStop = false; this.groupBoxHeSoTGEditor.Text = "Hệ Số Thời Gian";
            this.groupBoxHeSoTGEditor.Controls.Add(this.labelMaHSTG); this.groupBoxHeSoTGEditor.Controls.Add(this.txtMaHSTG);
            this.groupBoxHeSoTGEditor.Controls.Add(this.labelTietBatDau); this.groupBoxHeSoTGEditor.Controls.Add(this.txtTietBatDau);
            this.groupBoxHeSoTGEditor.Controls.Add(this.labelHeSoTG); this.groupBoxHeSoTGEditor.Controls.Add(this.txtHeSoTG);
            this.groupBoxHeSoTGEditor.Controls.Add(this.btnThemHSTG); this.groupBoxHeSoTGEditor.Controls.Add(this.btnSuaHSTG);
            this.groupBoxHeSoTGEditor.Controls.Add(this.btnXoaHSTG); this.groupBoxHeSoTGEditor.Controls.Add(this.btnLamMoiHSTG);
            this.labelMaHSTG.AutoSize = true; this.labelMaHSTG.Location = new Point(20, 30); this.labelMaHSTG.Text = "Mã HSTG:";
            this.txtMaHSTG.Location = new Point(150, 27); this.txtMaHSTG.Size = new Size(200, 22);
            this.labelTietBatDau.AutoSize = true; this.labelTietBatDau.Location = new Point(20, 65); this.labelTietBatDau.Text = "Tiết bắt đầu:";
            this.txtTietBatDau.Location = new Point(150, 62); this.txtTietBatDau.Size = new Size(200, 22);
            this.labelHeSoTG.AutoSize = true; this.labelHeSoTG.Location = new Point(20, 100); this.labelHeSoTG.Text = "Hệ số TG:";
            this.txtHeSoTG.Location = new Point(150, 97); this.txtHeSoTG.Size = new Size(200, 22);
            this.btnThemHSTG.Location = new Point(20, 175); this.btnThemHSTG.Size = new Size(100, 32); this.btnThemHSTG.Text = "Thêm";
            this.btnSuaHSTG.Location = new Point(130, 175); this.btnSuaHSTG.Size = new Size(100, 32); this.btnSuaHSTG.Text = "Sửa";
            this.btnXoaHSTG.Location = new Point(240, 175); this.btnXoaHSTG.Size = new Size(100, 32); this.btnXoaHSTG.Text = "Xóa";
            this.btnLamMoiHSTG.Location = new Point(350, 175); this.btnLamMoiHSTG.Size = new Size(100, 32); this.btnLamMoiHSTG.Text = "Làm Mới";
            // form
            this.ClientSize = new Size(1150, 640);
            this.Controls.Add(this.splitContainerHeSo);
            this.Name = "frmHeSo"; this.Text = "Hệ Số";
            this.StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dgvHeSoDong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHeSoThoiGian)).EndInit();
            this.splitContainerHeSo.Panel1.ResumeLayout(false);
            this.splitContainerHeSo.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerHeSo)).EndInit();
            this.splitContainerHeSo.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        #endregion
        private SplitContainer splitContainerHeSo;
        private DataGridView dgvHeSoDong, dgvHeSoThoiGian;
        private GroupBox groupBoxHeSoDongEditor, groupBoxHeSoTGEditor;
        private Label labelMaHSD, labelSoSinhVien, labelSoGioChuan, labelNgayLap, labelMaHSTG, labelTietBatDau, labelHeSoTG;
        private TextBox txtMaHSD, txtSoSinhVien, txtSoGioChuan, txtMaHSTG, txtTietBatDau, txtHeSoTG;
        private DateTimePicker dtpNgayLap;
        private Button btnThemHSD, btnSuaHSD, btnXoaHSD, btnLamMoiHSD, btnThemHSTG, btnSuaHSTG, btnXoaHSTG, btnLamMoiHSTG;
    }
}