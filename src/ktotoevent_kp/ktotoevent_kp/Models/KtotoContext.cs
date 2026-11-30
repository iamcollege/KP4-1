using System.Data.Entity;

namespace ktotoevent_kp.Models
{
    public class KtotoContext : DbContext
    {
        public KtotoContext()
            : base("name=KtotoEventConnection")
        {
        }

        public DbSet<Genre> Genres { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<Venue> Venues { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Concert> Concerts { get; set; }

        static KtotoContext()
        {
            Database.SetInitializer<KtotoContext>(null);
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("dbo");

            modelBuilder.Entity<Genre>().ToTable("Genres").HasKey(g => g.ID_Genre);
            modelBuilder.Entity<Status>().ToTable("Statuses").HasKey(s => s.ID_Status);
            modelBuilder.Entity<Venue>().ToTable("Venues").HasKey(v => v.ID_Venue);
            modelBuilder.Entity<Client>().ToTable("Clients").HasKey(c => c.ID_Client);
            modelBuilder.Entity<Employee>().ToTable("Employees").HasKey(e => e.ID_Employee);
            modelBuilder.Entity<Artist>().ToTable("Artists").HasKey(a => a.ID_Artist);
            modelBuilder.Entity<Concert>().ToTable("Concerts").HasKey(c => c.ID_Concert);

            modelBuilder.Entity<Artist>()
                .HasRequired(a => a.Genre)
                .WithMany(g => g.Artists)
                .HasForeignKey(a => a.ID_Genre);

            modelBuilder.Entity<Concert>()
                .HasRequired(c => c.Status)
                .WithMany(s => s.Concerts)
                .HasForeignKey(c => c.ID_Status);

            modelBuilder.Entity<Concert>()
                .HasRequired(c => c.Artist)
                .WithMany(a => a.Concerts)
                .HasForeignKey(c => c.ID_Artist);

            modelBuilder.Entity<Concert>()
                .HasRequired(c => c.Venue)
                .WithMany(v => v.Concerts)
                .HasForeignKey(c => c.ID_Venue);

            modelBuilder.Entity<Concert>()
                .HasRequired(c => c.Client)
                .WithMany(cl => cl.Concerts)
                .HasForeignKey(c => c.ID_Client);

            modelBuilder.Entity<Concert>()
                .HasRequired(c => c.Employee)
                .WithMany(e => e.Concerts)
                .HasForeignKey(c => c.ID_Employee);

            modelBuilder.Entity<Venue>().Property(v => v.RentalCost).HasPrecision(18, 2);
            modelBuilder.Entity<Artist>().Property(a => a.Fee).HasPrecision(18, 2);
            modelBuilder.Entity<Concert>().Property(c => c.TicketPrice).HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}