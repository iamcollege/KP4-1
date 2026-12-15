using System.Linq;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public class VenuesPage : CrudPage<Venue>
    {
        public VenuesPage()
            : base("Площадки", db => db.Venues.ToList(), item => new EntityEditor(item))
        {
        }
    }
}
