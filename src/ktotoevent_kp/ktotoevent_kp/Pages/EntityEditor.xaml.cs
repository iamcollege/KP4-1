using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public partial class EntityEditor : Window
    {
        private readonly object item;

        public EntityEditor(object item)
        {
            InitializeComponent();
            this.item = item;
            ConfigureFields();
            LoadValues();
        }

        private void ConfigureFields()
        {
            var artist = item is Artist;
            var venue = item is Venue;
            var client = item is Client;
            var genre = item is Genre;
            var status = item is Status;
            var employee = item is Employee;

            SetVisible(StageNameLabel, StageNameTextBox, artist);
            SetVisible(GenreLabel, GenreComboBox, artist);
            SetVisible(FeeLabel, FeeTextBox, artist);
            SetVisible(PhoneLabel, PhoneTextBox, artist || client);
            SetVisible(VenueNameLabel, VenueNameTextBox, venue);
            SetVisible(AddressLabel, AddressTextBox, venue);
            SetVisible(CapacityLabel, CapacityTextBox, venue);
            SetVisible(RentalCostLabel, RentalCostTextBox, venue);
            SetVisible(ClientNameLabel, ClientNameTextBox, client);
            SetVisible(EmailLabel, EmailTextBox, client || employee);
            SetVisible(GenreNameLabel, GenreNameTextBox, genre);
            SetVisible(StatusNameLabel, StatusNameTextBox, status);
            SetVisible(FullNameLabel, FullNameTextBox, employee);
            SetVisible(PositionLabel, PositionTextBox, employee);
            SetVisible(LoginLabel, LoginTextBox, employee);
            SetVisible(PasswordLabel, PasswordBox, employee);
            SetVisible(RoleLabel, RoleTextBox, employee);

            if (artist)
            {
                using (var db = new KtotoContext())
                    GenreComboBox.ItemsSource = db.Genres.OrderBy(x => x.GenreName).ToList();
            }
        }

        private static void SetVisible(UIElement label, UIElement control, bool visible)
        {
            var value = visible ? Visibility.Visible : Visibility.Collapsed;
            label.Visibility = value;
            control.Visibility = value;
        }

        private void LoadValues()
        {
            var artist = item as Artist;
            if (artist != null)
            {
                StageNameTextBox.Text = artist.StageName ?? "";
                GenreComboBox.SelectedValue = artist.ID_Genre;
                FeeTextBox.Text = artist.Fee.ToString();
                PhoneTextBox.Text = artist.Phone ?? "";
                return;
            }

            var venue = item as Venue;
            if (venue != null)
            {
                VenueNameTextBox.Text = venue.VenueName ?? "";
                AddressTextBox.Text = venue.Address ?? "";
                CapacityTextBox.Text = venue.Capacity.ToString();
                RentalCostTextBox.Text = venue.RentalCost.ToString();
                return;
            }

            var client = item as Client;
            if (client != null)
            {
                ClientNameTextBox.Text = client.ClientName ?? "";
                PhoneTextBox.Text = client.Phone ?? "";
                EmailTextBox.Text = client.Email ?? "";
                return;
            }

            var genre = item as Genre;
            if (genre != null)
            {
                GenreNameTextBox.Text = genre.GenreName ?? "";
                return;
            }

            var status = item as Status;
            if (status != null)
            {
                StatusNameTextBox.Text = status.StatusName ?? "";
                return;
            }

            var employee = item as Employee;
            if (employee != null)
            {
                FullNameTextBox.Text = employee.FullName ?? "";
                EmailTextBox.Text = employee.Email ?? "";
                PositionTextBox.Text = employee.Position ?? "";
                LoginTextBox.Text = employee.Login ?? "";
                PasswordBox.Password = employee.Password ?? "";
                RoleTextBox.Text = employee.Role ?? "";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var artist = item as Artist;
                if (artist != null)
                {
                    artist.StageName = StageNameTextBox.Text.Trim();
                    artist.ID_Genre = Convert.ToInt32(GenreComboBox.SelectedValue);
                    artist.Fee = decimal.Parse(FeeTextBox.Text.Trim());
                    artist.Phone = PhoneTextBox.Text.Trim();
                }

                var venue = item as Venue;
                if (venue != null)
                {
                    venue.VenueName = VenueNameTextBox.Text.Trim();
                    venue.Address = AddressTextBox.Text.Trim();
                    venue.Capacity = int.Parse(CapacityTextBox.Text.Trim());
                    venue.RentalCost = decimal.Parse(RentalCostTextBox.Text.Trim());
                }

                var client = item as Client;
                if (client != null)
                {
                    client.ClientName = ClientNameTextBox.Text.Trim();
                    client.Phone = PhoneTextBox.Text.Trim();
                    client.Email = EmailTextBox.Text.Trim();
                }

                var genre = item as Genre;
                if (genre != null) genre.GenreName = GenreNameTextBox.Text.Trim();

                var status = item as Status;
                if (status != null) status.StatusName = StatusNameTextBox.Text.Trim();

                var employee = item as Employee;
                if (employee != null)
                {
                    employee.FullName = FullNameTextBox.Text.Trim();
                    employee.Email = EmailTextBox.Text.Trim();
                    employee.Position = PositionTextBox.Text.Trim();
                    employee.Login = LoginTextBox.Text.Trim();
                    employee.Password = PasswordBox.Password;
                    employee.Role = RoleTextBox.Text.Trim();
                }

                DialogResult = true;
            }
            catch
            {
                MessageBox.Show("Проверьте значения полей.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

    public class ArtistEditor : EntityEditor
    {
        public ArtistEditor(object item) : base(item) { }
    }
}
