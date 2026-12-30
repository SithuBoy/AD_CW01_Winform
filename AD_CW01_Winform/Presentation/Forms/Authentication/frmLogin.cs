using AD_CW01_Winform.Application.Features.Authentication;
using AD_CW01_Winform.Application.Features.Authentication.DTOs;
using AD_CW01_Winform.Application.Features.Authentication.Validators;
using AD_CW01_Winform.Infrastructure.Persistence;
using AD_CW01_Winform.Infrastructure.Security;
using AD_CW01_Winform.Presentation.Forms.Admin;
using AD_CW01_Winform.Presentation.Forms.Customer;
using Material3.WinForms.Drawing;
using MaterialSkin3;
using Material3;
using Material3.WinForms;
using Material3.WinForms.Theming;
using Material3.Core;

namespace AD_CW01_Winform.Presentation.Forms.Authentication
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();

            #region Material3 Themeing
            
                #endregion

            #region MaterialSkin Themeing
            //var materialSkinManager = MaterialSkinManager.Instance;

            //materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;

            //materialSkinManager.ColorScheme = new ColorScheme(
            //    Primary.Blue800,
            //    Primary.Blue900,
            //    Primary.Blue500,
            //    Accent.Amber400,
            //    TextShade.WHITE
            //);
            #endregion
        }

        private void lblNewAccount_Click(object sender, EventArgs e)
        {
            frmCreateAccount createAccount = new frmCreateAccount();
            createAccount.ShowDialog();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            lblStatus.Visible = true;
            lblStatus.Text = "Authenticating...";
            await loginMethod();
            lblStatus.Visible = false;
        }

        private async Task<int> loginMethod()
        {
            using var context = DatabaseContextFactory.Create();

            var repository = new AuthenticationRepository(context);
            var passwordHasher = new PasswordHasher();
            var validator = new LoginRequestValidator();

            var loginService = new LoginService(repository, passwordHasher, validator);

            var request = new LoginRequest
            {
                Username = txtUsername.Text,
                Password = txtPassword.Text
            };

            var result = await loginService.LoginAsync(request);

            if (result is null)
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStatus.Visible = false;
                txtUsername01.Focus();
                return 0;
            }

            lblStatus.Text = "Authentication Successful!";

            if (result.Role == "Administrator")
            {
                frmAdminDashboard adminDashboard = new frmAdminDashboard();
                adminDashboard.Show();
                this.Hide();
            }
            else if (result.Role == "Customer")
            {
                frmCustomerDashboard customerDashboard = new frmCustomerDashboard();
                customerDashboard.Show();
                this.Hide();
            }

            return 0;
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }
    }
}
