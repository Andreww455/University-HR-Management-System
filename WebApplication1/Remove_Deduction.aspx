<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Remove_Deduction.aspx.cs" Inherits="WebApplication1.Remove_Deduction" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Remove Deductions</title>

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
            font-size: 32px;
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
            font-size: 18px;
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

        .btnRemove {
            background-color: #00A2FF;
            color: black;
            font-size: 18px;
            padding: 10px 25px;
            margin: 15px 0;
            border: none;
            border-radius: 10px;
            cursor: pointer;
            transition: 0.3s;
        }

        .btnRemove:hover {
            background-color: #007BFF;
            color: white;
        }

        #lblMessage {
            font-weight: bold;
            font-size: 18px;
        }

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Remove Deductions of Resigned Employees</h2>

            <asp:Button ID="btnRemoveDeductions" runat="server" 
                CssClass="btnRemove" Text="Remove Deductions" OnClick="btnRemoveDeductions_Click" />

            <br /><br />

            <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>

            <br /><br />

            <asp:GridView ID="RemovDeduc" runat="server" AutoGenerateColumns="true" 
                CssClass="table" GridLines="Both">
            </asp:GridView>
        </div>
    </form>
</body>
</html>
