<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Initiate_Attendance.aspx.cs" Inherits="WebApplication1.Initiate_Attendance" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SpongeBob Attendance</title>

    <style>
        @import url('https://fonts.googleapis.com/css2?family=Fredoka+One&display=swap');

        body {
            font-family: 'Fredoka One', cursive;
            margin: 0;
            padding: 20px;
            text-align: center;
            background: #2bb8ff; /* Ocean Blue */
            color: #fff200; /* SpongeBob Yellow */
        }

        h2 {
            font-size: 45px;
            text-shadow: 2px 2px #000;
            margin-bottom: 20px;
        }

        .btnPrimary {
            background-color: #ffed00;
            padding: 15px 30px;
            border: 3px solid #e63a3a;
            border-radius: 30px;
            font-size: 24px;
            color: #b47a3d;
            cursor: pointer;
            transition: .3s;
        }

        .btnPrimary:hover {
            background: #fff56a;
            transform: scale(1.05);
        }

        .msg {
            display: block;
            margin-top: 15px;
            font-size: 22px;
            color: #ffffff;
            text-shadow: 2px 2px #000;
        }

        /* TABLE — now 100% visible & clean */
        .grid {
            width: 90%;
            margin: 30px auto;
            border-collapse: collapse;
            background: #fff360ee;
            color: #000;
            font-size: 20px;
        }

        .grid th {
            background: #ff4e4e;
            padding: 12px;
            color: #fff;
            border: 2px solid #b30000;
        }

        .grid td {
            padding: 10px;
            border: 2px solid #c28a00;
            font-weight: bold;
        }

        .grid tr:nth-child(even) {
            background: #fffa9d;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <h2>🧽 Attendance 🦀</h2>

        <asp:Button ID="btnInitiate" runat="server" CssClass="btnPrimary"
            Text="🍍 Initiate Attendance!" OnClick="btnInitiate_Click" />

        <asp:Label ID="lblMessage" runat="server" CssClass="msg"></asp:Label>

        <asp:GridView ID="gvAttendance" runat="server" AutoGenerateColumns="true"
            CssClass="grid"></asp:GridView>

    </form>
</body>
</html>
