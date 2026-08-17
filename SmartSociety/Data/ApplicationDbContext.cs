using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Models;

namespace SmartSociety.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Flat> Flats { get; set; }
        public DbSet<Resident> Residents { get; set; }
        public DbSet<Visitor> Visitors { get; set; }
        public DbSet<GateLog> GateLogs { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<MaintenanceBill> MaintenanceBills { get; set; }
        public DbSet<Amenity> Amenities { get; set; }
        public DbSet<AmenityBooking> AmenityBookings { get; set; }
        public DbSet<Notice> Notices { get; set; }
        public DbSet<Poll> Polls { get; set; }
        public DbSet<PollVote> PollVotes { get; set; }
        public DbSet<EmergencyContact> EmergencyContacts { get; set; }
        public DbSet<EmergencyAlert> EmergencyAlerts { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MaintenanceBill>()
    .HasKey(b => b.BillId);

            modelBuilder.Entity<MaintenanceBill>()
                .Property(b => b.AmountDue)
                .HasPrecision(18, 2);

            modelBuilder.Entity<MaintenanceBill>()
                .Property(b => b.WaterCharges)
                .HasPrecision(18, 2);

            modelBuilder.Entity<MaintenanceBill>()
                .Property(b => b.SecurityCharges)
                .HasPrecision(18, 2);

            modelBuilder.Entity<MaintenanceBill>()
                .Property(b => b.RepairCharges)
                .HasPrecision(18, 2);

            modelBuilder.Entity<MaintenanceBill>()
                .HasKey(b => b.BillId);

            modelBuilder.Entity<PollVote>()
                .HasOne(v => v.Poll)
                .WithMany()
                .HasForeignKey(v => v.PollId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PollVote>()
                .HasOne(v => v.Resident)
                .WithMany()
                .HasForeignKey(v => v.ResidentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}