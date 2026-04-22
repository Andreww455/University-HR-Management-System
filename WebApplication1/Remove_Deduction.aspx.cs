using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

namespace WebApplication1
{
    public partial class Remove_Deduction : System.Web.UI.Page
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
                LoadRemainingDeductions();
            }
        }

        protected void btnRemoveDeductions_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                
                SqlCommand cmdRemove = new SqlCommand("Remove_Deductions", con);
                cmdRemove.CommandType = CommandType.StoredProcedure;
                cmdRemove.ExecuteNonQuery();

                lblMessage.Text = "Deductions for resigned employees have been removed.";
                lblMessage.ForeColor = System.Drawing.Color.Green;

                LoadRemainingDeductions(con);
            }
        }

        private void LoadRemainingDeductions()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                LoadRemainingDeductions(con);
            }
        }

        private void LoadRemainingDeductions(SqlConnection con)
        {
            SqlCommand cmdSelect = new SqlCommand("SELECT * FROM Deduction", con);
            SqlDataReader reader = cmdSelect.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);

            RemovDeduc.DataSource = dt;
            RemovDeduc.DataBind();

            reader.Close();
        }
    }
}
