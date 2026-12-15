using System.Linq;
using ktotoevent_kp.Models;

namespace ktotoevent_kp.Pages
{
    public class ClientsPage : CrudPage<Client>
    {
        public ClientsPage()
            : base("Клиенты", db => db.Clients.ToList(), item => new EntityEditor(item))
        {
        }
    }
}
