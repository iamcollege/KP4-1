using System.Linq;

namespace ktotoevent_kp.Pages
{
    public class VenuesPage : ReferencePage
    {
        public VenuesPage()
            : base("Площадки", db => db.Venues.Select(v => new
            {
                v.ID_Venue,
                Площадка = v.VenueName,
                Адрес = v.Address,
                Вместимость = v.Capacity,
                СтоимостьАренды = v.RentalCost
            }).ToList())
        {
        }
    }
}
