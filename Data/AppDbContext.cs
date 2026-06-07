using kol_APBD.Entities;
using Microsoft.EntityFrameworkCore;

namespace kol_APBD.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }

        public DbSet<Concert> Concerts { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Ticket_Concert> Ticket_Concerts { get; set; }
        public DbSet<Purchased_Ticket> Purchased_Tickets { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Concert>().HasOne(c => c.).WithMany(t => t.)

            modelBuilder.Entity<Concert>(e =>
            {
                e.HasKey(c => c.ConcertId);
                e.Property(c => c.Name).IsRequired();
                e.Property(c => c.Date).HasColumnType("date");

                e.ToTable("Concert");
            });

            modelBuilder.Entity<Customer>(e =>
            {
                e.HasKey(c => c.CustomerId);
                e.Property(c => c.FirstName).HasMaxLength(50);
                e.Property(c => c.FirstName).IsRequired();
                e.Property(c => c.LastName).HasMaxLength(100);
                e.Property(c => c.LastName).IsRequired();
                e.Property(c => c.PhoneNumber).HasMaxLength(100);

                e.ToTable("Customer");
            });

            modelBuilder.Entity<Ticket>(e =>
            {
                e.HasKey(t => t.TicketId);
                e.Property(t => t.SerialNumber).IsRequired();
                e.Property(t => t.SerialNumber).HasMaxLength(50);

                e.ToTable("Ticket");
            });

            modelBuilder.Entity<Ticket_Concert>(e =>
            {
                e.HasKey(t => new {t.ConcertId, t.TicketId });
                e.Property(t => t.Price).HasColumnType("decimal(10,2)");

                e.HasOne(t => t.Concert).WithMany(c => c.ticket_Concerts).HasForeignKey(k => k.TicketConcertId);

                e.ToTable("Ticket_Concert");
            });

            modelBuilder.Entity<Purchased_Ticket>(e =>
            {
                e.HasKey(p => new {p.CustomerId, p.TicketConcertId});


            });








            SeedData(modelBuilder);
        }
    }
}
