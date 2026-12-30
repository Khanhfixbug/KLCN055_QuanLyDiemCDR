using System;
using System.Data;
using System.Net.Http;
using System.Windows.Forms;
using QuanLyCDR.Data;

namespace QuanLyCDR.Forms.TBMBCN
{
    /// <summary>TBM đặt hạn nhập điểm cho từng lớp hoặc cả học kỳ (giống trang Hạn nhập điểm trên web).</summary>
    public class frmHanNhapDiem : FormCoLuoi
    {
        private readonly ComboBox cboHocKy = Combo(200);
        private readonly DateTimePicker dtpHan = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 120, Margin = new Padding(2, 5, 8, 0) };
        private readonly CheckBox chkGhiDe = new CheckBox { Text = "Ghi đè hạn đã có", AutoSize = true, Margin = new Padding(6, 9, 4, 0) };
        private bool _dangNap;

        public frmHanNhapDiem() : base("Hạn nhập điểm của lớp học phần")
        {
            Thanh.Controls.AddRange(new Control[]
            {
                Nhan("Học kỳ:"), cboHocKy, Nhan("Hạn:"), dtpHan,
                Nut("Đặt cho lớp chọn", (s, e) => DatChoLop(true), 130),
                Nut("Xóa hạn lớp chọn", (s, e) => DatChoLop(false), 130),
                Nut("Đặt cả học kỳ", (s, e) => DatCaHocKy(), 120), chkGhiDe,
                Nut("Gửi email nhắc hạn ngay", (s, e) => GuiEmailNgay(), 170)
            });
            cboHocKy.SelectedIndexChanged += (s, e) => { if (!_dangNap) NapLop(); };
            Load += (s, e) => NapHocKy();
        }

        private int? HocKyChon
        {
            get { var v = cboHocKy.SelectedValue; return v == null || v == DBNull.Value || v is DataRowView ? (int?)null : Convert.ToInt32(v); }
        }

        private void NapHocKy()
        {
            Chay(() =>
            {
                _dangNap = true;
                var dt = ApiClient.LayBang("api/tbmbcn/hannhapdiem/hocky");
                cboHocKy.DisplayMember = "Ten"; cboHocKy.ValueMember = "HocKyId";
                cboHocKy.DataSource = dt;
                // Mặc định như web: học kỳ mới nhất có lớp của bộ môn (danh sách lớp đã sắp mới nhất trước)
                var tatCa = ApiClient.LayBang("api/tbmbcn/hannhapdiem/lop");
                if (tatCa.Rows.Count > 0 && tatCa.Columns.Contains("HocKyId")) cboHocKy.SelectedValue = tatCa.Rows[0]["HocKyId"];
                _dangNap = false;
                NapLop();
            });
            _dangNap = false;
        }

        private void NapLop()
        {
            Chay(() =>
            {
                var dt = ApiClient.LayBang("api/tbmbcn/hannhapdiem/lop" + ApiClient.Q(new { hocKyId = HocKyChon }));
                if (dt.Columns.Contains("TrangThaiDuyetDiem"))
                {
                    dt.Columns.Add("Trạng thái");
                    foreach (DataRow r in dt.Rows) r["Trạng thái"] = TenTrangThai(r["TrangThaiDuyetDiem"]);
                }
                Luoi.DataSource = dt;
                AnCot(Luoi, "LopHocPhanId", "HocKyId", "TrangThaiDuyetDiem");
                DatTieuDe(Luoi, "MaLopHP", "Mã lớp HP", "MaHocPhan", "Mã HP", "TenMonHoc", "Tên học phần", "HocKyNamHoc", "Học kỳ",
                          "SiSo", "Sĩ số", "HanNhapDiem", "Hạn nhập điểm");
                DinhDangNgay(Luoi, "HanNhapDiem", "dd/MM/yyyy");
                NhanTrangThai.Text = dt.Rows.Count + " lớp. Chỉ lớp chưa chốt điểm mới bị khóa nhập khi quá hạn.";
            });
        }

        private static string TenTrangThai(object v)
        {
            switch (v == null || v == DBNull.Value ? -1 : Convert.ToInt32(v))
            {
                case 0: return "GV đang nhập";
                case 1: return "GV đã chốt";
                case 2: return "CNHP đã tổng hợp";
                case 3: return "TBM đã duyệt";
                case 4: return "Đã công bố";
                default: return "";
            }
        }

        private void DatChoLop(bool coHan)
        {
            var r = DongChonHoacBao(); if (r == null) return;
            Chay(() =>
            {
                ApiClient.GuiVoid(HttpMethod.Post, "api/tbmbcn/hannhapdiem/dat", new
                {
                    LopHocPhanId = Convert.ToInt32(r["LopHocPhanId"]),
                    Han = coHan ? dtpHan.Value.ToString("yyyy-MM-dd") : null
                });
                NapLop();
                NhanTrangThai.Text = coHan ? "Đã đặt hạn " + dtpHan.Value.ToString("dd/MM/yyyy") + " cho lớp " + r["MaLopHP"] + "." : "Đã xóa hạn của lớp " + r["MaLopHP"] + ".";
            });
        }

        private void DatCaHocKy()
        {
            if (!HocKyChon.HasValue) { MessageBox.Show("Chọn học kỳ trước."); return; }
            if (MessageBox.Show("Đặt hạn " + dtpHan.Value.ToString("dd/MM/yyyy") + " cho các lớp của học kỳ " + cboHocKy.Text + "?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Chay(() =>
            {
                var so = ApiClient.LayGiaTri(HttpMethod.Post, "api/tbmbcn/hannhapdiem/dathangloat", new
                {
                    HocKyId = HocKyChon.Value, Han = dtpHan.Value.ToString("yyyy-MM-dd"), GhiDe = chkGhiDe.Checked
                });
                NapLop();
                MessageBox.Show("Đã đặt hạn cho " + (so ?? 0) + " lớp.", "Hạn nhập điểm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        /// <summary>Server web gửi email nhắc giảng viên các lớp của bộ môn sắp đến hạn / quá hạn (bấm lại sẽ gửi lại).</summary>
        private void GuiEmailNgay()
        {
            if (MessageBox.Show("Gửi email nhắc hạn nhập điểm ngay cho giảng viên các lớp của bộ môn đang sắp đến hạn hoặc quá hạn?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Chay(() =>
            {
                Cursor = Cursors.WaitCursor;
                try
                {
                    var tb = ApiClient.LayGiaTri(HttpMethod.Post, "api/tbmbcn/hannhapdiem/guiemail", new { });
                    MessageBox.Show(Convert.ToString(tb), "Email nhắc hạn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                finally { Cursor = Cursors.Default; }
            });
        }
    }
}
