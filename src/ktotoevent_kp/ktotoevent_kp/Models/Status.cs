using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ktotoevent_kp.Models
{
    [Table("Statuses")]
    public class Status
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Status { get; set; }

        [Required]
        [StringLength(50)]
        public string StatusName { get; set; }

        public virtual ICollection<Concert> Concerts { get; set; }
    }
}