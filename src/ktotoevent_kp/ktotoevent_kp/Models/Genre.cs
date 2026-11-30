using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ktotoevent_kp.Models
{
    [Table("Genres")]
    public class Genre
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Genre { get; set; }

        [Required]
        [StringLength(100)]
        public string GenreName { get; set; }

        public virtual ICollection<Artist> Artists { get; set; }
    }
}