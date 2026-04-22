<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Admin Login.aspx.cs" Inherits="WebApplication1.Admin_Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Login</title>

    <style>
        body {
            margin: 0;
            font-family: "Comic Sans MS", Arial, sans-serif;
            height: 100vh;
            background: linear-gradient(to bottom, #7eb5e8, #fff360);
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .login-container {
            background: #f0e33f;
            padding: 35px;
            width: 360px;
            border-radius: 25px;
            text-align: center;
            border: 4px solid #b47a3d;
            box-shadow: 0px 0px 25px rgba(0, 0, 0, 0.4);
        }

        h2 {
            color: #e63a3a;
            font-size: 28px;
            font-weight: bold;
            margin-bottom: 25px;
            text-transform: uppercase;
            text-shadow: 2px 2px #fff360;
        }

        .input-box {
            margin: 10px 0;
            width: 100%;
        }

        input[type="text"], input[type="password"] {
            width: 100%;
            padding: 14px;
            border-radius: 12px;
            border: 3px solid #b47a3d;
            font-size: 16px;
            outline: none;
            background: #ffffff;
        }

        .btn-login {
            width: 100%;
            padding: 14px;
            margin-top: 18px;
            background: #7eb5e8;
            border: 3px solid #b47a3d;
            border-radius: 15px;
            color: #000000;
            font-size: 19px;
            cursor: pointer;
            font-weight: bold;
            transition: 0.3s;
        }

        .btn-login:hover {
            background: #e63a3a;
            color: #ffffff;
            transform: scale(1.07);
        }

        .error-msg {
            margin-top: 12px;
            color: #e63a3a;
            font-size: 17px;
            font-weight: bold;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="login-container">
            <h2>Admin Login</h2>

            <div class="input-box">
                <asp:TextBox ID="ENTER_ID" placeholder="Admin ID" runat="server"></asp:TextBox>
            </div>

            <div class="input-box">
                <asp:TextBox ID="ENTER_PASS" TextMode="Password" placeholder="Password" runat="server"></asp:TextBox>
            </div>

            <asp:Button ID="Button1" CssClass="btn-login" runat="server" Text="Enter"
                OnClick="btnLogin_Click" />

            <asp:Label ID="Enter_Message" CssClass="error-msg" runat="server"></asp:Label>
        </div>
    </form>
</body>
</html>
