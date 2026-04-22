using System;

namespace WebApplication1
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admin"] == null)
            {
                Response.Redirect("Admin_Login.aspx");
            }
        }

        protected void btnEmployeeProfiles_Click(object sender, EventArgs e)
        {
            Response.Redirect("Employee_Profiles.aspx");
        }

        protected void NumOfDep_Click(object sender, EventArgs e)
        {
            Response.Redirect("NumberOfDep.aspx");
        }
        protected void RejMedical_Click(object sender, EventArgs e)
        {
            Response.Redirect("Rejected Medical.aspx");
        }
        protected void RemoveDeduction_Click(object sender, EventArgs e)
        {
            Response.Redirect("Remove_Deduction.aspx");
        }
        protected void btnUpdateAtt_Click(object sender, EventArgs e)
        {
            Response.Redirect("Update_Attendance.aspx");
        }

        protected void btnAddHoliday_Click(object sender, EventArgs e)
        {
            Response.Redirect("Add_Holiday.aspx");
        }

       protected void btnInitiateAtt_Click(Object sender, EventArgs e)
        {
            Response.Redirect("Initiate_Attendance.aspx");
        }
        protected void btnOthers_Click(Object sender, EventArgs e)
        {
            Response.Redirect("admin2.aspx");
        }
    }
}
