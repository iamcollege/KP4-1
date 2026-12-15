using System.Linq;
using System.Windows;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public partial class VenuesPage : System.Windows.Controls.Page
    {
        public VenuesPage()
        {
            InitializeComponent();
            Reload();
        }

        private void Reload()
        {
            using (var db = new KtotoContext())
                VenuesGrid.ItemsSource = db.Venues.ToList();
        }

        private Venue SelectedVenue { get { return VenuesGrid.SelectedItem as Venue; } }

        private void Add_Click(object sender, RoutedEventArgs e) { SaveVenue(new Venue()); }
        private void Edit_Click(object sender, RoutedEventArgs e) { if (SelectedVenue != null) SaveVenue(SelectedVenue); }

        private void SaveVenue(Venue venue)
        {
            var editor = new EntityEditor(venue) { Owner = Window.GetWindow(this) };
            if (editor.ShowDialog() != true) return;
            using (var db = new KtotoContext())
            {
                if (venue.ID_Venue == 0) db.Venues.Add(venue);
                else db.Entry(venue).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }
            Reload();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var venue = SelectedVenue;
            if (venue == null || MessageBox.Show("Удалить площадку?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            using (var db = new KtotoContext())
            {
                db.Entry(venue).State = System.Data.Entity.EntityState.Deleted;
                db.SaveChanges();
            }
            Reload();
        }

        private void View_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedVenue == null) return;
            var card = new VenueCardWindow(SelectedVenue) { Owner = Window.GetWindow(this) };
            card.ShowDialog();
        }
    }
}
