<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DanhSachHocPhan.aspx.cs" Inherits="QuanLyCDR.Web.DanhSachHocPhan" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Danh sách học phần theo CTĐT</title>
    <style>
        body { font-family: 'Segoe UI', sans-serif; margin: 24px; }
        th, td { border: 1px solid #bbb; padding: 6px 10px; }
        th { background: #1668b5; color: #fff; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Danh sách học phần theo chương trình đào tạo</h2>
        <p>
            Chọn CTĐT:
            <asp:DropDownList ID="ddlCTDT" runat="server" AutoPostBack="true"
                OnSelectedIndexChanged="ddlCTDT_SelectedIndexChanged" />
            <asp:Button ID="btnReload" runat="server" Text="Tải lại" OnClick="btnReload_Click" />
        </p>
        <asp:GridView ID="gvHocPhan" runat="server" />
    </form>
</body>
</html>