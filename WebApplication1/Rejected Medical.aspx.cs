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
    public partial class Rejected_Medical : System.Web.UI.Page
    {
        string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Protect page: only admins
            if (Session["admin"] == null)
            {
                Response.Redirect("Admin_Login.aspx");
            }

            // Load data only on first page load
            if (!IsPostBack)
            {
                LoadRejectedMedicalLeaves();
            }
        }

        private void LoadRejectedMedicalLeaves()
        {
            SqlConnection con = new SqlConnection(connStr);

            SqlCommand cmd = new SqlCommand("SELECT * FROM allRejectedMedicals", con);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);

            gvRejMedical.DataSource = dt;
            gvRejMedical.DataBind();

            reader.Close();
            con.Close();
        }
    }
}