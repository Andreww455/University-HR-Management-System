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
    public partial class NumberOfDep : System.Web.UI.Page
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
                LoadDepartmentCounts();
            }
        }

        private void LoadDepartmentCounts()
        {
            SqlConnection con = new SqlConnection(connStr);

            SqlCommand cmd = new SqlCommand("SELECT * FROM NoEmployeeDept", con);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);

            numberofdep.DataSource = dt;
            numberofdep.DataBind();

            reader.Close();
            con.Close();
        }
    }
}