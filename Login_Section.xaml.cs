using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FloraFinds
{
    public partial class LoginModule : Window
    {
        private const int MinPasswordLength = 6;

        public LoginModule()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateInput())
            {
                string selectedRole = "Admin";

                DisplaySuccessMessage($"{selectedRole} Login Successful", "Welcome to the dashboard!");
                OpenDashboard<AdminDashBoard>();
            }
        }

        private void OpenDashboard<T>() where T : Window, new()
        {
            new T().Show();
            Close();
        }

        private bool ValidateInput()
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtEmailID.Text) || !IsValidEmail(txtEmailID.Text))
            {
                DisplayValidationMessage("Validation Error", "Please enter a valid Gmail address.", txtEmailID);
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Password) || txtPassword.Password.Length < MinPasswordLength)
            {
                DisplayValidationMessage("Validation Error", $"Password must be at least {MinPasswordLength} characters long.", txtPassword);
                isValid = false;
            }

            return isValid;
        }

        private bool IsValidEmail(string email)
        {
            var regex = new Regex(@"^[a-zA-Z0-9_.+-]+@gmail\.com$");
            return regex.IsMatch(email);
        }

        private void DisplayValidationMessage(string title, string message, Control controlWithBorder)
        {
            DisplayMessageBox(title, message, MessageBoxButton.OK, MessageBoxImage.Error);
            HighlightTextBox(controlWithBorder);
        }

        private void HighlightTextBox(Control textBox)
        {
            textBox.BorderBrush = Brushes.Red;
            textBox.BorderThickness = new Thickness(2);
        }

        private void ResetTextBoxHighlight(Control textBox)
        {
            textBox.ClearValue(BorderBrushProperty);
            textBox.ClearValue(BorderThicknessProperty);
        }

        private void DisplaySuccessMessage(string title, string message)
        {
            DisplayMessageBox(title, message, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DisplayMessageBox(string title, string message, MessageBoxButton button, MessageBoxImage icon)
        {
            MessageBox.Show(message, title, button, icon);
        }
    }
}
