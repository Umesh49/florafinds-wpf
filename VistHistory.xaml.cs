using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace FloraFinds
{
    public partial class VisitHistory : Window
    {
        public ObservableCollection<ScheduleVisit> UpcomingVisits { get; set; }

        public VisitHistory()
        {
            InitializeComponent();
            UpcomingVisits = GetSampleData();
            upcomingVisitsListView.ItemsSource = UpcomingVisits;
        }

        private ObservableCollection<ScheduleVisit> GetSampleData()
        {
            return new ObservableCollection<ScheduleVisit>
            {
                new ScheduleVisit { ScheduleDate = DateTime.Now.AddDays(1), ScheduleTime = TimeSpan.FromHours(10), VolunteerName = "Volunteer 1", ClientName = "Client A", Status = "Completed" },
                new ScheduleVisit { ScheduleDate = DateTime.Now.AddDays(2), ScheduleTime = TimeSpan.FromHours(14), VolunteerName = "Volunteer 2", ClientName = "Client B", Status = "Pending" },
                new ScheduleVisit { ScheduleDate = DateTime.Now.AddDays(3), ScheduleTime = TimeSpan.FromHours(16), VolunteerName = "Volunteer 3", ClientName = "Client C", Status = "Scheduled" },
            };
        }

    }
}
