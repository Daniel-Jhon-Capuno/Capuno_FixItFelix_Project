using System.Linq;
using Capuno_FixItFelix_Project.Model.Users;
using Microsoft.EntityFrameworkCore;

namespace Capuno_FixItFelix_Project.Models
{
    public class FixitFelixDbContext : DbContext
    {
        // Only one DbSet for the base type is required - Admins, StaffAgents,
        // and Customers all live in the same "Users" table underneath.
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Reply> Replies { get; set; }
        public DbSet<Attachment> Attachments { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // TODO: replace with your actual server name / instance.
            optionsBuilder.UseSqlServer(
                @"Server=.\SQLEXPRESS;Database=FixitFelixDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                         .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // Table-Per-Hierarchy mapping: one "Users" table, with a "UserType"
            // discriminator column that tells EF Core (and you, if you look at
            // the raw table) whether a row is an Admin, StaffAgent, or Customer.
            modelBuilder.Entity<User>()
                .HasDiscriminator<string>("UserType")
                .HasValue<Admin>("Admin")
                .HasValue<StaffAgent>("StaffAgent")
                .HasValue<Customer>("Customer");

            modelBuilder.Entity<Ticket>()
                .HasIndex(t => t.TicketNumber)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
