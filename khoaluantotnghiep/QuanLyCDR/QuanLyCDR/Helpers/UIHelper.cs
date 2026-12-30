using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCDR.Helpers
{
    public static class UIHelper
    {
        public static void CfgGrid(DataGridView g) { g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; g.MultiSelect = false; g.ReadOnly = true; g.SelectionMode = DataGridViewSelectionMode.FullRowSelect; }
        public static void Lbl(Label l, string t, int x, int y) { l.AutoSize = true; l.Location = new Point(x, y); l.Text = t; }
        public static void Txt(TextBox t, int x, int y, int w = 250) { t.Location = new Point(x, y); t.Size = new Size(w, 22); }
        public static void Cbo(ComboBox c, int x, int y, int w = 250) { c.Location = new Point(x, y); c.Size = new Size(w, 22); c.DropDownStyle = ComboBoxStyle.DropDownList; }
        public static void Btn(Button b, string t, int x, int y, int w = 100) { b.Location = new Point(x, y); b.Size = new Size(w, 32); b.Text = t; b.UseVisualStyleBackColor = true; }
        public static void FillCombo(ComboBox cbo, DataTable dt, string displayMember, string valueMember)
        {
            cbo.DisplayMember = displayMember;
            cbo.ValueMember = valueMember;
            cbo.DataSource = dt;
        }
        public static object LayGiaTriCombo(ComboBox cbo)
        {
            var v = cbo.SelectedValue;
            if (v is DataRowView drv && !string.IsNullOrEmpty(cbo.ValueMember))
                return drv[cbo.ValueMember];
            return v;
        }

        public static void BaoLoi(Exception ex)
        {
            MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}