using System.Windows;
using ktotoevent_kp.Pages;

namespace ktotoevent_kp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(string fullName)
        {
            InitializeComponent();
            Title = $"КТОТО ЭВЕНТ - Добро пожаловать, {fullName}";
        }

        private void MenuItem_Artists_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ArtistsPage());
        }

        private void MenuItem_Venues_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new VenuesPage());
        }

        private void MenuItem_Clients_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ClientsPage());
        }

        private void MenuItem_Genres_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new GenresPage());
        }

        private void MenuItem_Statuses_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new StatusesPage());
        }

        private void MenuItem_Concerts_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ConcertsPage());
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}