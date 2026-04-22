<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Employee_Profiles.aspx.cs" Inherits="WebApplication1.Employee_Profiles" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Employee Profiles</title>

    <style>
        body {
            font-family: Comic Sans MS, Arial, sans-serif;
            background: linear-gradient(135deg, #f0e33f, #fff360);
            margin: 0;
            padding: 0;
            text-align: center;
            color: #b47a3d;
        }

        h2 {
            font-size: 36px;
            font-weight: bold;
            margin: 20px 0;
            color: #e63a3a;
            text-shadow: 2px 2px #fff360;
        }

        .container {
            width: 90%;
            margin: 30px auto;
            background-color: #7eb5e8;
            padding: 20px;
            border-radius: 20px;
            border: 4px solid #b47a3d;
            box-shadow: 0px 0px 25px rgba(0, 0, 0, 0.4);
        }

        .table {
            width: 100%;
            border-collapse: collapse;
            font-size: 18px;
            color: #000;
        }

        .table th {
            background-color: #e63a3a;
            color: white;
            padding: 12px;
            border: 2px solid #b47a3d;
        }

        .table td {
            background-color: #fff360;
            border: 2px solid #b47a3d;
            padding: 10px;
        }

        .table tr:hover td {
            background-color: #f0e33f;
            transition: 0.3s;
        }

       
        .container {
            border-style: dotted;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">

        <h2>Employee Profiles</h2>

        <div class="container">
            <asp:GridView ID="gvEmployees" runat="server" AutoGenerateColumns="true"
                CssClass="table" GridLines="Both">
            </asp:GridView>
        </div>

    </form>
</body>
</html>
