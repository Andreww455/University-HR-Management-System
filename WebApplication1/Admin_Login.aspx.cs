

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class Admin_Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string adminID = "admin123";
            string adminPassword = "pass123";

            string Id_TRIM = ENTER_ID.Text.Trim();
            string Pass_TRIM = ENTER_PASS.Text.Trim();

            if (Id_TRIM == adminID && Pass_TRIM == adminPassword)
            {
                Session["admin"] = true;
                Response.Redirect("AdminDashboard.aspx");
            }
            else
            {
                Enter_Message.Text = "Invalid Admin ID or Password";
            }
        }
        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

    }
}