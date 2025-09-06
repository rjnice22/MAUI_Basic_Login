using Microsoft.Maui.Controls;

namespace Maui_Basic_Login
{
    public partial class MainPage : ContentPage
    {
        private const string CorrectUserId = "JohnsonHall";         // Use your last name here if required
        private const string CorrectPassword = "Password1";

        public MainPage()
        {
            InitializeComponent();
        }

        // LOGIN BUTTON CLICKED
        private void OnLoginClicked(object sender, EventArgs e)
        {
            string enteredUser = txtUserName.Text?.Trim();
            string enteredPass = txtPassword.Text?.Trim();

            if (enteredUser == CorrectUserId && enteredPass == CorrectPassword)
            {
                lblMessage.TextColor = Colors.Green;
                lblMessage.Text = $"Login successful! Welcome, {enteredUser}.";
            }
            else
            {
                lblMessage.TextColor = Colors.Red;
                lblMessage.Text = $"Login failed! User: {enteredUser}";
            }
        }

        // CANCEL BUTTON CLICKED
        private void OnCancelClicked(object sender, EventArgs e)
        {
            txtUserName.Text = string.Empty;
            txtPassword.Text = string.Empty;
            lblMessage.Text = string.Empty;
        }
    }
}
