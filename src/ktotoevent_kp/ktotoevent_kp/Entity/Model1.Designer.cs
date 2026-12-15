using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace ktotoevent_kp.Entity
{
    [Table("Genres")]
    public class Genre
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Genre { get; set; }
        [Required, StringLength(100)]
        public string GenreName { get; set; }
        public virtual ICollection<Artist> Artists { get; set; }
    }

    [Table("Statuses")]
    public class Status
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Status { get; set; }
        [Required, StringLength(50)]
        public string StatusName { get; set; }
        public virtual ICollection<Concert> Concerts { get; set; }
    }

    [Table("Venues")]
    public class Venue
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Venue { get; set; }
        [Required, StringLength(150)]
        public string VenueName { get; set; }
        [Required, StringLength(250)]
        public string Address { get; set; }
        public int Capacity { get; set; }
        public decimal RentalCost { get; set; }
        public byte[] Photo { get; set; }
        public virtual ICollection<Concert> Concerts { get; set; }
    }

    [Table("Clients")]
    public class Client
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Client { get; set; }
        [Required, StringLength(150)]
        public string ClientName { get; set; }
        [Required, StringLength(20)]
        public string Phone { get; set; }
        [Required, StringLength(100)]
        public string Email { get; set; }
        public virtual ICollection<Concert> Concerts { get; set; }
    }

    [Table("Employees")]
    public class Employee
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Employee { get; set; }
        [Required, StringLength(150)]
        public string FullName { get; set; }
        [StringLength(100)]
        public string Email { get; set; }
        [NotMapped]
        public string FIO { get { return FullName; } set { FullName = value; } }
        [Required, StringLength(100)]
        public string Position { get; set; }
        [Required, StringLength(50)]
        public string Login { get; set; }
        [Required, StringLength(100)]
        public string Password { get; set; }
        [Required, StringLength(30)]
        public string Role { get; set; }
        public virtual ICollection<Concert> Concerts { get; set; }
    }

    [Table("Artists")]
    public class Artist
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Artist { get; set; }
        [Required, StringLength(150)]
        public string StageName { get; set; }
        public int ID_Genre { get; set; }
        [NotMapped]
        public string GenreDisplay { get { return Genre == null ? "" : Genre.GenreName; } }
        public decimal Fee { get; set; }
        [Required, StringLength(20)]
        public string Phone { get; set; }
        public virtual Genre Genre { get; set; }
        public virtual ICollection<Concert> Concerts { get; set; }
    }

    [Table("Concerts")]
    public class Concert
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Concert { get; set; }
        [Required, StringLength(200)]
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

    public class KtotoContext : DbContext
    {
        public KtotoContext() : base("name=KtotoEventConnection") { }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<Venue> Venues { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Concert> Concerts { get; set; }

        static KtotoContext() { Database.SetInitializer<KtotoContext>(null); }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("dbo");
            modelBuilder.Entity<Artist>().HasRequired(a => a.Genre).WithMany(g => g.Artists).HasForeignKey(a => a.ID_Genre);
            modelBuilder.Entity<Concert>().HasRequired(c => c.Status).WithMany(s => s.Concerts).HasForeignKey(c => c.ID_Status);
            modelBuilder.Entity<Concert>().HasRequired(c => c.Artist).WithMany(a => a.Concerts).HasForeignKey(c => c.ID_Artist);
            modelBuilder.Entity<Concert>().HasRequired(c => c.Venue).WithMany(v => v.Concerts).HasForeignKey(c => c.ID_Venue);
            modelBuilder.Entity<Concert>().HasRequired(c => c.Client).WithMany(c => c.Concerts).HasForeignKey(c => c.ID_Client);
            modelBuilder.Entity<Concert>().HasRequired(c => c.Employee).WithMany(e => e.Concerts).HasForeignKey(c => c.ID_Employee);
            modelBuilder.Entity<Artist>().Property(a => a.Fee).HasPrecision(18, 2);
            modelBuilder.Entity<Venue>().Property(v => v.RentalCost).HasPrecision(18, 2);
            modelBuilder.Entity<Concert>().Property(c => c.TicketPrice).HasPrecision(18, 2);
            base.OnModelCreating(modelBuilder);
        }
    }
}
