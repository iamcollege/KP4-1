using System;
using System.Linq;
using System.Windows;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public partial class ConcertEditor : Window
    {
        private readonly Concert concert;

        public ConcertEditor(Concert concert)
        {
            InitializeComponent();
            this.concert = concert;
            LoadLists();
            LoadValues();
        }

        private void LoadLists()
        {
            using (var db = new KtotoContext())
            {
                StatusComboBox.ItemsSource = db.Statuses.OrderBy(x => x.StatusName).ToList();
                ArtistComboBox.ItemsSource = db.Artists.OrderBy(x => x.StageName).ToList();
                VenueComboBox.ItemsSource = db.Venues.OrderBy(x => x.VenueName).ToList();
                ClientComboBox.ItemsSource = db.Clients.OrderBy(x => x.ClientName).ToList();
                EmployeeComboBox.ItemsSource = db.Employees.OrderBy(x => x.FullName).ToList();
            }
        }

        private void LoadValues()
        {
            TitleTextBox.Text = concert.Title ?? "";
            EventDateTextBox.Text = concert.EventDate == default(DateTime) ? "" : concert.EventDate.ToString("dd.MM.yyyy HH:mm");
            TicketPriceTextBox.Text = concert.TicketPrice.ToString();
            StatusComboBox.SelectedValue = concert.ID_Status == 0 ? (object)null : concert.ID_Status;
            ArtistComboBox.SelectedValue = concert.ID_Artist == 0 ? (object)null : concert.ID_Artist;
            VenueComboBox.SelectedValue = concert.ID_Venue == 0 ? (object)null : concert.ID_Venue;
            ClientComboBox.SelectedValue = concert.ID_Client == 0 ? (object)null : concert.ID_Client;
            EmployeeComboBox.SelectedValue = concert.ID_Employee == 0 ? (object)null : concert.ID_Employee;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (StatusComboBox.SelectedValue == null || ArtistComboBox.SelectedValue == null ||
                    VenueComboBox.SelectedValue == null || ClientComboBox.SelectedValue == null ||
                    EmployeeComboBox.SelectedValue == null)
                {
                    MessageBox.Show("Выберите статус, артиста, площадку, клиента и сотрудника.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                concert.Title = TitleTextBox.Text.Trim();
                concert.EventDate = DateTime.Parse(EventDateTextBox.Text.Trim());
                concert.TicketPrice = decimal.Parse(TicketPriceTextBox.Text.Trim());
                concert.ID_Status = Convert.ToInt32(StatusComboBox.SelectedValue);
                concert.ID_Artist = Convert.ToInt32(ArtistComboBox.SelectedValue);
                concert.ID_Venue = Convert.ToInt32(VenueComboBox.SelectedValue);
                concert.ID_Client = Convert.ToInt32(ClientComboBox.SelectedValue);
                concert.ID_Employee = Convert.ToInt32(EmployeeComboBox.SelectedValue);
                DialogResult = true;
            }
            catch
            {
                MessageBox.Show("Проверьте название, дату и цену билета.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
