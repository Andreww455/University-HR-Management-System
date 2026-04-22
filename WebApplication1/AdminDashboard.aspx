<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="WebApplication1.AdminDashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Dashboard</title>

    <style>
        @import url('https://fonts.googleapis.com/css2?family=Fredoka+One&display=swap');

        body {
            margin: 0;
            font-family: 'Fredoka One', cursive, sans-serif;
            height: 100vh;
            background-color: #7eb5e8; /* playful SpongeBob ocean blue */
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .dashboard-container {
            background: #f0e33f; /* SpongeBob yellow */
            width: 500px;
            padding: 40px;
            border-radius: 25px;
            text-align: center;
            border: 5px solid #b47a3d; /* brown outline like SpongeBob sponge edges */
            box-shadow: 0 0 35px rgba(0,0,0,0.3);
        }

        h2 {
            color: #e63a3a; /* bright red for contrast */
            font-size: 36px;
            font-weight: bold;
            margin-bottom: 30px;
            text-shadow: 3px 3px #fff360; /* fun yellow glow */
        }

        .dashboard-btn {
            width: 100%;
            padding: 16px;
            margin: 10px 0;
            border-radius: 20px;
            border: 3px solid #b47a3d;
            font-size: 18px;
            font-weight: bold;
            cursor: pointer;
            background: #fff360; /* light yellow */
            color: #7eb5e8; /* ocean blue text */
            text-shadow: 1px 1px #b47a3d;
            transition: all 0.3s ease;
            box-shadow: 0 4px 12px rgba(0,0,0,0.25);
        }

        .dashboard-btn:hover {
            background: #e63a3a; /* bright red hover */
            color: #fff;
            transform: scale(1.08) rotate(-2deg);
            box-shadow: 0 0 25px #fff360;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="dashboard-container">
            <h2>🧽 Admin Dashboard</h2>

            <asp:Button ID="EmployeeProfiles" runat="server"
                Text="View Employee Profiles"
                CssClass="dashboard-btn"
                OnClick="btnEmployeeProfiles_Click" />

            <asp:Button ID="NumOfDep" runat="server"
                Text="Number of Employees per Department"
                CssClass="dashboard-btn"
                OnClick="NumOfDep_Click" />

            <asp:Button ID="RejectedMedical" runat="server"
                Text="Rejected Medical Leaves"
                CssClass="dashboard-btn"
                OnClick="RejMedical_Click" />

            <asp:Button ID="RemoveDeduct" runat="server"
                Text="Remove Deduction"
                CssClass="dashboard-btn"
                OnClick="RemoveDeduction_Click" />

            <asp:Button ID="UpdateAtt" runat="server"
                Text="Update Attendance"
                CssClass="dashboard-btn"
                OnClick="btnUpdateAtt_Click" />

            <asp:Button ID="ADDHOLIDAY" runat="server"
                Text="Add Holiday"
                CssClass="dashboard-btn"
                OnClick="btnAddHoliday_Click" />

            <asp:Button ID="Initiate_Attendance" runat="server"
                Text="Initiate Attendance"
                CssClass="dashboard-btn"
                OnClick="btnInitiateAtt_Click" />

            <asp:Button ID="Other_Functions" runat="server"
                Text="Other Functions"
                CssClass="dashboard-btn"
                OnClick="btnOthers_Click" />
        </div>
    </form>
</body>
</html>
