using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ktotoevent_kp.Models
{
    [Table("Venues")]
    public class Venue
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Venue { get; set; }

        [Required]
        [StringLength(150)]
        public string VenueName { get; set; }

        [Required]
        [StringLength(250)]
        public string Address { get; set; }

        public int Capacity { get; set; }

        public decimal RentalCost { get; set; }

        public virtual ICollection<Concert> Concerts { get; set; }
    }
}