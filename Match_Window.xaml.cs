using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace FloraFinds
{
    public partial class Match_Window : Window
    {
        private List<Client> clients;
        private List<Volunteer> volunteers;

        public Match_Window()
        {
            InitializeComponent();

            clients = new List<Client>
            {
                new Client { CID = 1, Name = "Client1",City = "City1", Pincode = "10000", Landmark = "Landmark1" },
                new Client { CID = 2, Name = "Client2", City = "City1", Pincode = "10020", Landmark = "Landmark2" },
                new Client { CID = 3, Name = "Client3", City = "City1", Pincode = "10003", Landmark = "Landmark3" },
                new Client { CID = 4, Name = "Client4", City = "City2", Pincode = "30000", Landmark = "Landmark4" }
            };

            volunteers = new List<Volunteer>
            {
                new Volunteer { VID = 1, Name = "Volunteer1",  City = "City1", Pincode = "10010",  TravelDistance = 20 },
                new Volunteer { VID = 2, Name = "Volunteer2",  City = "City1", Pincode = "10030",  TravelDistance = 10 },
                new Volunteer { VID = 3, Name = "Volunteer3",  City = "City1", Pincode = "10050",  TravelDistance = 20 },
                new Volunteer { VID = 4, Name = "Volunteer4",  City = "City2", Pincode = "29555",  TravelDistance = 15 }
            };

            DisplayData();
        }

        private void DisplayData()
        {
            ClientComboBox.ItemsSource = clients;
        }

        private void ScheduleButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedItem == null || VolunteerComboBox.SelectedItem == null)
            {
                ShowMessage("Error", "Select both a client and a volunteer before confirming the match.", MessageBoxImage.Error);
                return;
            }

            Client selectedClient = (Client)ClientComboBox.SelectedItem;
            Volunteer selectedVolunteer = (Volunteer)VolunteerComboBox.SelectedItem;

            ShowMessage("Match Successful", $"{selectedVolunteer.Name} has been assigned to {selectedClient.Name}.", MessageBoxImage.Information);
            Schedule_Section scheduleWindow = new Schedule_Section(selectedClient.Name, selectedVolunteer.Name);
            scheduleWindow.Show();
            this.Close();
        }

        private void DisplayFilteredVolunteers(List<Volunteer> filteredVolunteers)
        {
            if (filteredVolunteers.Count == 0)
            {
                ShowMessage("No Volunteers Found", "No volunteers match the criteria.", MessageBoxImage.Information);
            }

            VolunteerComboBox.ItemsSource = filteredVolunteers;
        }

        private void ShowMessage(string title, string message, MessageBoxImage icon)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, icon);
        }

        private void Find_Volunteer(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedItem == null)
            {
                ShowMessage("Error", "Select a client before finding volunteers.", MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(NumberTextBox.Text))
            {
                ShowMessage("Error", "Enter an approximate distance before finding volunteers.", MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(NumberTextBox.Text, out int approxDistance))
            {
                ShowMessage("Error", "Enter a valid number for the approximate distance.", MessageBoxImage.Error);
                return;
            }

            Client selectedClient = (Client)ClientComboBox.SelectedItem;
            var filteredVolunteers = volunteers
                .Where(volunteer =>
                    Math.Abs(int.Parse(selectedClient.Pincode) - int.Parse(volunteer.Pincode)) <= approxDistance / 2 + Math.Ceiling((double)volunteer.TravelDistance / 2))
                .ToList();

            if (filteredVolunteers.Any())
            {
                ShowMessage("Volunteers Found", $"{filteredVolunteers.Count} volunteer(s) found!", MessageBoxImage.Information);
                DisplayFilteredVolunteers(filteredVolunteers);
            }
            else
            {
                ShowMessage("No Volunteers Found", "No volunteers match the criteria.", MessageBoxImage.Information);
            }
        }
    }
}
