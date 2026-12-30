using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.TBMBCN
{
    /// <summary>Điểm thi tập trung: TBM duyệt / từ chối, BCN Khoa công bố / từ chối (giống trang Đợt thi trên web).</summary>
    public class frmDotThiDuyet : FormCoLuoi
    {
        private readonly bool _laBCN = string.Equals((AppSession.VaiTro ?? "").Trim(), "BCNKhoa", StringComparison.OrdinalIgnoreCase);

        public frmDotThiDuyet() : base("Điểm thi tập trung")
        {
            Text = _laBCN ? "Công bố điểm thi tập trung (BCN Khoa)" : "Duyệt điểm thi tập trung (TBM)";
            Thanh.Controls.AddRange(new Control[]
            {
                Nut("Làm mới", (s, e) => Nap(), 90),
                Nut("Xem kết quả", (s, e) => XemKetQua(), 110),
                Nut(_laBCN ? "Công bố" : "Duyệt", (s, e) => Duyet(), 100),
                Nut("Từ chối", (s, e) => TuChoi(), 100)
            });
            Luoi.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) XemKetQua(); };
            Load += (s, e) => Nap();
        }

        private static string TenTrangThai(object v)
        {
            switch (v == null || v == DBNull.Value ? -1 : Convert.ToInt32(v))
            {
                case 0: return "Đang nhập";
                case 2: return "Chờ TBM duyệt";
                case 3: return "Chờ BCN công bố";
                case 4: return "Đã công bố";
                default: return "";
            }
        }

        private int ChoXuLy { get { return _laBCN ? 3 : 2; } }

        private void Nap()
        {
            Chay(() =>
            {
                var dt = ApiClient.LayBang("api/tbmbcn/dotthi");
                if (dt.Columns.Contains("TrangThai"))
                {
                    dt.Columns.Add("Trạng thái");
                    foreach (DataRow r in dt.Rows) r["Trạng thái"] = TenTrangThai(r["TrangThai"]);
                }
                Luoi.DataSource = dt;
                AnCot(Luoi, "DotThiId", "TrangThai");
                DatTieuDe(Luoi, "MaHocPhan", "Mã HP", "TenMonHoc", "Tên học phần", "HocKy", "Học kỳ", "NamHoc", "Năm học",
                          "TenDot", "Tên đợt thi", "NgayTao", "Ngày tạo", "SoLop", "Số lớp", "SoSV", "Số SV");
                DinhDangNgay(Luoi, "NgayTao", "dd/MM/yyyy");
                int cho = dt.Columns.Contains("TrangThai") ? dt.AsEnumerable().Count(r => r["TrangThai"] != DBNull.Value && Convert.ToInt32(r["TrangThai"]) == ChoXuLy) : 0;
                NhanTrangThai.Text = dt.Rows.Count + " đợt thi, " + cho + (_laBCN ? " đợt chờ công bố." : " đợt chờ TBM duyệt.");
            });
        }

        private DataRow DotChoXuLy()
        {
            var r = DongChonHoacBao(); if (r == null) return null;
            if (Convert.ToInt32(r["TrangThai"]) != ChoXuLy)
            {
                MessageBox.Show("Đợt thi này đang ở trạng thái \"" + TenTrangThai(r["TrangThai"]) + "\", không phải bước của bạn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return r;
        }

        private void Duyet()
        {
            var r = DotChoXuLy(); if (r == null) return;
            var ghiChu = Hoi(this, _laBCN ? "Công bố điểm thi" : "Duyệt điểm thi", "Ghi chú (không bắt buộc):", false);
            if (ghiChu == null) return;
            int id = Convert.ToInt32(r["DotThiId"]);
            Chay(() =>
            {
                ApiClient.GuiVoid(HttpMethod.Post, "api/tbmbcn/dotthi/" + id + (_laBCN ? "/bcn-congbo" : "/tbm-duyet"), new { GhiChu = ghiChu });
                Nap();
                MessageBox.Show(_laBCN ? "Đã công bố điểm thi tập trung và ghi điểm vào các lớp học phần." : "TBM đã duyệt, chuyển BCN Khoa công bố.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void TuChoi()
        {
            var r = DotChoXuLy(); if (r == null) return;
            var lyDo = Hoi(this, "Từ chối", "Lý do từ chối (bắt buộc):", true);
            if (lyDo == null) return;
            int id = Convert.ToInt32(r["DotThiId"]);
            Chay(() =>
            {
                ApiClient.GuiVoid(HttpMethod.Post, "api/tbmbcn/dotthi/" + id + (_laBCN ? "/bcn-tuchoi" : "/tbm-tuchoi"), new { LyDo = lyDo });
                Nap();
                MessageBox.Show(_laBCN ? "Đã từ chối, đợt thi trả về TBM." : "Đã từ chối, đợt thi trả về CNHP.", "Thông báo");
            });
        }

        /// <summary>Kết quả tổng hợp: mỗi sinh viên một dòng, mỗi CLO một cột.</summary>
        private void XemKetQua()
        {
            var r = DongChonHoacBao(); if (r == null) return;
            int id = Convert.ToInt32(r["DotThiId"]);
            Chay(() =>
            {
                var ds = ApiClient.GuiDataSet(HttpMethod.Get, "api/tbmbcn/dotthi/" + id + "/ketqua", null);
                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) { MessageBox.Show("Đợt thi chưa có kết quả.", "Thông báo"); return; }
                var sv = ds.Tables[0];
                var bang = new DataTable();
                foreach (var c in new[] { "Lớp HP", "MSSV", "Họ tên", "Lớp", "Tổng điểm", "Trạng thái" }) bang.Columns.Add(c);
                var dsCLO = ds.Tables.Count > 1 && ds.Tables[1].Columns.Contains("MaCLO")
                    ? ds.Tables[1].AsEnumerable().Select(x => Convert.ToString(x["MaCLO"])).Distinct().OrderBy(x => x).ToList()
                    : new System.Collections.Generic.List<string>();
                foreach (var m in dsCLO) bang.Columns.Add(m);
                foreach (DataRow x in sv.Rows)
                {
                    var d = bang.NewRow();
                    d["Lớp HP"] = x["MaLopHP"]; d["MSSV"] = x["MaSV"]; d["Họ tên"] = (Convert.ToString(x["HoLot"]) + " " + Convert.ToString(x["Ten"])).Trim();
                    d["Lớp"] = x["Lop"]; d["Tổng điểm"] = x["TongDiem"]; d["Trạng thái"] = x["TrangThai"];
                    if (dsCLO.Count > 0)
                        foreach (var c in ds.Tables[1].AsEnumerable().Where(c => Convert.ToString(c["SinhVienId"]) == Convert.ToString(x["SinhVienId"])))
                            d[Convert.ToString(c["MaCLO"])] = c["Diem"];
                    bang.Rows.Add(d);
                }
                using (var f = new Form { Text = "Kết quả đợt thi: " + r["TenDot"] + " - " + r["TenMonHoc"], Size = new Size(1000, 600), StartPosition = FormStartPosition.CenterParent, Font = Font })
                {
                    var g = new DataGridView { Dock = DockStyle.Fill, DataSource = bang };
                    CauHinhLuoi(g);
                    var p = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(8, 6, 8, 4) };
                    p.Controls.Add(Nut("Xuất Excel", (s, e) => ExcelHelper.XuatExcel(bang, "KetQua_DotThi_" + id), 110));
                    f.Controls.Add(g); f.Controls.Add(p);
                    f.ShowDialog(this);
                }
            });
        }
    }
}
