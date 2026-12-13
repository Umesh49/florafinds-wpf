using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FloraFinds
{
    public partial class Admin_Register : Window
    {
        private List<Admin> admins = new List<Admin>();
        public Admin_Register()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TextBoxFullName.Text) || string.IsNullOrEmpty(TextBoxEmailID.Text) || string.IsNullOrEmpty(TextBoxPassword.Password))
            {
                ShowMessage("Please complete all required fields.", MessageBoxImage.Warning);
                return;
            }

            if (!IsValidEmail(TextBoxEmailID.Text))
            {
                ShowMessage("Invalid email format. Please provide a valid email address.", MessageBoxImage.Warning);
                return;
            }

            if (!IsStrongPassword(TextBoxPassword.Password))
            {
                ShowMessage("Password must be at least 8 characters long and include at least one number, one letter, and one special character.", MessageBoxImage.Warning);
                return;
            }

            Admin newAdmin = new Admin
            {
                AdminName = TextBoxFullName.Text,
                EmailID = TextBoxEmailID.Text,
                Password = TextBoxPassword.Password
            };

            admins.Add(newAdmin);

            ShowMessage("Registration successful!", MessageBoxImage.Information);
        }


        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsStrongPassword(string password)
        {
            var regex = new Regex(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$");
            return regex.IsMatch(password);
        }

        private void ShowMessage(string message, MessageBoxImage icon)
        {
            MessageBox.Show(message, "FloraFinds", MessageBoxButton.OK, icon);
        }

        private void HighlightTextBox(TextBox textBox)
        {
            textBox.BorderBrush = Brushes.Red;
            textBox.BorderThickness = new Thickness(2);
        }

        private void ResetTextBoxHighlight(TextBox textBox)
        {
            textBox.ClearValue(BorderBrushProperty);
            textBox.ClearValue(BorderThicknessProperty);
        }
    }
}
