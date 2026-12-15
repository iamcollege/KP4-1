using System.Linq;
using System.Data.Entity;
using ktotoevent_kp.Entity;

namespace ktotoevent_kp.Pages
{
    public class ArtistsPage : CrudPage<Artist>
    {
        public ArtistsPage() : base("Артисты", db => db.Artists.Include("Genre").ToList(), item => new ArtistEditor(item)) { }
    }
}
