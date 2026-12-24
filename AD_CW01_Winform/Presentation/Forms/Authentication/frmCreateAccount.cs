using AD_CW01_Winform.Application.Features.Authentication;
using AD_CW01_Winform.Application.Features.Authentication.DTOs;
using AD_CW01_Winform.Application.Features.Authentication.Validators;
using AD_CW01_Winform.Infrastructure.Persistence;
using AD_CW01_Winform.Infrastructure.Security;
using System.Data;

namespace AD_CW01_Winform.Presentation.Forms.Authentication
{
    public partial class frmCreateAccount : Form
    {
        private readonly AuthenticationService _authenticationService;

        public frmCreateAccount()
        {
            InitializeComponent();
        }

        internal frmCreateAccount(AuthenticationService authenticationService)
        {
            InitializeComponent();
            _authenticationService = authenticationService;
        }
        private void btnAddContact_Click(object sender, EventArgs e)
        {
            string contactNumber = txtContactNo.Text.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(contactNumber, @"^\d{10}$"))
            {
                MessageBox.Show("Contact number must contain exactly 10 digits.", "Invalid Contact Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContactNo.Focus();
                return;
            }

            foreach (var item in listContacts.Items)
            {
                if (item.ToString() == contactNumber)
                {
                    MessageBox.Show("Contact number already exists.", "Duplicate Contact Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContactNo.Focus();
                    return;
                }
            }

            listContacts.Items.Add(contactNumber);
            txtContactNo.Clear();
            txtContactNo.Focus();
        }
        private void btnDeleteContact_Click(object sender, EventArgs e)
        {
            if (listContacts.SelectedItem == null)
            {
                MessageBox.Show("Please select a contact number to delete.", "No Contact Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listContacts.Items.Remove(listContacts.SelectedItem);
        }
        private async void btnRegister_Click(object sender, EventArgs e)
        {
            var request = new RegisterCustomerRequest
            {
                FirstName = txtFName.Text.Trim(),
                MiddleName = txtMName.Text.Trim(),
                LastName = txtLName.Text.Trim(),
                NICNo = txtNIC.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                ContactNumbers = listContacts.Items.Cast<object>().Select(item => item.ToString()!).ToList()
            };

            try
            {
                btnRegister.Enabled = false;

                using var context = DatabaseContextFactory.Create();

                var repository = new AuthenticationRepository(context);
                var passwordHasher = new PasswordHasher();
                var validator = new RegisterCustomerValidator();

                var authenticationService = new AuthenticationService(repository, passwordHasher, validator);

                int customerId = await authenticationService.RegisterCustomerAsync(request);

                MessageBox.Show($"Customer registered successfully!\nCustomer ID: {customerId}",
                    "Registration Successful",MessageBoxButtons.OK,MessageBoxIcon.Information);

                ClearRegistrationForm();
            }
            catch (FluentValidation.ValidationException ex)
            {
                string errors = string.Join(Environment.NewLine,ex.Errors.Select(x => x.ErrorMessage).Distinct());

                MessageBox.Show(errors,"Validation Error",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message,"Registration Error",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
            {
                MessageBox.Show($"Database operation failed.\n\n{ex.GetBaseException().Message}","Database Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Unexpected Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            finally
            {
                btnRegister.Enabled = true;
            }
        }
        private void ClearRegistrationForm()
        {
            txtFName.Clear();
            txtMName.Clear();
            txtLName.Clear();
            txtNIC.Clear();
            txtAddress.Clear();
            txtContactNo.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            listContacts.Items.Clear();

            txtFName.Focus();
        }
    }
}
