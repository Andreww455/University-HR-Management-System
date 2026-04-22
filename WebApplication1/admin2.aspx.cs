
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class admin2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnViewAttendance_Click(object sender, EventArgs e)
        {
            string connString = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                // Since allEmployeeAttendance is a VIEW, we SELECT from it
                string query = "SELECT * FROM allEmployeeAttendance";

                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    if (dt.Rows.Count > 0)
                    {
                        gvResults.Visible = true;
                        gvResults.DataSource = dt;
                        gvResults.DataBind();

                        lblMessage.Visible = true;
                        lblMessage.Text = $"Yesterday's attendance loaded successfully. Found {dt.Rows.Count} records.";
                        lblMessage.CssClass = "alert alert-success w-100 d-block";
                    }
                    else
                    {
                        gvResults.Visible = false;
                        lblMessage.Visible = true;
                        lblMessage.Text = "No attendance records found for yesterday.";
                        lblMessage.CssClass = "alert alert-warning w-100 d-block";
                    }
                }
                catch (SqlException ex)
                {
                    gvResults.Visible = false;
                    lblMessage.Visible = true;
                    lblMessage.Text = $"Error loading attendance: {ex.Message}";
                    lblMessage.CssClass = "alert alert-danger w-100 d-block";
                }
            }
        }


        protected void btnViewPerformance_Click(object sender, EventArgs e)
        {
            string connString = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                // allPerformance is a VIEW that shows Winter semester performance
                string query = "SELECT * FROM allPerformance";

                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    if (dt.Rows.Count > 0)
                    {
                        gvResults.Visible = true;
                        gvResults.DataSource = dt;
                        gvResults.DataBind();

                        lblMessage.Visible = true;
                        lblMessage.Text = $"Winter semester performance loaded successfully. Found {dt.Rows.Count} records.";
                        lblMessage.CssClass = "alert alert-success w-100 d-block";
                    }
                    else
                    {
                        gvResults.Visible = false;
                        lblMessage.Visible = true;
                        lblMessage.Text = "No winter semester performance records found.";
                        lblMessage.CssClass = "alert alert-warning w-100 d-block";
                    }
                }
                catch (SqlException ex)
                {
                    gvResults.Visible = false;
                    lblMessage.Visible = true;
                    lblMessage.Text = $"Error: {ex.Message}";
                    lblMessage.CssClass = "alert alert-danger w-100 d-block";
                }
            }
        }

        protected void btnRemoveHoliday_Click(object sender, EventArgs e)
        {
            string connString = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("Remove_Holiday", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        lblMessage.Visible = true;

                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = $"Successfully removed {rowsAffected} attendance records during holidays.";
                            lblMessage.CssClass = "alert alert-success w-100 d-block";
                        }
                        else
                        {
                            lblMessage.Text = "No attendance records found during holiday periods.";
                            lblMessage.CssClass = "alert alert-info w-100 d-block";
                        }

                        // Hide any previous GridView results
                        gvResults.Visible = false;
                    }
                    catch (SqlException ex)
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = $"Error removing holiday attendance: {ex.Message}";
                        lblMessage.CssClass = "alert alert-danger w-100 d-block";
                        gvResults.Visible = false;
                    }
                }
            }
        }

        protected void btnRemoveDayoff_Click(object sender, EventArgs e)
        {
            // Get the employee ID from textbox
            string empIdText = txtDayoffEmployee.Text.Trim();

            if (string.IsNullOrEmpty(empIdText))
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please enter an Employee ID.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            if (!int.TryParse(empIdText, out int employeeId))
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please enter a valid numeric Employee ID.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            // Check if employee exists in database
            string connString = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();
            bool employeeExists = false;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT COUNT(1) FROM Employee WHERE employee_id = @employeeId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@employeeId", employeeId);

                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                employeeExists = count > 0;
            }

            if (!employeeExists)
            {
                lblMessage.Visible = true;
                lblMessage.Text = $"Employee ID {employeeId} does not exist in the database.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("Remove_DayOff", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employee_ID", employeeId);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        lblMessage.Visible = true;

                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = $"Successfully removed {rowsAffected} unattended day-off records for employee {employeeId} in the current month.";
                            lblMessage.CssClass = "alert alert-success w-100 d-block";
                        }
                        else
                        {
                            lblMessage.Text = $"No unattended day-off records found for employee {employeeId} in the current month.";
                            lblMessage.CssClass = "alert alert-info w-100 d-block";
                        }

                        gvResults.Visible = false;
                    }
                    catch (SqlException ex)
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = $"Error removing day-off records: {ex.Message}";
                        lblMessage.CssClass = "alert alert-danger w-100 d-block";
                        gvResults.Visible = false;
                    }
                }
            }
        }

        protected void btnRemoveLeaves_Click(object sender, EventArgs e)
        {
            // Get the employee ID from textbox
            string empIdText = txtLeavesEmployee.Text.Trim();

            if (string.IsNullOrEmpty(empIdText))
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please enter an Employee ID.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            if (!int.TryParse(empIdText, out int employeeId))
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please enter a valid numeric Employee ID.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            // Check if employee exists in database
            string connString = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();
            bool employeeExists = false;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT COUNT(1) FROM Employee WHERE employee_id = @employeeId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@employeeId", employeeId);

                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                employeeExists = count > 0;
            }

            if (!employeeExists)
            {
                lblMessage.Visible = true;
                lblMessage.Text = $"Employee ID {employeeId} does not exist in the database.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("Remove_Approved_Leaves", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employee_id", employeeId);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        lblMessage.Visible = true;

                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = $"Successfully removed {rowsAffected} attendance records during approved leaves for employee {employeeId}.";
                            lblMessage.CssClass = "alert alert-success w-100 d-block";
                        }
                        else
                        {
                            lblMessage.Text = $"No attendance records found during approved leaves for employee {employeeId}.";
                            lblMessage.CssClass = "alert alert-info w-100 d-block";
                        }

                        gvResults.Visible = false;
                    }
                    catch (SqlException ex)
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = $"Error removing approved leave records: {ex.Message}";
                        lblMessage.CssClass = "alert alert-danger w-100 d-block";
                        gvResults.Visible = false;
                    }
                }
            }
        }
        protected void btnReplace_Click(object sender, EventArgs e)
        {
            // Get all input values
            string emp1Text = txtEmp1.Text.Trim();
            string emp2Text = txtEmp2.Text.Trim();
            string fromDateText = txtFromDate.Text.Trim();
            string toDateText = txtToDate.Text.Trim();

            // Validate required fields
            if (string.IsNullOrEmpty(emp1Text) || string.IsNullOrEmpty(emp2Text) ||
                string.IsNullOrEmpty(fromDateText) || string.IsNullOrEmpty(toDateText))
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please fill in all fields.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            // Parse employee IDs
            if (!int.TryParse(emp1Text, out int emp1Id))
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please enter a valid numeric Employee ID for 'Employee to Replace'.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            if (!int.TryParse(emp2Text, out int emp2Id))
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please enter a valid numeric Employee ID for 'Replacement Employee'.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            // Parse dates
            if (!DateTime.TryParse(fromDateText, out DateTime fromDate))
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please enter a valid 'From Date' (yyyy-MM-dd).";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            if (!DateTime.TryParse(toDateText, out DateTime toDate))
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please enter a valid 'To Date' (yyyy-MM-dd).";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            if (fromDate > toDate)
            {
                lblMessage.Visible = true;
                lblMessage.Text = "'From Date' must be less than or equal to 'To Date'.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            if (emp1Id == emp2Id)
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Employee to Replace and Replacement Employee cannot be the same.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }


            string connString = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string sqlMessages = ""; // will hold SQL PRINT messages

                // Capture PRINT messages from SQL Server
                conn.InfoMessage += (sender2, e2) =>
                {
                    sqlMessages += e2.Message + "\n";
                };
                conn.FireInfoMessageEventOnUserErrors = true;

                using (SqlCommand cmd = new SqlCommand("Replace_employee", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Emp1_ID", emp1Id);
                    cmd.Parameters.AddWithValue("@Emp2_ID", emp2Id);
                    cmd.Parameters.AddWithValue("@from_date", fromDate);
                    cmd.Parameters.AddWithValue("@to_date", toDate);

                    try
                    {
                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();

                        lblMessage.Visible = true;

                        // If SQL printed an error → show it
                        if (!string.IsNullOrWhiteSpace(sqlMessages))
                        {
                            lblMessage.Text = sqlMessages;
                            lblMessage.CssClass = "alert alert-warning w-100 d-block";
                            return;
                        }

                        // Otherwise success
                        lblMessage.Text =
                            $"Successfully scheduled replacement: Employee {emp2Id} will replace Employee {emp1Id} from {fromDate:yyyy-MM-dd} to {toDate:yyyy-MM-dd}.";
                        lblMessage.CssClass = "alert alert-success w-100 d-block";

                        // Clear fields
                        txtEmp1.Text = "";
                        txtEmp2.Text = "";
                        txtFromDate.Text = "";
                        txtToDate.Text = "";
                    }
                    catch (Exception ex)
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = "Error: " + ex.Message;
                        lblMessage.CssClass = "alert alert-danger w-100 d-block";
                    }
                }
            }
        }


        protected void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            string empIdText = txtStatusEmployee.Text.Trim();

            // Check if textbox is empty
            if (string.IsNullOrEmpty(empIdText))
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please enter an Employee ID.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            // Validate it's a number
            if (!int.TryParse(empIdText, out int employeeId))
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please enter a valid numeric Employee ID.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            string connString = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();

            // Check if employee exists AND get current status
            string currentStatus = "";
            string employeeName = "";
            bool employeeExists = false;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT first_name, last_name, employment_status FROM Employee WHERE employee_id = @employeeId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@employeeId", employeeId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    employeeExists = true;
                    employeeName = reader["first_name"].ToString() + " " + reader["last_name"].ToString();
                    currentStatus = reader["employment_status"].ToString();
                }
                reader.Close();
            }

            if (!employeeExists)
            {
                lblMessage.Visible = true;
                lblMessage.Text = $"Employee ID {employeeId} does not exist in the database.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            // Update specific employee and get new status
            string newStatus = "";
            int rowsAffected = 0;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("Update_Employment_Status", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Employee_ID", employeeId);

                    try
                    {
                        conn.Open();
                        rowsAffected = cmd.ExecuteNonQuery();

                        // Get the new status
                        string statusQuery = "SELECT employment_status FROM Employee WHERE employee_id = @employeeId";
                        SqlCommand statusCmd = new SqlCommand(statusQuery, conn);
                        statusCmd.Parameters.AddWithValue("@employeeId", employeeId);
                        newStatus = statusCmd.ExecuteScalar().ToString();
                    }
                    catch (SqlException ex)
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = $"Error updating employment status: {ex.Message}";
                        lblMessage.CssClass = "alert alert-danger w-100 d-block";
                        gvResults.Visible = false;
                        return;
                    }
                }
            }

            lblMessage.Visible = true;

            if (rowsAffected > 0)
            {
                if (currentStatus != newStatus)
                {
                    lblMessage.Text = $"✅ Status updated for {employeeName} (ID: {employeeId}):<br/>" +
                                     $"<strong>Before:</strong> {currentStatus}<br/>" +
                                     $"<strong>After:</strong> {newStatus}<br/>" +
                                     $"<em>Employee is {(newStatus == "onleave" ? "on leave" : "active")} today.</em>";
                }
                else
                {
                    lblMessage.Text = $"ℹ️ No change needed for {employeeName} (ID: {employeeId}).<br/>" +
                                     $"Status remains: <strong>{currentStatus}</strong><br/>" +
                                     $"<em>Employee is {(currentStatus == "onleave" ? "on leave" : "active")} today.</em>";
                }
                lblMessage.CssClass = "alert alert-success w-100 d-block";
            }
            else
            {
                lblMessage.Text = $"No changes made for employee {employeeId}.";
                lblMessage.CssClass = "alert alert-info w-100 d-block";
            }

            gvResults.Visible = false;
        }

        protected void btnUpdateAllStatus_Click(object sender, EventArgs e)
        {
            string connString = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();

            // Get all employees with their current status
            DataTable employees = new DataTable();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT employee_id, first_name, last_name, employment_status FROM Employee";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                employees.Load(reader);
                reader.Close();
            }

            if (employees.Rows.Count == 0)
            {
                lblMessage.Visible = true;
                lblMessage.Text = "No employees found in the database.";
                lblMessage.CssClass = "alert alert-warning w-100 d-block";
                return;
            }

            int totalEmployees = employees.Rows.Count;
            int statusChangedCount = 0;
            int errorsCount = 0;
            List<string> changedEmployees = new List<string>();
            List<string> unchangedEmployees = new List<string>();

            // Update each employee and track changes
            foreach (DataRow row in employees.Rows)
            {
                int employeeId = Convert.ToInt32(row["employee_id"]);
                string employeeName = row["first_name"].ToString() + " " + row["last_name"].ToString();
                string beforeStatus = row["employment_status"].ToString();

                try
                {
                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        using (SqlCommand cmd = new SqlCommand("Update_Employment_Status", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Employee_ID", employeeId);

                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();

                            // Get the new status
                            string statusQuery = "SELECT employment_status FROM Employee WHERE employee_id = @employeeId";
                            SqlCommand statusCmd = new SqlCommand(statusQuery, conn);
                            statusCmd.Parameters.AddWithValue("@employeeId", employeeId);
                            string afterStatus = statusCmd.ExecuteScalar().ToString();

                            if (beforeStatus != afterStatus)
                            {
                                statusChangedCount++;
                                changedEmployees.Add($"{employeeName} (ID: {employeeId}): {beforeStatus} → {afterStatus}");
                            }
                            else
                            {
                                unchangedEmployees.Add($"{employeeName} (ID: {employeeId}): {afterStatus}");
                            }
                        }
                    }
                }
                catch
                {
                    errorsCount++;
                }
            }

            lblMessage.Visible = true;

            // Build detailed message
            StringBuilder message = new StringBuilder();

            if (errorsCount == 0)
            {
                message.Append($"✅ <strong>Update Complete!</strong><br/>");
                message.Append($"Total employees: {totalEmployees}<br/>");
                message.Append($"Status changed: {statusChangedCount}<br/>");
                message.Append($"No change needed: {totalEmployees - statusChangedCount}<br/><br/>");

                if (statusChangedCount > 0)
                {
                    message.Append($"<strong>Changed ({statusChangedCount}):</strong><br/>");
                    foreach (string change in changedEmployees.Take(5)) // Show first 5 changes
                    {
                        message.Append($"• {change}<br/>");
                    }
                    if (changedEmployees.Count > 5)
                    {
                        message.Append($"• ... and {changedEmployees.Count - 5} more<br/>");
                    }
                    message.Append($"<br/>");
                }

                if (unchangedEmployees.Count > 0 && changedEmployees.Count <= 5) // Only show if we have space
                {
                    message.Append($"<strong>Unchanged ({unchangedEmployees.Count}):</strong><br/>");
                    foreach (string unchanged in unchangedEmployees.Take(3))
                    {
                        message.Append($"• {unchanged}<br/>");
                    }
                    if (unchangedEmployees.Count > 3)
                    {
                        message.Append($"• ... and {unchangedEmployees.Count - 3} more<br/>");
                    }
                }

                lblMessage.CssClass = "alert alert-success w-100 d-block";
            }
            else
            {
                message.Append($"⚠️ <strong>Update Completed with Errors</strong><br/>");
                message.Append($"Total employees: {totalEmployees}<br/>");
                message.Append($"Successfully updated: {totalEmployees - errorsCount}<br/>");
                message.Append($"Errors: {errorsCount}<br/>");
                message.Append($"Status changed: {statusChangedCount}<br/><br/>");

                if (statusChangedCount > 0)
                {
                    message.Append($"<strong>Changes made:</strong><br/>");
                    foreach (string change in changedEmployees.Take(3))
                    {
                        message.Append($"• {change}<br/>");
                    }
                }

                lblMessage.CssClass = "alert alert-warning w-100 d-block";
            }

            lblMessage.Text = message.ToString();
            gvResults.Visible = false;
        }
    }
}