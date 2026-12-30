using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace QuanLyCDR.Helpers
{
    public static class ExcelHelper
    {
        // Xuất DataTable thành file .xls (định dạng HTML table – Excel mở được, hỗ trợ tiếng Việt)
        public static void XuatExcel(DataTable dt, string tieuDe)
        {
            using (var sfd = new SaveFileDialog { Filter = "Excel (*.xls)|*.xls", FileName = tieuDe + ".xls" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                var sb = new StringBuilder();
                sb.Append("<html><head><meta charset='utf-8'/></head><body>");
                sb.Append("<h2>" + tieuDe + "</h2><table border='1'>");
                sb.Append("<tr>");
                foreach (DataColumn c in dt.Columns) sb.Append("<th>" + c.ColumnName + "</th>");
                sb.Append("</tr>");
                foreach (DataRow r in dt.Rows)
                {
                    sb.Append("<tr>");
                    foreach (DataColumn c in dt.Columns) sb.Append("<td>" + r[c] + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table></body></html>");
                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Đã xuất: " + sfd.FileName, "Xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}