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
    public partial class Employee_Profiles : System.Web.UI.Page
    {
        string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admin"] == null)
            {
                Response.Redirect("Admin_Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadEmployeeProfiles();
            }

        }
        private void LoadEmployeeProfiles()
        {
            SqlConnection con = new SqlConnection(connStr);

            SqlCommand cmd = new SqlCommand("SELECT * FROM allEmployeeProfiles", con);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);

            gvEmployees.DataSource = dt;
            gvEmployees.DataBind();

            reader.Close();
            con.Close();
        }
   
        
        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}