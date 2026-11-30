using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using ktotoevent_kp.Pages;

namespace ktotoevent_kp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(string fullName)
        {
            InitializeComponent();
            Title = string.Format("Добро пожаловать, {0}", fullName);
        }

        private void ArtistsMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ArtistsPage());
        }

        private void ConcertsMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ConcertsPage());
        }
    }
}
