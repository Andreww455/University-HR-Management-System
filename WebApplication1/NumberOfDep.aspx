<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="NumberOfDep.aspx.cs" Inherits="WebApplication1.NumberOfDep" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Departments per Employee</title>

    <style>
        @import url('https://fonts.googleapis.com/css2?family=Fredoka+One&display=swap');

        body {
            font-family: 'Fredoka One', cursive, sans-serif;
            background-color: #7eb5e8; /* ocean blue */
            margin: 0;
            padding: 0;
            text-align: center;
            color: #b47a3d;
            display: flex;
            flex-direction: column;
            align-items: center;
            min-height: 100vh;
        }

        h2 {
            font-size: 38px;
            font-weight: bold;
            margin: 30px 0;
            color: #e63a3a;
            text-shadow: 3px 3px #fff360; /* yellow glow for fun */
        }

        .container {
            width: 90%;
            max-width: 1000px;
            margin-bottom: 40px;
            background-color: #f0e33f; /* SpongeBob yellow */
            padding: 25px;
            border-radius: 25px;
            border: 5px solid #b47a3d; /* brown sponge border */
            box-shadow: 0 0 35px rgba(0,0,0,0.3);
        }

        .table {
            width: 100%;
            border-collapse: collapse;
            font-size: 18px;
            color: #001C3D;
        }

        .table th {
            background-color: #e63a3a; /* red header */
            color: #fff360;
            padding: 12px;
            border: 2px solid #b47a3d;
            font-size: 19px;
            text-transform: uppercase;
            text-shadow: 1px 1px #fff360;
            border-radius: 10px 10px 0 0;
        }

        .table td {
            background-color: #fff360; /* light yellow */
            color: #b47a3d;
            border: 1px solid #b47a3d;
            padding: 10px;
            font-weight: bold;
        }

        .table tr:hover td {
            background-color: #f0e33f; /* brighter yellow */
            color: #e63a3a;
            transition: 0.3s;
            transform: scale(1.02);
        }

        /* Optional: round corners for table rows */
        .table tr td:first-child {
            border-radius: 8px 0 0 8px;
        }

        .table tr td:last-child {
            border-radius: 0 8px 8px 0;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <h2> Number of Departments per Employee</h2>

        <div class="container">
            <asp:GridView ID="numberofdep" runat="server" AutoGenerateColumns="true"
                CssClass="table" GridLines="Both">
            </asp:GridView>
        </div>

    </form>
</body>
</html>
