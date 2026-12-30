using System;
using System.Data;
using System.Drawing;
using System.Net.Http;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.TBMBCN
{
    /// <summary>Phần chung: chọn CTĐT + khóa, nạp bảng từ API (giống trang Kết quả PLO / Dự kiến tốt nghiệp trên web).</summary>
    public abstract class FormTheoKhoa : FormCoLuoi
    {
        protected readonly ComboBox cboCTDT = Combo(300);
        protected readonly ComboBox cboKhoa = Combo(110);
        protected DataTable BangXuat;
        private bool _dangNap;
        private const string TAT_CA = "Tất cả";

        protected FormTheoKhoa(string tieuDe) : base(tieuDe)
        {
            Thanh.Controls.AddRange(new Control[]
            {
                Nhan("CTĐT:"), cboCTDT, Nhan("Khóa:"), cboKhoa,
                Nut("Xem", (s, e) => Xem(), 80),
                Nut("Xuất Excel", (s, e) => { if (BangXuat != null) ExcelHelper.XuatExcel(BangXuat, TenFileXuat()); }, 100)
            });
            cboCTDT.SelectedIndexChanged += (s, e) => { if (!_dangNap) NapKhoa(); };
            Load += (s, e) => NapCTDT();
        }

        protected string MaCTDT { get { return cboCTDT.SelectedValue as string; } }
        protected string MaKhoa { get { return cboKhoa.SelectedItem as string == TAT_CA ? null : cboKhoa.SelectedItem as string; } }

        protected abstract void Xem();
        protected abstract string TenFileXuat();

        private void NapCTDT()
        {
            Chay(() =>
            {
                _dangNap = true;
                var dt = ApiClient.LayBang("api/tbmbcn/plo/ctdt");
                if (!dt.Columns.Contains("MaCTDT")) { dt.Columns.Add("MaCTDT"); dt.Columns.Add("TenCTDT"); }
                dt.Columns.Add("Hien", typeof(string), "MaCTDT + ' - ' + TenCTDT");
                cboCTDT.DisplayMember = "Hien"; cboCTDT.ValueMember = "MaCTDT"; cboCTDT.DataSource = dt;
                _dangNap = false;
                NapKhoa();
            });
            _dangNap = false;
        }

        private void NapKhoa()
        {
            cboKhoa.Items.Clear(); cboKhoa.Items.Add(TAT_CA);
            if (string.IsNullOrEmpty(MaCTDT)) { cboKhoa.SelectedIndex = 0; return; }
            Chay(() =>
            {
                foreach (DataRow r in ApiClient.LayBang("api/tbmbcn/plo/khoa" + ApiClient.Q(new { maCTDT = MaCTDT })).Rows)
                    cboKhoa.Items.Add(Convert.ToString(r["MaKhoa"]));
            });
            cboKhoa.SelectedIndex = 0;
        }
    }

    /// <summary>Kết quả đạt PLO theo CTĐT và khóa (TBM, BCN Khoa): bảng thống kê từng PLO và bảng điểm PLO từng sinh viên.</summary>
    public class frmKetQuaPLO : FormTheoKhoa
    {
        private readonly DataGridView luoiPLO = new DataGridView { Dock = DockStyle.Top, Height = 210 };

        public frmKetQuaPLO() : base("Kết quả đạt PLO theo khóa")
        {
            CauHinhLuoi(luoiPLO);
            var tach = new Splitter { Dock = DockStyle.Top, Height = 5, BackColor = Color.FromArgb(226, 232, 240) };
            Controls.Add(tach); Controls.Add(luoiPLO);
            // Thứ tự dock: thanh công cụ, bảng PLO, thanh chia ở trên; lưới sinh viên lấp phần còn lại
            Controls.SetChildIndex(Luoi, 0); Controls.SetChildIndex(tach, 1); Controls.SetChildIndex(luoiPLO, 2);
            Controls.SetChildIndex(NhanTrangThai, 3); Controls.SetChildIndex(Thanh, 4);
        }

        protected override string TenFileXuat() { return "KetQuaPLO_" + MaCTDT + (MaKhoa == null ? "" : "_" + MaKhoa); }

        protected override void Xem()
        {
            if (string.IsNullOrEmpty(MaCTDT)) return;
            Chay(() =>
            {
                var ds = ApiClient.GuiDataSet(HttpMethod.Get, "api/tbmbcn/plo/baocao" + ApiClient.Q(new { maCTDT = MaCTDT, maKhoa = MaKhoa }), null);
                luoiPLO.DataSource = ds.Tables[0];
                AnCot(luoiPLO, "PLOId");
                DatTieuDe(luoiPLO, "MaPLO", "Mã PLO", "NoiDungPLO", "Nội dung", "TongSVCoDiem", "SV có điểm", "SoSVDat", "SV đạt",
                          "TyLeDat", "Tỷ lệ đạt (%)", "DiemTB", "Điểm TB", "SoCLOCotLoi", "Số CLO cốt lõi");
                if (luoiPLO.Columns.Contains("NoiDungPLO")) luoiPLO.Columns["NoiDungPLO"].FillWeight = 300;
                Luoi.DataSource = ds.Tables[1];
                BangXuat = ds.Tables[1];
                var siSo = ds.Tables.Count > 2 && ds.Tables[2].Rows.Count > 0 ? Convert.ToString(ds.Tables[2].Rows[0][0]) : "0";
                NhanTrangThai.Text = "Sĩ số: " + siSo + " sinh viên. Chỉ tính học phần cốt lõi, lớp đã công bố; PLO đạt khi từ 4,0 (thang 10)."
                    + (siSo == "0" ? " CTĐT này chưa có khóa đào tạo hoặc sinh viên nào được gán." : "");
            });
        }
    }

    /// <summary>Sinh viên dự kiến tốt nghiệp: có điểm mọi PLO của CTĐT và mọi PLO đạt (BCN Khoa, Admin).</summary>
    public class frmDuKienTotNghiep : FormTheoKhoa
    {
        public frmDuKienTotNghiep() : base("Sinh viên dự kiến tốt nghiệp") { }

        protected override string TenFileXuat() { return "DuKienTotNghiep_" + MaCTDT + (MaKhoa == null ? "" : "_" + MaKhoa); }

        protected override void Xem()
        {
            if (string.IsNullOrEmpty(MaCTDT)) return;
            Chay(() =>
            {
                var ds = ApiClient.GuiDataSet(HttpMethod.Get, "api/tbmbcn/totnghiep" + ApiClient.Q(new { maCTDT = MaCTDT, maKhoa = MaKhoa }), null);
                Luoi.DataSource = ds.Tables[0];
                BangXuat = ds.Tables[0];
                AnCot(Luoi, "PLO chưa đạt");
                var t = ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0 ? ds.Tables[1].Rows[0] : null;
                int tong = t == null ? 0 : Convert.ToInt32(t["TongSVKhoa"]);
                NhanTrangThai.Text = tong == 0
                    ? "Chương trình này chưa có khóa đào tạo hoặc sinh viên nào được gán, nên chưa có dữ liệu xét tốt nghiệp."
                    : "Đủ điều kiện: " + t["SoSVDuDieuKien"] + " / " + tong + " sinh viên (có điểm mọi PLO và mọi PLO từ 4,0).";
            });
        }
    }
}
