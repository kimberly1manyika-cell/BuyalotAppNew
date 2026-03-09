using Microsoft.Maui.Controls;

namespace BuyalotAppNew
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EmailEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                await DisplayAlert("Error", "Please enter both email and password", "OK");
                return;
            }

            // make the loginp login process
            await DisplayAlert("Success", "Login successful!", "OK");
            await Navigation.PushAsync(new MainPage());
        }

        private async void OnForgotPasswordTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Forgot Password", "Password reset feature coming soon!", "OK");
        }

        private async void OnSignUpTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Sign Up", "Registration feature coming soon!", "OK");
        }
    }
}