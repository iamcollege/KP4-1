using System.Linq;
using ktotoevent_kp.Models;

namespace ktotoevent_kp.Pages
{
    public class ArtistsPage : CrudPage<Artist>
    {
        public ArtistsPage() : base("Артисты", db => db.Artists.Include("Genre").ToList(), item => new ArtistEditor(item)) { }
    }
}
