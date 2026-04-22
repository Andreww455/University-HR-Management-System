<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Add_Holiday.aspx.cs"
    Inherits="WebApplication1.Add_Holiday" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Add Official Holiday</title>

    <style>
        body {
            font-family: Comic Sans MS, Arial, sans-serif;
            background: linear-gradient(135deg, #f0e33f, #fff360);
            color: #b47a3d;
            text-align: center;
            padding: 20px;
        }

        .container {
            width: 420px;
            margin: 50px auto;
            background-color: #7eb5e8;
            padding: 30px;
            border-radius: 20px;
            border: 4px dotted #b47a3d;
            box-shadow: 0px 0px 25px rgba(0, 0, 0, 0.4);
        }

        h2 {
            font-size: 34px;
            color: #e63a3a;
            text-shadow: 2px 2px #fff360;
            font-weight: bold;
        }

        label {
            font-size: 18px;
            font-weight: bold;
        }

        input[type="text"], input[type="date"], .aspNetDisabled {
            width: 90%;
            padding: 10px;
            border-radius: 12px;
            border: 2px solid #b47a3d;
            font-size: 16px;
            margin-top: 12px;
            background-color: #fff360;
        }

        .btnAdd {
            width: 90%;
            background-color: #e63a3a;
            color: white;
            padding: 12px;
            font-size: 20px;
            font-weight: bold;
            border-radius: 12px;
            border: 3px solid #b47a3d;
            cursor: pointer;
            transition: 0.3s;
            margin-top: 20px;
            text-transform: uppercase;
        }

        .btnAdd:hover {
            background-color: #b47a3d;
            transform: scale(1.07);
        }

        #lblMessage {
            margin-top: 15px;
            font-size: 18px;
            font-weight: bold;
            color: #e63a3a;
        }

        /* GridView Styling */
        .grid-container {
            margin-top: 25px;
        }

        .grid-container table {
            width: 100%;
            border-collapse: collapse;
        }

        .grid-container th {
            background-color: #f0e33f;
            color: #e63a3a;
            padding: 10px;
            border: 2px solid #b47a3d;
        }

        .grid-container td {
            background-color: #fff360;
            color: #b47a3d;
            padding: 8px;
            border: 1px solid #b47a3d;
        }

        .grid-container tr:nth-child(even) td {
            background-color: #7eb5e8;
            color: #e63a3a;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">

            <h2>Add Official Holiday</h2>

            <label>Holiday Name:</label><br />
            <asp:TextBox ID="txtHolidayName" runat="server"></asp:TextBox><br />

            <label>From Date:</label><br />
            <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date"></asp:TextBox><br />

            <label>To Date:</label><br />
            <asp:TextBox ID="txtToDate" runat="server" TextMode="Date"></asp:TextBox><br />

            <asp:Button ID="btnAddHoliday" CssClass="btnAdd" Text="Add Holiday"
                runat="server" OnClick="btnAddHoliday_Click" />

            <asp:Button ID="btnViewHolidays" CssClass="btnAdd" Text="View Holidays"
                runat="server" OnClick="btnViewHolidays_Click" />

            <asp:Label ID="lblMessage" runat="server"></asp:Label>

            <div class="grid-container">
                <asp:GridView ID="gvHolidays" runat="server" AutoGenerateColumns="true"
                    Visible="false"
                    GridLines="Both"
                    BorderColor="#b47a3d"
                    BorderStyle="Solid"
                    BorderWidth="2px">
                </asp:GridView>
            </div>

        </div>
    </form>
</body>
</html>
