using System.Linq;
using ktotoevent_kp.Models;

namespace ktotoevent_kp.Pages
{
    public class GenresPage : CrudPage<Genre>
    {
        public GenresPage()
            : base("Жанры", db => db.Genres.ToList(), item => new EntityEditor(item))
        {
        }
    }
}
