using System.Linq;

namespace ktotoevent_kp.Pages
{
    public class GenresPage : ReferencePage
    {
        public GenresPage()
            : base("Жанры", db => db.Genres.Select(g => new
            {
                g.ID_Genre,
                Жанр = g.GenreName
            }).ToList())
        {
        }
    }
}
