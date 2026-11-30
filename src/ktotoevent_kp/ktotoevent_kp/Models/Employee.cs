using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ktotoevent_kp.Models
{
    [Table("Employees")]
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Employee { get; set; }

        [Required]
        [StringLength(150)]
        public string FullName { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string FIO
        {
            get { return FullName; }
            set { FullName = value; }
        }

        [Required]
        [StringLength(100)]
        public string Position { get; set; }

        [Required]
        [StringLength(50)]
        public string Login { get; set; }

        [Required]
        [StringLength(100)]
        public string Password { get; set; }

        [Required]
        [StringLength(30)]
        public string Role { get; set; }

        public virtual ICollection<Concert> Concerts { get; set; }
    }
}