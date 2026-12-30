using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCDR.Data;
using QuanLyCDR.Helpers;

namespace QuanLyCDR.Forms.TBMBCN
{
    /// <summary>Khung chung cho các form đồng bộ từ web: thanh công cụ phía trên, lưới ở giữa, dòng trạng thái phía dưới. Tạo bằng code, không dùng Designer.</summary>
    public class FormCoLuoi : Form
    {
        protected readonly FlowLayoutPanel Thanh = new FlowLayoutPanel
        {
            Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 6, 8, 4), WrapContents = false, AutoScroll = true
        };
        protected readonly DataGridView Luoi = new DataGridView { Dock = DockStyle.Fill };
        protected readonly Label NhanTrangThai = new Label
        {
            Dock = DockStyle.Bottom, Height = 26, Padding = new Padding(10, 5, 0, 0), ForeColor = Color.FromArgb(55, 65, 81)
        };

        public FormCoLuoi(string tieuDe)
        {
            Text = tieuDe;
            Size = new Size(1180, 640);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);
            CauHinhLuoi(Luoi);
            Controls.Add(Luoi);
            Controls.Add(NhanTrangThai);
            Controls.Add(Thanh);
        }

        protected static void CauHinhLuoi(DataGridView g)
        {
            UIHelper.CfgGrid(g);
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.RowHeadersVisible = false;
            g.BackgroundColor = Color.White;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 64, 175);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(243, 246, 252);
        }

        protected static Label Nhan(string t) { return new Label { Text = t, AutoSize = true, Margin = new Padding(6, 9, 2, 0) }; }

        protected static ComboBox Combo(int rong)
        {
            return new ComboBox { Width = rong, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(2, 5, 8, 0) };
        }

        protected static Button Nut(string t, EventHandler bam, int rong = 120)
        {
            var b = new Button { Text = t, Width = rong, Height = 30, Margin = new Padding(4, 2, 4, 0), UseVisualStyleBackColor = true };
            b.Click += bam;
            return b;
        }

        /// <summary>Chạy một thao tác gọi API: lỗi nghiệp vụ hiện cảnh báo, lỗi khác báo lỗi chung.</summary>
        protected void Chay(Action viec)
        {
            try { Cursor = Cursors.WaitCursor; viec(); }
            catch (ApiException ex) when (ex.Ma != 0) { MessageBox.Show(ex.Message, "Lỗi nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { UIHelper.BaoLoi(ex); }
            finally { Cursor = Cursors.Default; }
        }

        protected DataRow DongChon()
        {
            return (Luoi.CurrentRow?.DataBoundItem as DataRowView)?.Row;
        }

        protected DataRow DongChonHoacBao()
        {
            var r = DongChon();
            if (r == null) MessageBox.Show("Vui lòng chọn một dòng trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return r;
        }

        protected static void DatTieuDe(DataGridView g, params string[] cotVaTen)
        {
            for (int i = 0; i + 1 < cotVaTen.Length; i += 2)
                if (g.Columns.Contains(cotVaTen[i])) g.Columns[cotVaTen[i]].HeaderText = cotVaTen[i + 1];
        }

        protected static void DinhDangNgay(DataGridView g, string cot, string dang)
        {
            if (g.Columns.Contains(cot)) g.Columns[cot].DefaultCellStyle.Format = dang;
        }

        protected static void AnCot(DataGridView g, params string[] cot)
        {
            foreach (var c in cot) if (g.Columns.Contains(c)) g.Columns[c].Visible = false;
        }

        /// <summary>Hộp nhập một dòng chữ (ghi chú / lý do). Trả null nếu bấm Hủy.</summary>
        public static string Hoi(IWin32Window chu, string tieuDe, string nhan, bool batBuoc)
        {
            using (var f = new Form { Text = tieuDe, Size = new Size(480, 190), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, Font = new Font("Segoe UI", 9.5f) })
            {
                var lbl = new Label { Text = nhan, AutoSize = true, Location = new Point(14, 14) };
                var txt = new TextBox { Location = new Point(14, 40), Width = 436, Multiline = true, Height = 54 };
                var ok = new Button { Text = "Đồng ý", Location = new Point(270, 104), Width = 86, Height = 30 };
                var huy = new Button { Text = "Hủy", Location = new Point(364, 104), Width = 86, Height = 30, DialogResult = DialogResult.Cancel };
                ok.Click += (s, e) =>
                {
                    if (batBuoc && string.IsNullOrWhiteSpace(txt.Text)) { MessageBox.Show("Vui lòng nhập nội dung.", tieuDe); return; }
                    f.DialogResult = DialogResult.OK;
                };
                f.Controls.AddRange(new Control[] { lbl, txt, ok, huy });
                f.AcceptButton = ok; f.CancelButton = huy;
                return f.ShowDialog(chu) == DialogResult.OK ? txt.Text.Trim() : null;
            }
        }
    }
}
