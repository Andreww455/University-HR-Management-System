<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="admin2.aspx.cs" Inherits="WebApplication1.admin2" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Dashboard</title>

    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet"/>

    <style>
        /* Font */
        @import url('https://fonts.googleapis.com/css2?family=Fredoka+One&display=swap');

        body {
            font-family: 'Fredoka One', cursive;
            background: linear-gradient(to bottom, #7eb5e8 0%, #fff360 100%);
            color: #e63a3a;
        }

        /* HEADER */
        .dashboard-header {
            background: #f0e33f;
            color: #b47a3d;
            padding: 30px;
            border-radius: 25px;
            text-align: center;
            margin-bottom: 30px;
            box-shadow: 0 6px 15px rgba(0,0,0,0.2);
            border: 5px solid #e63a3a;
        }
        .dashboard-header h1 {
            font-size: 36px;
            margin-bottom: 10px;
        }
        .dashboard-header p {
            font-size: 18px;
            color: #7eb5e8;
            margin: 0;
        }

        /* CARDS */
        .card {
            background: #fff360;
            border-radius: 20px;
            border: 3px solid #b47a3d;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
            padding: 20px;
            color: #e63a3a;
        }
        .card-title {
            font-size: 20px;
            font-weight: 700;
            color: #e63a3a;
        }
        .card p {
            font-size: 15px;
            color: #b47a3d;
        }

        /* INPUT LABELS */
        .input-label {
            font-weight: 600;
            color: #b47a3d !important;
        }

        /* INPUT FIELDS */
        .form-control {
            border: 2px solid #e63a3a;
            border-radius: 12px;
            background: #fff;
            color: #b47a3d;
            font-weight: bold;
        }

        /* BUTTONS */
        .btn {
            border-radius: 25px !important;
            font-weight: 700 !important;
            padding: 10px 20px !important;
            font-size: 16px !important;
        }
        .btn-primary {
            background-color: #f0e33f !important;
            border-color: #e63a3a !important;
            color: #b47a3d !important;
        }
        .btn-primary:hover {
            background-color: #fff360 !important;
            color: #e63a3a !important;
        }
        .btn-warning {
            background-color: #e63a3a !important;
            border-color: #b47a3d !important;
            color: #fff !important;
        }
        .btn-warning:hover {
            background-color: #b47a3d !important;
            color: #fff360 !important;
        }
        .btn-info {
            background-color: #7eb5e8 !important;
            border-color: #7eb5e8 !important;
            color: #fff !important;
        }
        .btn-info:hover {
            background-color: #fff360 !important;
            color: #e63a3a !important;
        }

        /* TABLE */
        .table {
            background: #fff360;
            border: 3px solid #b47a3d;
            border-radius: 15px;
            overflow: hidden;
            color: #e63a3a;
        }
        .table-striped tbody tr:nth-child(odd){
            background-color: #f0e33f !important;
        }
        .table-striped tbody tr:nth-child(even){
            background-color: #fff360 !important;
        }

        /* ALERTS */
        .alert {
            border-radius: 15px;
            border: 2px solid #b47a3d;
            background: #7eb5e8 !important;
            color: #fff !important;
            font-weight: 700;
        }

    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="container mt-4">

            <!-- HEADER -->
            <div class="dashboard-header">
                <h1> Admin Dashboard</h1>
                <p>Manage attendance, leaves, and employee performance</p>
            </div>

            <!-- MESSAGE AREA -->
            <asp:Label ID="lblMessage" runat="server"
                CssClass="alert alert-info w-100 d-block"
                Visible="false"></asp:Label>

            <!-- FEATURE GRID -->
            <div class="row g-4">

                <!-- 1: Yesterday's Attendance -->
                <div class="col-md-6 col-lg-4">
                    <div class="card">
                        <h5 class="card-title">Yesterday's Attendance</h5>
                        <p>View attendance records from yesterday.</p>
                        <asp:Button ID="btnViewAttendance" runat="server" Text="View Attendance"
                            OnClick="btnViewAttendance_Click" CssClass="btn btn-primary w-100" />
                    </div>
                </div>

                <!-- 2: Winter Performance -->
                <div class="col-md-6 col-lg-4">
                    <div class="card">
                        <h5 class="card-title">Winter Semester Performance</h5>
                        <p>Check employee performance data for winter semesters.</p>
                        <asp:Button ID="btnViewPerformance" runat="server" Text="View Performance"
                            OnClick="btnViewPerformance_Click" CssClass="btn btn-primary w-100" />
                    </div>
                </div>

                <!-- 3: Remove Holiday Attendance -->
                <div class="col-md-6 col-lg-4">
                    <div class="card">
                        <h5 class="card-title">Remove Holiday Attendance</h5>
                        <p>Delete attendance entries recorded during official holidays.</p>
                        <asp:Button ID="btnRemoveHoliday" runat="server" Text="Remove Holiday Records"
                            OnClick="btnRemoveHoliday_Click" CssClass="btn btn-warning w-100" />
                    </div>
                </div>

                <!-- 4: Remove Unattended Dayoff -->
                <div class="col-md-6 col-lg-4">
                    <div class="card">
                        <h5 class="card-title">Remove Unattended Dayoff</h5>
                        <p>Remove unattended dayoff records for an employee.</p>

                        <label class="input-label">Employee ID</label>
                        <asp:TextBox ID="txtDayoffEmployee" runat="server"
                            CssClass="form-control mb-2" placeholder="Employee ID"></asp:TextBox>

                        <asp:Button ID="btnRemoveDayoff" runat="server" Text="Remove Dayoff"
                            OnClick="btnRemoveDayoff_Click" CssClass="btn btn-warning w-100" />
                    </div>
                </div>

                <!-- 5: Remove Approved Leaves -->
                <div class="col-md-6 col-lg-4">
                    <div class="card">
                        <h5 class="card-title">Remove Approved Leaves</h5>
                        <p>Clear approved leave attendance for an employee.</p>

                        <label class="input-label">Employee ID</label>
                        <asp:TextBox ID="txtLeavesEmployee" runat="server"
                            CssClass="form-control mb-2" placeholder="Employee ID"></asp:TextBox>

                        <asp:Button ID="btnRemoveLeaves" runat="server" Text="Remove Leaves"
                            OnClick="btnRemoveLeaves_Click" CssClass="btn btn-warning w-100" />
                    </div>
                </div>

                <!-- 6: Replace Employee -->
                <div class="col-md-6 col-lg-4">
                    <div class="card">
                        <h5 class="card-title">Replace Employee</h5>
                        <p>Schedule a replacement employee for a defined time period.</p>

                        <label class="input-label">Employee to Replace</label>
                        <asp:TextBox ID="txtEmp1" runat="server"
                            CssClass="form-control mb-2" placeholder="Employee ID"></asp:TextBox>

                        <label class="input-label">Replacement Employee</label>
                        <asp:TextBox ID="txtEmp2" runat="server"
                            CssClass="form-control mb-2" placeholder="Replacement ID"></asp:TextBox>

                        <label class="input-label">From Date</label>
                        <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date"
                            CssClass="form-control mb-2"></asp:TextBox>

                        <label class="input-label">To Date</label>
                        <asp:TextBox ID="txtToDate" runat="server" TextMode="Date"
                            CssClass="form-control mb-3"></asp:TextBox>

                        <asp:Button ID="btnReplace" runat="server" Text="Replace Employee"
                            OnClick="btnReplace_Click" CssClass="btn btn-primary w-100" />
                    </div>
                </div>

                <!-- 7: Update Employment Status -->
                <div class="col-md-12">
                    <div class="card">
                        <h5 class="card-title">Update Employment Status</h5>
                        <p>Automatically update employment status based on leave data.</p>

                        <div class="row g-2">
                            <div class="col-md-4">
                                <asp:TextBox ID="txtStatusEmployee" runat="server"
                                    CssClass="form-control" placeholder="Employee ID (optional)"></asp:TextBox>
                            </div>

                            <div class="col-md-4">
                                <asp:Button ID="btnUpdateStatus" runat="server" Text="Update Status"
                                    OnClick="btnUpdateStatus_Click" CssClass="btn btn-primary w-100" />
                            </div>

                            <div class="col-md-4">
                                <asp:Button ID="btnUpdateAllStatus" runat="server" Text="Update All Employees"
                                    OnClick="btnUpdateAllStatus_Click" CssClass="btn btn-info w-100" />
                            </div>
                        </div>
                    </div>
                </div>

            </div>

            <!-- GRIDVIEW -->
            <asp:GridView ID="gvResults" runat="server"
                CssClass="table table-striped mt-4"
                Visible="false" AutoGenerateColumns="true">
            </asp:GridView>

        </div>
    </form>
</body>
</html>