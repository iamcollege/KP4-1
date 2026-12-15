using System.Linq;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public class EmployeesPage : CrudPage<Employee>
    {
        public EmployeesPage()
            : base("Сотрудники", db => db.Employees.ToList(), item => new EntityEditor(item))
        {
        }
    }
}
