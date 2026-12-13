using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace FloraFinds
{
    public partial class Schedule_Section : Window
    {
        private ObservableCollection<ScheduleVisit> scheduledVisitsList;

        public Schedule_Section(string clientName, string volunteerName)
        {
            InitializeComponent();
            SelectedClientTextBox.Text = clientName;
            SelectedVolunteerTextBox.Text = volunteerName;
            scheduledVisitsList = new ObservableCollection<ScheduleVisit>();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (ScheduleSelectedDate.SelectedDate.HasValue)
            {
                DateTime selectedDateTime = ScheduleSelectedDate.SelectedDate.Value;

                if (selectedDateTime < DateTime.Today)
                {
                    MessageBox.Show("Please select a valid date.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int selectedHour = hoursComboBox.SelectedIndex + 1;
                string amPm = amRadioButton.IsChecked == true ? "AM" : "PM";
                if (selectedHour == 12 && amPm == "AM")
                {
                    selectedHour = 0;
                }
                else if (selectedHour < 12 && amPm == "PM")
                {
                    selectedHour += 12;
                }

                selectedDateTime = selectedDateTime.AddHours(selectedHour);

                ScheduleVisit visit = new ScheduleVisit
                {
                    ScheduleDate = selectedDateTime,
                    VolunteerName = SelectedVolunteerTextBox.Text,
                    ClientName = SelectedClientTextBox.Text,
                    Status = "pending"
                };

                scheduledVisitsList.Add(visit);

                string selectedDate = selectedDateTime.ToShortDateString();
                string selectedTimeText = selectedDateTime.ToShortTimeString();
                MessageBox.Show($"Visit has been scheduled for {selectedDate} at {selectedTimeText}",
                                "Visit Scheduled",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Please select a date before scheduling the visit.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
