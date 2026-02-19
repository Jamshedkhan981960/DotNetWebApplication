using System;
using System.Web.UI;

namespace HelloAzureDevOps
{
    public partial class Login : Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "admin" && password == "password")
            {
                lblResult.Text = "Login successful!";
            }
            else
            {
                lblResult.Text = "Invalid username or password.";
            }
        }
    }
}
