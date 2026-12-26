using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TestGIitHubRepositoryProject
{
    public partial class RegistrationPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
              console.writeline("Hi Kavitha");
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string fullName = txtFullName.Text.Trim();
                string email = txtEmail.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string password = txtPassword.Text;

                // TODO: Save to SQL Server using SqlConnection / SqlCommand here
                // (Hash the password before storing it in the database.)

                lblMessage.Text = $"Registration successful! Welcome, {fullName}.";
                lblMessage.Visible = true;

                // Clear fields
                txtFullName.Text = "";
                txtEmail.Text = "";
                txtPhone.Text = "";
                txtPassword.Text = "";
                txtConfirmPassword.Text = "";
            }
        }
    }
    
}
