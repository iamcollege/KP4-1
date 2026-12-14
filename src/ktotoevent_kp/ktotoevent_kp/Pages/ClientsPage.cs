using System.Linq;

namespace ktotoevent_kp.Pages
{
    public class ClientsPage : ReferencePage
    {
        public ClientsPage()
            : base("Клиенты", db => db.Clients.Select(c => new
            {
                c.ID_Client,
                Клиент = c.ClientName,
                Телефон = c.Phone,
                ЭлектроннаяПочта = c.Email
            }).ToList())
        {
        }
    }
}
