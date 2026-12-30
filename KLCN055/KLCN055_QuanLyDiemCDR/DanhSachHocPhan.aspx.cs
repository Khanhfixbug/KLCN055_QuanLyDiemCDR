using System;
using System.Data.SqlClient;
using QuanLyCDR.Data;   // ← DAL dùng chung với WinForms

namespace QuanLyCDR.Web   // ← đổi đúng namespace của project Web của bạn
{
    public partial class DanhSachHocPhan : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlCTDT.DataSource = DBConnection.ExecQueryText(
                    "SELECT MaCTDT, TenCTDT FROM ChuongTrinhDaoTao ORDER BY NamBanHanh");
                ddlCTDT.DataValueField = "MaCTDT";
                ddlCTDT.DataTextField = "TenCTDT";
                ddlCTDT.DataBind();
                LoadHocPhan();
            }
        }

        protected void ddlCTDT_SelectedIndexChanged(object sender, EventArgs e) => LoadHocPhan();
        protected void btnReload_Click(object sender, EventArgs e) => LoadHocPhan();

        private void LoadHocPhan()
        {
            gvHocPhan.DataSource = DBConnection.ExecProcedure(
                "sp_HocPhan_TheoCTDT", new SqlParameter("@MaCTDT", ddlCTDT.SelectedValue));
            gvHocPhan.DataBind();
        }
    }
}