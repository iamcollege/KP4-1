using System.Linq;

namespace ktotoevent_kp.Pages
{
    public class StatusesPage : ReferencePage
    {
        public StatusesPage()
            : base("Статусы", db => db.Statuses.Select(s => new
            {
                s.ID_Status,
                Статус = s.StatusName
            }).ToList())
        {
        }
    }
}
