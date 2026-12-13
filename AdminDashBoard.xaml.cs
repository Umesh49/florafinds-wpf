using System.Collections.ObjectModel;
using System.Windows;

namespace FloraFinds
{
    public partial class AdminDashBoard : Window
    {
        public AdminDashBoard()
        {
            InitializeComponent();
        }

        private void OnMatchSectionClick(object sender, RoutedEventArgs e)
        {
            Match_Window matchWindow = new Match_Window();
            matchWindow.Show();
        }

        private void OnVolunteerRegistrationClick(object sender, RoutedEventArgs e)
        {
            VolunteerRegistration volunteerWindow = new VolunteerRegistration();
            volunteerWindow.Show();
        }

        private void OnAdminRegistrationClick(object sender, RoutedEventArgs e)
        {
            Admin_Register adminRegistrationWindow = new Admin_Register();
            adminRegistrationWindow.Show();
        }

        private void OnClientRegistrationClick(object sender, RoutedEventArgs e)
        {
            ClientRegistration clientWindow = new ClientRegistration();
            clientWindow.Show();
        }

        private void OnVisitHistorySectionClick(object sender, RoutedEventArgs e)
        {
            VisitHistory visitHistory = new VisitHistory();
            visitHistory.Show();
        }

        private void OnFeedbackSectionClick(object sender, RoutedEventArgs e)
        {
            Feedback_Section feedbacksection = new Feedback_Section();
            feedbacksection.Show();
        }
    }
}
