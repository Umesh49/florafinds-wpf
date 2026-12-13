using Microsoft.Win32;
using FloraFinds;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FloraFinds
{
    public partial class VolunteerRegistration : Window
    {
        private List<Volunteer> volunteer = new List<Volunteer>();

        public VolunteerRegistration()
        {
            InitializeComponent();
        }

        private void Submit_ButtonClick(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            Volunteer volunteerData = new Volunteer()
            {
                Name = NameTextBox.Text,
                Email = EmailTextBox.Text,
                PhoneNumber = PhoneNumberTextBox.Text,
                Address = AddressTextBox.Text,
                City = CityTextBox.Text,
                Pincode = PincodeTextBox.Text,
            };

            volunteer.Add(volunteerData);

            ClearFormFields();

            MessageBox.Show("Volunteer information submitted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private bool ValidateForm()
        {
            bool isValid = true;

            isValid &= ValidateRequiredField(NameTextBox, "Name is required.");
            isValid &= ValidateEmail();
            isValid &= ValidatePhoneNumber();
            isValid &= ValidateRequiredField(AddressTextBox, "Address is required.");
            isValid &= ValidateRequiredField(CityTextBox, "City is required.");
            isValid &= ValidateNumericField(PincodeTextBox, "Pincode must be a number.");
            isValid &= ValidateNumericField(TravelDistanceTextBox, "Distance must be a number.");
            isValid &= ValidateSkill();

            return isValid;
        }

        private bool ValidateRequiredField(TextBox textBox, string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                ShowError(errorMessage, "Validation Error");
                HighlightTextBox(textBox);
                return false;
            }

            ResetTextBoxHighlight(textBox);
            return true;
        }

        private bool ValidateEmail()
        {
            string emailPattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";

            if (!Regex.IsMatch(EmailTextBox.Text, emailPattern))
            {
                ShowError("Please enter a valid email address.", "Validation Error");
                HighlightTextBox(EmailTextBox);
                return false;
            }

            ResetTextBoxHighlight(EmailTextBox);
            return true;
        }

        private bool ValidatePhoneNumber()
        {
            string phonePattern = @"^[0-9]+$";

            if (!Regex.IsMatch(PhoneNumberTextBox.Text, phonePattern))
            {
                ShowError("Please enter a valid phone number.", "Validation Error");
                HighlightTextBox(PhoneNumberTextBox);
                return false;
            }

            ResetTextBoxHighlight(PhoneNumberTextBox);
            return true;
        }

        private bool ValidateNumericField(TextBox textBox, string errorMessage)
        {
            if (!IsNumeric(textBox.Text))
            {
                ShowError(errorMessage, "Validation Error");
                HighlightTextBox(textBox);
                return false;
            }

            ResetTextBoxHighlight(textBox);
            return true;
        }

        private bool IsNumeric(string input)
        {
            return Regex.Match(input, @"^[0-9]+$").Success;
        }

        private bool ValidateSkill()
        {
            if (SkillsContainer.Items.Count == 0)
            {
                ShowError("Please add at least one skill.", "Validation Error");
                SkillsTextBox.BorderBrush = Brushes.Red;
                return false;
            }
            else
            {
                SkillsTextBox.BorderBrush = SystemColors.ControlDarkDarkBrush;
                return true;
            }
        }

        private void AddSkill_Click(object sender, RoutedEventArgs e)
        {
            string skill = SkillsTextBox.Text.Trim();

            if (!string.IsNullOrEmpty(skill))
            {
                SkillsContainer.Items.Add(skill);
                SkillsTextBox.Clear();
                SkillsContainer.Visibility = Visibility.Visible;
            }
        }

        private void DisplaySkillsInTextBox()
        {
            SkillsContainer.Text = string.Join(", ", SkillsContainer.Items.Cast<string>());
        }

        private void ClearFormFields()
        {
            TextBox[] textboxes = { NameTextBox, EmailTextBox, PhoneNumberTextBox, AddressTextBox, CityTextBox, PincodeTextBox, LandmarkTextBox, TravelDistanceTextBox, SkillsTextBox };

            foreach (var textBox in textboxes)
            {
                textBox.Clear();
                ResetTextBoxHighlight(textBox);
            }

            SkillsContainer.Items.Clear();
            SkillsTextBox.Clear();
            ResetTextBoxHighlight(SkillsTextBox);
            SkillsContainer.Visibility = Visibility.Collapsed;
        }


        private void ShowError(string errorMessage, string title)
        {
            MessageBox.Show(errorMessage, title, MessageBoxButton.OK, MessageBoxImage.Error);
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

        private void Upload_HealthInfoButton(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Select Image Files",
                Filter = "Image Files|*.jpg;*.jpeg;*.png|All Files|*.*",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == true)
            {
                MessageBox.Show($"Selected Images:\n{string.Join("\n", openFileDialog.FileNames)}", "Image Upload", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Reset_ButtonClick(object sender, RoutedEventArgs e)
        {
            ClearFormFields();
        }
    }
}
