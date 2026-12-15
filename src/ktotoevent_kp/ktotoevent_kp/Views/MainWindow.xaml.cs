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
            var employeesMenuItem = (System.Windows.Controls.MenuItem)FindName("EmployeesMenuItem");
            employeesMenuItem.Visibility = App.CurrentUser != null &&
                string.Equals(App.CurrentUser.Role, "Администратор", System.StringComparison.OrdinalIgnoreCase)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void MenuItem_Artists_Click(object sender, RoutedEventArgs e)
        {
            if (!CanOpenDirectory()) return;
            MainFrame.Navigate(new ArtistsPage());
        }

        private void MenuItem_Venues_Click(object sender, RoutedEventArgs e)
        {
            if (!CanOpenDirectory()) return;
            MainFrame.Navigate(new VenuesPage());
        }

        private void MenuItem_Clients_Click(object sender, RoutedEventArgs e)
        {
            if (!CanOpenDirectory()) return;
            MainFrame.Navigate(new ClientsPage());
        }

        private void MenuItem_Genres_Click(object sender, RoutedEventArgs e)
        {
            if (!CanOpenDirectory()) return;
            MainFrame.Navigate(new GenresPage());
        }

        private void MenuItem_Statuses_Click(object sender, RoutedEventArgs e)
        {
            if (!CanOpenDirectory()) return;
            MainFrame.Navigate(new StatusesPage());
        }

        private void MenuItem_Concerts_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ConcertsPage());
        }

        private void MenuItem_Employees_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser == null ||
                !string.Equals(App.CurrentUser.Role, "Администратор", System.StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Доступ разрешён только администраторам.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MainFrame.Navigate(new EmployeesPage());
        }

        private bool CanOpenDirectory()
        {
            if (App.CurrentUser != null &&
                (string.Equals(App.CurrentUser.Role, "Менеджер", System.StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(App.CurrentUser.Role, "Администратор", System.StringComparison.OrdinalIgnoreCase)))
                return true;

            MessageBox.Show("Чтобы просматривать справочники, необходимо быть менеджером.",
                "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}