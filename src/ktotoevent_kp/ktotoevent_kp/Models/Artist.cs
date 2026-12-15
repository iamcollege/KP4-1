using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ktotoevent_kp.Models
{
    [Table("Artists")]
    public class Artist
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Artist { get; set; }

        [Required]
        [StringLength(150)]
        public string StageName { get; set; }

        public int ID_Genre { get; set; }

        [NotMapped]
        public string GenreDisplay
        {
            get { return Genre == null ? "" : Genre.GenreName; }
        }

        public decimal Fee { get; set; }

        [Required]
        [StringLength(20)]
        public string Phone { get; set; }

        public virtual Genre Genre { get; set; }

        public virtual ICollection<Concert> Concerts { get; set; }
    }
}