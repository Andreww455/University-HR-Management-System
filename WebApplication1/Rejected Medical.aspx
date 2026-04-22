<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Rejected Medical.aspx.cs" Inherits="WebApplication1.Rejected_Medical" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Rejected Medical Leaves</title>

    <style>
        body {
            font-family: 'Comic Sans MS', Arial, sans-serif;
            background: linear-gradient(135deg, #f0e33f, #fff360);
            margin: 0;
            padding: 0;
            text-align: center;
            color: #b47a3d;
        }

        h2 {
            font-size: 34px;
            font-weight: bold;
            margin: 20px 0;
            color: #e63a3a;
            text-shadow: 2px 2px #fff360;
        }

        .container {
            width: 90%;
            margin: 30px auto;
            background-color: #7eb5e8;
            padding: 25px;
            border-radius: 20px;
            border: 3px solid #b47a3d;
            box-shadow: 0 0 20px rgba(0,0,0,0.4);
        }

        .table {
            width: 100%;
            border-collapse: collapse;
            color: #001C3D;
            font-size: 18px;
        }

        .table th {
            background-color: #e63a3a;
            color: #fff360;
            padding: 12px;
            border: 2px solid #b47a3d;
            font-size: 19px;
            text-transform: uppercase;
        }

        .table td {
            background-color: #fff360;
            color: #b47a3d;
            border: 1px solid #b47a3d;
            padding: 10px;
        }

        .table tr:hover {
            background-color: #f0e33f;
            color: #e63a3a;
            transition: 0.3s;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <h2>Rejected Medical Leaves</h2>

        <div class="container">
            <asp:GridView ID="gvRejMedical" runat="server" AutoGenerateColumns="true"
                CssClass="table" GridLines="Both">
            </asp:GridView>
        </div>

    </form>
</body>
</html>
