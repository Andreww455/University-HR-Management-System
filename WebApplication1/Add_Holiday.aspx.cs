using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

namespace WebApplication1
{
    public partial class Add_Holiday : System.Web.UI.Page
    {
        string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admin"] == null)
                Response.Redirect("Admin_Login.aspx");

            if (!IsPostBack)
            {
                // ✅ Ensure the Holiday table exists
                RunCreateHolidayProcedure();
            }
        }

        private void RunCreateHolidayProcedure()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("Create_Holiday", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();
                    cmd.ExecuteNonQuery();  // Executes CREATE TABLE IF NOT EXISTS
                    con.Close();
                }
            }
            catch
            {
                // Ignore errors. If table exists, SQL will skip creation.
            }
        }

        // --------------------------------------------------------------
        // Add Holiday Button
        // --------------------------------------------------------------
        protected void btnAddHoliday_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHolidayName.Text) ||
                string.IsNullOrWhiteSpace(txtFromDate.Text) ||
                string.IsNullOrWhiteSpace(txtToDate.Text))
            {
                lblMessage.Text = "Please fill out all fields.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("Add_Holiday", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@holiday_name", txtHolidayName.Text.Trim());
                cmd.Parameters.AddWithValue("@from_date", DateTime.Parse(txtFromDate.Text.Trim()));
                cmd.Parameters.AddWithValue("@to_date", DateTime.Parse(txtToDate.Text.Trim()));

                con.Open();
                cmd.ExecuteNonQuery();
            }

            lblMessage.Text = "Holiday Added Successfully!";
            lblMessage.ForeColor = System.Drawing.Color.Lime;

            txtHolidayName.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";
        }

        // --------------------------------------------------------------
        // View all holidays
        // --------------------------------------------------------------
        protected void btnViewHolidays_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmdSelect = new SqlCommand(
                    "SELECT holiday_id, holiday_name, from_date, to_date FROM Holiday",
                    con
                );

                con.Open();
                SqlDataReader reader = cmdSelect.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                gvHolidays.DataSource = dt;
                gvHolidays.DataBind();
                gvHolidays.Visible = true;

                reader.Close();
            }
        }
    }
}
