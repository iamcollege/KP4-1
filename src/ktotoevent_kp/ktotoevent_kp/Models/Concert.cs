using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ktotoevent_kp.Models
{
    [Table("Concerts")]
    public class Concert
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Concert { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public DateTime EventDate { get; set; }

        public decimal TicketPrice { get; set; }

        public int ID_Status { get; set; }
        public int ID_Artist { get; set; }
        public int ID_Venue { get; set; }
        public int ID_Client { get; set; }
        public int ID_Employee { get; set; }

        public virtual Status Status { get; set; }
        public virtual Artist Artist { get; set; }
        public virtual Venue Venue { get; set; }
        public virtual Client Client { get; set; }
        public virtual Employee Employee { get; set; }
    }
}