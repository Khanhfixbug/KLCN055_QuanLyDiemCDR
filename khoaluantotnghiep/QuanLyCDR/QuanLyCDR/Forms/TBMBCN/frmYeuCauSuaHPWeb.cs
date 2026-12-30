using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Net.Http;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using QuanLyCDR.Data;

namespace QuanLyCDR.Forms.TBMBCN
{
 
    public class frmYeuCauSuaHPWeb : FormCoLuoi
    {
        private readonly ComboBox cboTrangThai = Combo(140);
        private static readonly string[,] TrangThai = { { "ChoDuyet", "Chờ duyệt" }, { "DaDuyet", "Đã duyệt" }, { "TuChoi", "Từ chối" }, { "TatCa", "Tất cả" } };
        private static bool LaChoDuyet(object tt) { var s = Convert.ToString(tt); return s == "ChoPheDuyet" || s == "ChoDuyet"; }   // CSDL lưu 'ChoPheDuyet'
        private static bool ChiXem { get { return QuanLyCDR.Helpers.AppSession.LaTBM; } }   // TBM xem yêu cầu của bộ môn, BCN Khoa duyệt

        public frmYeuCauSuaHPWeb() : base(QuanLyCDR.Helpers.AppSession.LaTBM ? "Yêu cầu sửa học phần của bộ môn" : "Yêu cầu sửa học phần từ TBM")
        {
            for (int i = 0; i < TrangThai.GetLength(0); i++) cboTrangThai.Items.Add(TrangThai[i, 1]);
            cboTrangThai.SelectedIndex = 0;
            Thanh.Controls.AddRange(new Control[] { Nhan("Trạng thái:"), cboTrangThai, Nut("Xem chi tiết", (s, e) => ChiTiet(), 110) });
            if (!ChiXem)
                Thanh.Controls.AddRange(new Control[] { Nut("Duyệt", (s, e) => Duyet(), 90), Nut("Từ chối", (s, e) => TuChoi(), 90) });
            cboTrangThai.SelectedIndexChanged += (s, e) => Nap();
            Luoi.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ChiTiet(); };
            Load += (s, e) => Nap();
        }

        private static string TenTrangThai(string ma)
        {
            if (LaChoDuyet(ma)) return "Chờ duyệt";
            for (int i = 0; i < TrangThai.GetLength(0); i++) if (TrangThai[i, 0] == ma) return TrangThai[i, 1];
            return ma;
        }

        private void Nap()
        {
            Chay(() =>
            {
                var dt = ApiClient.LayBang("api/tbmbcn/yecau" + ApiClient.Q(new { trangThai = TrangThai[cboTrangThai.SelectedIndex, 0] }));
                if (dt.Columns.Contains("TrangThai"))
                {
                    dt.Columns.Add("Trạng thái");
                    foreach (DataRow r in dt.Rows) r["Trạng thái"] = TenTrangThai(Convert.ToString(r["TrangThai"]));
                }
                Luoi.DataSource = dt;
                AnCot(Luoi, "YeCauId", "HocPhanId", "JsonDeXuat", "JsonMaTranPLO", "TrangThai");
                DatTieuDe(Luoi, "MaHocPhan", "Mã HP", "TenMonHoc", "Tên học phần", "TenBoMon", "Bộ môn", "NguoiYeCau", "TBM gửi",
                          "MoTaYeCau", "Mô tả yêu cầu", "NgayTao", "Ngày gửi", "NguoiXuLy", "Người xử lý", "LyDoTuChoi", "Lý do từ chối", "NgayXuLy", "Ngày xử lý");
                DinhDangNgay(Luoi, "NgayTao", "dd/MM/yyyy HH:mm"); DinhDangNgay(Luoi, "NgayXuLy", "dd/MM/yyyy");
                NhanTrangThai.Text = dt.Rows.Count + " yêu cầu. Nhấp đúp một dòng để xem chi tiết thay đổi.";
            });
        }

        private DataRow YeuCauChoDuyet()
        {
            var r = DongChonHoacBao(); if (r == null) return null;
            if (!LaChoDuyet(r["TrangThai"])) { MessageBox.Show("Yêu cầu này đã được xử lý.", "Thông báo"); return null; }
            return r;
        }

        private void Duyet()
        {
            var r = YeuCauChoDuyet(); if (r == null) return;
            if (MessageBox.Show("Duyệt và áp dụng yêu cầu sửa môn " + r["MaHocPhan"] + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Chay(() =>
            {
                ApiClient.GuiVoid(HttpMethod.Post, "api/tbmbcn/yecau/" + Convert.ToInt32(r["YeCauId"]) + "/duyet", new { });
                Nap();
                MessageBox.Show("Đã duyệt yêu cầu thành công.", "Thông báo");
            });
        }

        private void TuChoi()
        {
            var r = YeuCauChoDuyet(); if (r == null) return;
            var lyDo = Hoi(this, "Từ chối yêu cầu", "Lý do từ chối (bắt buộc):", true);
            if (lyDo == null) return;
            Chay(() =>
            {
                ApiClient.GuiVoid(HttpMethod.Post, "api/tbmbcn/yecau/" + Convert.ToInt32(r["YeCauId"]) + "/tuchoi", new { LyDo = lyDo });
                Nap();
                MessageBox.Show("Đã từ chối yêu cầu.", "Thông báo");
            });
        }

        private void ChiTiet()
        {
            var r = DongChonHoacBao(); if (r == null) return;
            Chay(() =>
            {
                var ds = ApiClient.GuiDataSet(HttpMethod.Get, "api/tbmbcn/yecau/" + Convert.ToInt32(r["YeCauId"]) + "/hientai", null);
                var cu = ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows[0] : null;

                JObject moi = null;
                try { var j = Convert.ToString(r["JsonDeXuat"]); if (!string.IsNullOrWhiteSpace(j)) moi = JObject.Parse(j); } catch { }
                var soSanh = new DataTable();
                soSanh.Columns.Add("Trường"); soSanh.Columns.Add("Hiện tại"); soSanh.Columns.Add("Đề xuất"); soSanh.Columns.Add("Thay đổi");
                var truong = new[,] { { "TenMonHoc", "Tên học phần" }, { "MaTuQuan", "Mã tự quản" }, { "KhoiKienThuc", "Khối kiến thức" },
                                      { "SoTinChi", "Số tín chỉ" }, { "SoTinChiLyThuyet", "Tín chỉ lý thuyết" }, { "SoTinChiThucHanh", "Tín chỉ thực hành" },
                                      { "LoaiHP", "Loại học phần" }, { "LaHocPhanCotLoi", "Học phần cốt lõi" } };
                if (moi != null)
                    for (int i = 0; i < truong.GetLength(0); i++)
                    {
                        string ma = truong[i, 0];
                        string hienTai = cu == null || !cu.Table.Columns.Contains(ma) || cu[ma] == DBNull.Value ? "" : Convert.ToString(cu[ma]);
                        var tok = moi[ma];
                        string deXuat = tok == null || tok.Type == JTokenType.Null ? null : tok.ToString();
                        if (ma == "LaHocPhanCotLoi")
                        {
                            hienTai = hienTai == "" ? "" : (hienTai == "1" || hienTai.Equals("True", StringComparison.OrdinalIgnoreCase) ? "Có" : "Không");
                            if (deXuat != null) deXuat = deXuat == "1" || deXuat.Equals("true", StringComparison.OrdinalIgnoreCase) ? "Có" : "Không";
                        }
                        soSanh.Rows.Add(truong[i, 1], hienTai, deXuat ?? "(giữ nguyên)", deXuat != null && deXuat != hienTai ? "Có" : "");
                    }

                var maTranMoi = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                bool coMaTran = false;
                try
                {
                    var j = Convert.ToString(r["JsonMaTranPLO"]);
                    if (!string.IsNullOrWhiteSpace(j))
                    {
                        foreach (var o in JArray.Parse(j)) { var m = (string)o["MaPLO"]; if (!string.IsNullOrWhiteSpace(m)) maTranMoi[m.Trim()] = ((string)o["KyHieu"] ?? "").Trim(); }
                        coMaTran = true;
                    }
                }
                catch { }
                var maTran = new DataTable();
                maTran.Columns.Add("PLO"); maTran.Columns.Add("Hiện tại"); maTran.Columns.Add("Đề xuất"); maTran.Columns.Add("Thay đổi");
                if (coMaTran && ds.Tables.Count > 1)
                    foreach (DataRow p in ds.Tables[1].Rows)
                    {
                        string ma = Convert.ToString(p["MaPLO"]).Trim(), cuKH = p["KyHieu"] == DBNull.Value ? "" : Convert.ToString(p["KyHieu"]).Trim(), moiKH;
                        maTranMoi.TryGetValue(ma, out moiKH); moiKH = moiKH ?? "";
                        maTran.Rows.Add(ma, cuKH == "" ? "-" : cuKH, moiKH == "" ? "-" : moiKH, cuKH != moiKH ? "Có" : "");
                    }

                using (var f = new Form { Text = "Chi tiết yêu cầu sửa " + r["MaHocPhan"] + " - " + r["TenMonHoc"], Size = new Size(860, 640), StartPosition = FormStartPosition.CenterParent, Font = Font })
                {
                    var thongTin = new Label
                    {
                        Dock = DockStyle.Top, Height = 64, Padding = new Padding(10, 8, 10, 0),
                        Text = "TBM gửi: " + r["NguoiYeCau"] + "    Bộ môn: " + r["TenBoMon"] + "    Trạng thái: " + TenTrangThai(Convert.ToString(r["TrangThai"]))
                             + "\nMô tả: " + (Convert.ToString(r["MoTaYeCau"]) == "" ? "(không có)" : r["MoTaYeCau"])
                             + (Convert.ToString(r["LyDoTuChoi"]) == "" ? "" : "\nLý do từ chối: " + r["LyDoTuChoi"])
                    };
                    var g1 = TaoLuoiSoSanh(soSanh, moi == null ? "Yêu cầu này không đổi thông tin học phần." : null);
                    var g2 = TaoLuoiSoSanh(maTran, coMaTran ? null : "Yêu cầu này không đổi ma trận PLO.");
                    var bang = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 1 };
                    bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
                    bang.RowStyles.Add(moi == null ? new RowStyle(SizeType.Absolute, 34) : new RowStyle(SizeType.Percent, 50));
                    bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
                    bang.RowStyles.Add(coMaTran ? new RowStyle(SizeType.Percent, 50) : new RowStyle(SizeType.Absolute, 34));
                    bang.Controls.Add(new Label { Text = "Thông tin học phần", Font = new Font(Font, FontStyle.Bold), Dock = DockStyle.Fill, Padding = new Padding(6, 6, 0, 0) }, 0, 0);
                    bang.Controls.Add(g1, 0, 1);
                    bang.Controls.Add(new Label { Text = "Ma trận học phần - PLO", Font = new Font(Font, FontStyle.Bold), Dock = DockStyle.Fill, Padding = new Padding(6, 6, 0, 0) }, 0, 2);
                    bang.Controls.Add(g2, 0, 3);
                    f.Controls.Add(bang); f.Controls.Add(thongTin);
                    f.ShowDialog(this);
                }
            });
        }

        private static Control TaoLuoiSoSanh(DataTable dt, string thongBaoRong)
        {
            if (thongBaoRong != null) return new Label { Text = thongBaoRong, Dock = DockStyle.Fill, ForeColor = Color.DimGray, Padding = new Padding(10, 6, 0, 0) };
            var g = new DataGridView { Dock = DockStyle.Fill, DataSource = dt };
            CauHinhLuoi(g);
            g.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewRow row in g.Rows)
                    if (Convert.ToString(row.Cells["Thay đổi"].Value) == "Có") row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 225);
            };
            return g;
        }
    }
}
