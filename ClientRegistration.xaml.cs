using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FloraFinds
{
    public partial class ClientRegistration : Window
    {
        private List<Client> clients = new List<Client>();

        public ClientRegistration()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ClearFormFields();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            Client newClient = new Client
            {
                Name = NameTextBox.Text,
                Email = EmailTextBox.Text,
                PhoneNumber = PhoneNumberTextBox.Text,
                State = StateTextBox.Text,
                City = CityTextBox.Text,
                Pincode = PincodeTextBox.Text
            };

            clients.Add(newClient);

            ClearFormFields();

            MessageBox.Show("Client information submitted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private bool ValidateForm()
        {
            return
                ValidateEmptyFields() &&
                ValidateEmail() &&
                ValidatePhoneNumber() &&
                ValidatePincode() &&
                ValidateLandmark();
        }


        private bool ValidateEmptyFields()
        {
            TextBox[] textboxes = { NameTextBox, EmailTextBox, PhoneNumberTextBox, StateTextBox, CityTextBox, PincodeTextBox };

            foreach (var textBox in textboxes)
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    ShowValidationError("Please fill in all fields.");
                    SetTextBoxErrorStyle(textBox);
                    return false;
                }
                else
                {
                    SetTextBoxDefaultStyle(textBox);
                }
            }

            return true;
        }

        private bool ValidateEmail()
        {
            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                ShowValidationError("Please enter an email address.");
                SetTextBoxErrorStyle(EmailTextBox);
                return false;
            }

            if (!IsValidEmail(EmailTextBox.Text))
            {
                ShowValidationError("Please enter a valid email address.");
                SetTextBoxErrorStyle(EmailTextBox);
                return false;
            }

            return true;
        }

        private bool ValidatePhoneNumber()
        {
            if (string.IsNullOrWhiteSpace(PhoneNumberTextBox.Text))
            {
                ShowValidationError("Please enter a phone number.");
                SetTextBoxErrorStyle(PhoneNumberTextBox);
                return false;
            }

            if (!IsValidPhoneNumber(PhoneNumberTextBox.Text))
            {
                ShowValidationError("Please enter a valid phone number.");
                SetTextBoxErrorStyle(PhoneNumberTextBox);
                return false;
            }

            return true;
        }

        private void ShowValidationError(string message)
        {
            MessageBox.Show(message, "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void SetTextBoxErrorStyle(TextBox textBox)
        {
            textBox.BorderBrush = Brushes.Red;
        }

        private void SetTextBoxDefaultStyle(TextBox textBox)
        {
            textBox.BorderBrush = SystemColors.ControlDarkDarkBrush;
        }

        private void ClearFormFields()
        {
            TextBox[] textboxes = { NameTextBox, EmailTextBox, PhoneNumberTextBox, StateTextBox, CityTextBox, PincodeTextBox };

            foreach (var textBox in textboxes)
            {
                textBox.Clear();
                SetTextBoxDefaultStyle(textBox);
            }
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

        private bool IsValidPhoneNumber(string phoneNumber)
        {
            return Regex.Match(phoneNumber, @"^[0-9]+$").Success;
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                SetTextBoxDefaultStyle(textBox);
            }
        }

        private bool ValidatePincode()
        {
            if (!IsValidPincode(PincodeTextBox.Text))
            {
                ShowValidationError("Please enter a valid pincode (numeric characters only).");
                PincodeTextBox.BorderBrush = Brushes.Red;
                return false;
            }

            return true;
        }
        private bool ValidateLandmark()
        {
            if (string.IsNullOrWhiteSpace(LandmarkTextBox.Text))
            {
                ShowValidationError("Please provide a landmark.");
                LandmarkTextBox.BorderBrush = Brushes.Red;
                return false;
            }

            return true;
        }

        private bool IsValidPincode(string pincode)
        {
            return Regex.Match(pincode, @"^[0-9]+$").Success;
        }

    }
}
