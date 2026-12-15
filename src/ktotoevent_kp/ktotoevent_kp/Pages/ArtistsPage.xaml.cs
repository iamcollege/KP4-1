using System.Linq;
using System.Data.Entity;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public partial class ArtistsPage : System.Windows.Controls.Page
    {
        private readonly ReferenceCrudController<Artist> controller;

        public ArtistsPage()
        {
            InitializeComponent();
            controller = new ReferenceCrudController<Artist>(this, ArtistsGrid, db => db.Artists.Include("Genre").ToList(), item => new ArtistEditor(item));
        }

        private void Add_Click(object sender, System.Windows.RoutedEventArgs e) { controller.Add(); }
        private void Edit_Click(object sender, System.Windows.RoutedEventArgs e) { controller.Edit(); }
        private void Delete_Click(object sender, System.Windows.RoutedEventArgs e) { controller.Delete(); }
    }
}
