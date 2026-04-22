<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Update_Attendance.aspx.cs" Inherits="WebApplication1.Update_Attendance" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Update Attendance</title>

    <style>
        body {
            font-family: 'Comic Sans MS', Arial, sans-serif;
            background: linear-gradient(135deg, #f0e33f, #fff360);
            color: #b47a3d;
            text-align: center;
            padding: 20px;
        }

        .container {
            width: 400px;
            margin: 50px auto;
            background-color: #7eb5e8;
            padding: 25px;
            border-radius: 20px;
            border: 3px solid #b47a3d;
            box-shadow: 0 0 20px rgba(0,0,0,0.4);
        }

        h2 {
            color: #e63a3a;
            text-shadow: 2px 2px #fff360;
            margin-bottom: 20px;
        }

        input[type="text"], input[type="time"], asp\\:TextBox {
            width: 90%;
            padding: 10px;
            margin: 10px 0;
            font-size: 16px;
            border-radius: 10px;
            border: none;
        }

        .btnUpdate {
            background-color: #e63a3a;
            color: #fff360;
            font-size: 18px;
            padding: 10px 20px;
            margin-top: 15px;
            border: none;
            border-radius: 10px;
            cursor: pointer;
            font-weight: bold;
            transition: 0.3s;
        }

        .btnUpdate:hover {
            background-color: #b47a3d;
            color: white;
        }

        #lblMessage {
            font-size: 16px;
            margin-top: 15px;
            display: block;
            font-weight: bold;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Update Attendance</h2>

            Employee ID:<br />
            <asp:TextBox ID="txtEmpID" runat="server"></asp:TextBox>
            <br />

            Check In Time:<br />
            <asp:TextBox ID="txtCheckIn" TextMode="Time" runat="server"></asp:TextBox>
            <br />

            Check Out Time:<br />
            <asp:TextBox ID="txtCheckOut" TextMode="Time" runat="server"></asp:TextBox>
            <br />

            <asp:Button ID="btnUpdate" CssClass="btnUpdate" runat="server" Text="Update Attendance"
                OnClick="btnUpdate_Click" />
            <br />

            <asp:Label ID="lblMessage" runat="server" Font-Bold="true"></asp:Label>
        </div>
    </form>
</body>
</html>
