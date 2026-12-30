using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.menuStripMain = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKhoa = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCTDT = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHocPhan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHPCL = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLop = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGiangVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGV = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOBE = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPLO = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCLO = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCLOPLO = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhGia = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDiem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhapDiem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKetQua = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCaoTK = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHeSo = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStripMain
            // 
            this.menuStripMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuDanhMuc,
            this.mnuGiangVien,
            this.mnuOBE,
            this.mnuDiem,
            this.mnuBaoCao,
            this.mnuHeSo});
            this.menuStripMain.Location = new System.Drawing.Point(0, 0);
            this.menuStripMain.Name = "menuStripMain";
            this.menuStripMain.Size = new System.Drawing.Size(1200, 28);
            this.menuStripMain.TabIndex = 0;
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuThoat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(88, 24);
            this.mnuHeThong.Text = "Hệ Thống";
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(130, 26);
            this.mnuThoat.Text = "Đăng Xuất";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuKhoa,
            this.mnuCTDT,
            this.mnuHocPhan,
            this.mnuHPCL,
            this.mnuLop});
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(90, 24);
            this.mnuDanhMuc.Text = "Danh Mục";
            // 
            // mnuKhoa
            // 
            this.mnuKhoa.Name = "mnuKhoa";
            this.mnuKhoa.Size = new System.Drawing.Size(241, 26);
            this.mnuKhoa.Text = "Danh Sách Khoa";
            this.mnuKhoa.Click += new System.EventHandler(this.mnuKhoa_Click);
            // 
            // mnuCTDT
            // 
            this.mnuCTDT.Name = "mnuCTDT";
            this.mnuCTDT.Size = new System.Drawing.Size(241, 26);
            this.mnuCTDT.Text = "Chương Trình Đào Tạo";
            this.mnuCTDT.Click += new System.EventHandler(this.mnuCTDT_Click);
            // 
            // mnuHocPhan
            // 
            this.mnuHocPhan.Name = "mnuHocPhan";
            this.mnuHocPhan.Size = new System.Drawing.Size(241, 26);
            this.mnuHocPhan.Text = "Học Phần";
            this.mnuHocPhan.Click += new System.EventHandler(this.mnuHocPhan_Click);
            // 
            // mnuHPCL
            // 
            this.mnuHPCL.Name = "mnuHPCL";
            this.mnuHPCL.Size = new System.Drawing.Size(241, 26);
            this.mnuHPCL.Text = "Học Phần Cốt Lõi";
            //this.mnuHPCL.Click += new System.EventHandler(this.mnuHPCL_Click);
            // 
            // mnuLop
            // 
            this.mnuLop.Name = "mnuLop";
            this.mnuLop.Size = new System.Drawing.Size(241, 26);
            this.mnuLop.Text = "Lớp – Khóa Học";
            this.mnuLop.Click += new System.EventHandler(this.mnuLop_Click);
            // 
            // mnuGiangVien
            // 
            this.mnuGiangVien.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuGV});
            this.mnuGiangVien.Name = "mnuGiangVien";
            this.mnuGiangVien.Size = new System.Drawing.Size(95, 24);
            this.mnuGiangVien.Text = "Giảng Viên";
            // 
            // mnuGV
            // 
            this.mnuGV.Name = "mnuGV";
            this.mnuGV.Size = new System.Drawing.Size(236, 26);
            this.mnuGV.Text = "Quản Lý Tài Khoản";
            this.mnuGV.Click += new System.EventHandler(this.mnuGV_Click);
            // 
            // mnuOBE
            // 
            this.mnuOBE.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPLO,
            this.mnuCLO,
            this.mnuCLOPLO,
            this.mnuDanhGia});
            this.mnuOBE.Name = "mnuOBE";
            this.mnuOBE.Size = new System.Drawing.Size(51, 24);
            this.mnuOBE.Text = "OBE";
            // 
            // mnuPLO
            // 
            this.mnuPLO.Name = "mnuPLO";
            this.mnuPLO.Size = new System.Drawing.Size(253, 26);
            this.mnuPLO.Text = "Chuẩn Đầu Ra PLO";
            this.mnuPLO.Click += new System.EventHandler(this.mnuPLO_Click);
            // 
            // mnuCLO
            // 
            this.mnuCLO.Name = "mnuCLO";
            this.mnuCLO.Size = new System.Drawing.Size(253, 26);
            this.mnuCLO.Text = "Chuẩn Đầu Ra CLO";
            this.mnuCLO.Click += new System.EventHandler(this.mnuCLO_Click);
            // 
            // mnuCLOPLO
            // 
            this.mnuCLOPLO.Name = "mnuCLOPLO";
            this.mnuCLOPLO.Size = new System.Drawing.Size(253, 26);
            this.mnuCLOPLO.Text = "Ma Trận CLO – PLO";
            this.mnuCLOPLO.Click += new System.EventHandler(this.mnuCLOPLO_Click);
            // 
            // mnuDanhGia
            // 
            this.mnuDanhGia.Name = "mnuDanhGia";
            this.mnuDanhGia.Size = new System.Drawing.Size(253, 26);
            this.mnuDanhGia.Text = "Kế Hoạch Đánh Giá OBE";
            this.mnuDanhGia.Click += new System.EventHandler(this.mnuDanhGia_Click);
            // 
            // mnuDiem
            // 
            this.mnuDiem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNhapDiem});
            this.mnuDiem.Name = "mnuDiem";
            this.mnuDiem.Size = new System.Drawing.Size(59, 24);
            this.mnuDiem.Text = "Điểm";
            // 
            // mnuNhapDiem
            // 
            this.mnuNhapDiem.Name = "mnuNhapDiem";
            this.mnuNhapDiem.Size = new System.Drawing.Size(201, 26);
            this.mnuNhapDiem.Text = "Nhập Điểm CĐR";
            this.mnuNhapDiem.Click += new System.EventHandler(this.mnuNhapDiem_Click);
            // 
            // mnuBaoCao
            // 
            this.mnuBaoCao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuKetQua,
            this.mnuBaoCaoTK});
            this.mnuBaoCao.Name = "mnuBaoCao";
            this.mnuBaoCao.Size = new System.Drawing.Size(79, 24);
            this.mnuBaoCao.Text = "Báo Cáo";
            // 
            // mnuKetQua
            // 
            this.mnuKetQua.Name = "mnuKetQua";
            this.mnuKetQua.Size = new System.Drawing.Size(248, 26);
            this.mnuKetQua.Text = "Tổng Hợp Kết Quả OBE";
            this.mnuKetQua.Click += new System.EventHandler(this.mnuKetQua_Click);
            // 
            // mnuBaoCaoTK
            // 
            this.mnuBaoCaoTK.Name = "mnuBaoCaoTK";
            this.mnuBaoCaoTK.Size = new System.Drawing.Size(248, 26);
            this.mnuBaoCaoTK.Text = "Báo Cáo – Thống Kê";
            this.mnuBaoCaoTK.Click += new System.EventHandler(this.mnuBaoCaoTK_Click);
            // 
            // mnuHeSo
            // 
            this.mnuHeSo.Name = "mnuHeSo";
            this.mnuHeSo.Size = new System.Drawing.Size(63, 24);
            this.mnuHeSo.Text = "Hệ Số";
            this.mnuHeSo.Click += new System.EventHandler(this.mnuHeSo_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.menuStripMain);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStripMain;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Chương Trình Đào Tạo - OBE";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStripMain.ResumeLayout(false);
            this.menuStripMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private MenuStrip menuStripMain;
        private ToolStripMenuItem mnuHeThong, mnuThoat, mnuDanhMuc, mnuKhoa, mnuCTDT, mnuHocPhan, mnuHPCL, mnuLop, mnuGiangVien, mnuGV, mnuOBE, mnuPLO, mnuCLO, mnuCLOPLO, mnuDanhGia, mnuDiem, mnuNhapDiem, mnuBaoCao, mnuKetQua, mnuBaoCaoTK, mnuHeSo;
    }
}