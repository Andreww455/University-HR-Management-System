using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class Update_Attendance : System.Web.UI.Page
    {
        string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int empID;
            if (!int.TryParse(txtEmpID.Text, out empID))
            {
                lblMessage.Text = "Please enter a valid Employee ID.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            SqlConnection con = new SqlConnection(connStr);
            SqlCommand cmd = new SqlCommand("Update_Attendance", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Employee_id", empID);

            if (string.IsNullOrWhiteSpace(txtCheckIn.Text))
                cmd.Parameters.AddWithValue("@check_in_time", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@check_in_time", TimeSpan.Parse(txtCheckIn.Text));

            if (string.IsNullOrWhiteSpace(txtCheckOut.Text))
                cmd.Parameters.AddWithValue("@check_out_time", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@check_out_time", TimeSpan.Parse(txtCheckOut.Text));

            con.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            con.Close();

            if (rowsAffected > 0)
            {
                lblMessage.Text = "Attendance updated successfully.";
                lblMessage.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblMessage.Text = "No attendance record found for this employee today.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
