using System.Linq;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public partial class EmployeesPage : System.Windows.Controls.Page
    {
        private readonly ReferenceCrudController<Employee> controller;

        public EmployeesPage()
        {
            InitializeComponent();
            controller = new ReferenceCrudController<Employee>(this, EmployeesGrid, db => db.Employees.ToList(), item => new EntityEditor(item));
        }

        private void Add_Click(object sender, System.Windows.RoutedEventArgs e) { controller.Add(); }
        private void Edit_Click(object sender, System.Windows.RoutedEventArgs e) { controller.Edit(); }
        private void Delete_Click(object sender, System.Windows.RoutedEventArgs e) { controller.Delete(); }
    }
}
