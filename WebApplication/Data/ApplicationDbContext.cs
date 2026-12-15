using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication.Models;

namespace WebApplication.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<ServiceItem> ServiceItems { get; set; }
        public DbSet<Veterinarian> Veterinarians { get; set; }
        public DbSet<VeterinarianSchedule> VeterinarianSchedules { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<VaccinationRecord> VaccinationRecords { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Veterinarian>()
                .HasOne(v => v.User)
                .WithOne(u => u.VeterinarianProfile)
                .HasForeignKey<Veterinarian>(v => v.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // SQL Server multiple cascade paths döngüsünü önlemek için ara tablo kuralı
            builder.Entity<Veterinarian>()
                .HasMany(v => v.Services)
                .WithMany(s => s.Veterinarians)
                .UsingEntity<Dictionary<string, object>>(
                    "ServiceItemVeterinarian",
                    j => j.HasOne<ServiceItem>().WithMany().HasForeignKey("ServicesId").OnDelete(DeleteBehavior.NoAction),
                    j => j.HasOne<Veterinarian>().WithMany().HasForeignKey("VeterinariansId").OnDelete(DeleteBehavior.Cascade)
                );

            builder.Entity<Appointment>()
                .HasOne(a => a.Veterinarian)
                .WithMany(v => v.Appointments)
                .HasForeignKey(a => a.VeterinarianId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Appointment>()
                .HasOne(a => a.ServiceItem)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.ServiceItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Appointment>()
                .HasOne(a => a.Pet)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}