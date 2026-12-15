using System.Linq;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public partial class GenresPage : System.Windows.Controls.Page
    {
        private readonly ReferenceCrudController<Genre> controller;

        public GenresPage()
        {
            InitializeComponent();
            controller = new ReferenceCrudController<Genre>(this, GenresGrid, db => db.Genres.ToList(), item => new EntityEditor(item));
        }

        private void Add_Click(object sender, System.Windows.RoutedEventArgs e) { controller.Add(); }
        private void Edit_Click(object sender, System.Windows.RoutedEventArgs e) { controller.Edit(); }
        private void Delete_Click(object sender, System.Windows.RoutedEventArgs e) { controller.Delete(); }
    }
}
