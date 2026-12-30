using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Forms.CTDT
{
    public class frmHocPhanEdit : Form
    {
        private TextBox txtMaHP, txtMaTQ, txtTen, txtKhoi, txtMaTran, txtThuTu;
        private NumericUpDown numTC;
        private ComboBox cboLoai;
        private CheckBox chkCotLoi;

        public string MaHocPhan => txtMaHP.Text.Trim();
        public string MaTuQuan => txtMaTQ.Text.Trim();
        public string TenMonHoc => txtTen.Text.Trim();
        public string KhoiKienThuc => txtKhoi.Text.Trim();
        public int SoTinChi => (int)numTC.Value;
        public string LoaiHP => cboLoai.Text.Trim();
        public bool LaCotLoi => chkCotLoi.Checked;
        public int ThuTu
        {
            get { int v; return int.TryParse(txtThuTu.Text, out v) ? v : 1; }
        }

        // "PLO2:C3; PLO3:P3" → JSON cho SP
        public string MaTranPLOJson
        {
            get
            {
                var parts = txtMaTran.Text.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
                var items = new List<string>();
                foreach (var p in parts)
                {
                    var a = p.Split(':');
                    if (a.Length == 2 && a[0].Trim().Length > 0)
                        items.Add("{\"plo\":\"" + a[0].Trim() + "\",\"kyhieu\":\"" + a[1].Trim() + "\"}");
                }
                return items.Count == 0 ? null : "[" + string.Join(",", items) + "]";
            }
        }

        public frmHocPhanEdit(DataRow row, string maTranText, int thuTuTuDong)
        {
            bool laThem = (row == null);
            this.Text = laThem ? "Thêm học phần" : "Sửa học phần";
            this.Size = new Size(560, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;

            int y = 15;
            Nhan("Mã học phần (*):", 20, y); txtMaHP = Txt(160, y, 150);
            Nhan("Mã tự quản:", 330, y); txtMaTQ = Txt(430, y, 100);
            y += 32;
            Nhan("Tên môn học (*):", 20, y); txtTen = Txt(160, y, 370);
            y += 32;
            Nhan("Khối kiến thức:", 20, y); txtKhoi = Txt(160, y, 150);

            Nhan("Số tín chỉ:", 330, y);
            numTC = new NumericUpDown { Left = 430, Top = y, Width = 70, Minimum = 1, Maximum = 10, Value = 2 };
            this.Controls.Add(numTC);
            y += 32;

            Nhan("Thứ tự (tự động):", 20, y);
            txtThuTu = new TextBox { Left = 160, Top = y, Width = 70, ReadOnly = true, BackColor = Color.LightGray };
            this.Controls.Add(txtThuTu);

            Nhan("Loại HP:", 330, y);
            cboLoai = new ComboBox { Left = 430, Top = y, Width = 120, DropDownStyle = ComboBoxStyle.DropDown };
            cboLoai.Items.AddRange(new object[] { "Bắt buộc", "Tự chọn" });
            cboLoai.Text = "Bắt buộc";
            this.Controls.Add(cboLoai);
            y += 32;

            chkCotLoi = new CheckBox { Text = "Học phần cốt lõi", Left = 160, Top = y, AutoSize = true };
            this.Controls.Add(chkCotLoi);
            y += 30;

            Nhan("Ma trận PLO (vd: PLO2:C3; PLO3:P3):", 20, y);
            y += 22;
            txtMaTran = Txt(20, y, 500);
            y += 40;

            var btnOK = new Button { Text = "Lưu", DialogResult = DialogResult.OK, Left = 350, Top = y, Width = 80 };
            var btnHuy = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, Left = 440, Top = y, Width = 80 };
            btnOK.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(MaHocPhan) || string.IsNullOrEmpty(TenMonHoc) || string.IsNullOrEmpty(LoaiHP))
                {
                    MessageBox.Show("Nhập đủ Mã học phần, Tên môn học và Loại HP.", "Thiếu thông tin");
                    this.DialogResult = DialogResult.None;
                }
            };
            this.AcceptButton = btnOK; this.CancelButton = btnHuy;
            this.Controls.AddRange(new Control[] { btnOK, btnHuy });

            if (!laThem)
            {
                txtMaHP.Text = row["MaHocPhan"].ToString();
                txtMaHP.ReadOnly = true; txtMaHP.BackColor = Color.LightGray;
                txtMaTQ.Text = row["MaTuQuan"].ToString();
                txtTen.Text = row["TenMonHoc"].ToString();
                txtKhoi.Text = row["KhoiKienThuc"].ToString();
                numTC.Value = Convert.ToInt32(row["SoTinChi"]);
                cboLoai.Text = row["LoaiHP"].ToString();
                chkCotLoi.Checked = Convert.ToBoolean(row["LaHocPhanCotLoi"]);
                txtMaTran.Text = maTranText ?? "";
                txtThuTu.Text = row["STT"].ToString();        // Sửa: giữ nguyên STT cũ
            }
            else
            {
                txtThuTu.Text = thuTuTuDong.ToString();        // Thêm: tự động max + 1
            }
        }

        private Label Nhan(string t, int x, int y)
        { var l = new Label { Text = t, Left = x, Top = y + 3, AutoSize = true }; this.Controls.Add(l); return l; }
        private TextBox Txt(int x, int y, int w)
        { var t = new TextBox { Left = x, Top = y, Width = w }; this.Controls.Add(t); return t; }
    }
}