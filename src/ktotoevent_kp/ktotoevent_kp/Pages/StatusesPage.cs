using System.Linq;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public class StatusesPage : CrudPage<Status>
    {
        public StatusesPage()
            : base("Статусы", db => db.Statuses.ToList(), item => new EntityEditor(item))
        {
        }
    }
}
