using System.Linq;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public partial class StatusesPage : System.Windows.Controls.Page
    {
        private readonly ReferenceCrudController<Status> controller;

        public StatusesPage()
        {
            InitializeComponent();
            controller = new ReferenceCrudController<Status>(this, StatusesGrid, db => db.Statuses.ToList(), item => new EntityEditor(item));
        }

        private void Add_Click(object sender, System.Windows.RoutedEventArgs e) { controller.Add(); }
        private void Edit_Click(object sender, System.Windows.RoutedEventArgs e) { controller.Edit(); }
        private void Delete_Click(object sender, System.Windows.RoutedEventArgs e) { controller.Delete(); }
    }
}
