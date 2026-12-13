using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace FloraFinds
{
    public partial class Feedback_Section : Window
    {
        public ObservableCollection<Feedback> ClientFeedback { get; set; }
        public ObservableCollection<Feedback> VolunteerFeedback { get; set; }

        public Feedback_Section()
        {
            InitializeComponent();
            InitializeSampleData();
            DataContext = this;
        }

        private void InitializeSampleData()
        {
            ClientFeedback = new ObservableCollection<Feedback>
            {
                new Feedback { FeedbackID = 1, ClientName = "Client A", Rating = 5, Comment = "Excellent service!" },
                new Feedback { FeedbackID = 2, ClientName = "Client B", Rating = 4, Comment = "Good communication" },
                new Feedback { FeedbackID = 3, ClientName = "Client C", Rating = 3, Comment = "Satisfactory experience" },
            };

            VolunteerFeedback = new ObservableCollection<Feedback>
            {
                new Feedback { FeedbackID = 4, VolunteerName = "Volunteer 1", Rating = 4, Comment = "Very helpful volunteer" },
                new Feedback { FeedbackID = 5, VolunteerName = "Volunteer 2", Rating = 3, Comment = "Could improve on punctuality" },
                new Feedback { FeedbackID = 6, VolunteerName = "Volunteer 3", Rating = 5, Comment = "Exceptional commitment" },
            };
        }
    }
}
