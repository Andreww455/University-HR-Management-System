using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;

namespace WebApplication1
{
    public partial class Initiate_Attendance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadAttendance();
        }

        protected void btnInitiate_Click(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("Initiate_Attendance", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            lblMessage.Text = " Attendance has been initiated for all employees today!";
            lblMessage.ForeColor = System.Drawing.Color.Lime;

            LoadAttendance();
        }

        private void LoadAttendance()
        {
            string connStr = ConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT a.emp_ID, e.first_name + ' ' + e.last_name AS EmployeeName, a.[date], a.check_in_time, a.check_out_time, a.status " +
                    "FROM Attendance a " +
                    "JOIN Employee e ON a.emp_ID = e.employee_id " +
                    "WHERE a.[date] = CAST(GETDATE() AS DATE)",
                    con
                );

                DataTable dt = new DataTable();
                da.Fill(dt);

                gvAttendance.DataSource = dt;
                gvAttendance.DataBind();
            }
        }
    }
}
