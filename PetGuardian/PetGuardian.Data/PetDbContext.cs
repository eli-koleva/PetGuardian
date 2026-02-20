using Microsoft.EntityFrameworkCore;
using PetGuardian.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace PetGuardian.Data
{
    public class PetDbContext : IdentityDbContext<PUser>
    {
        public PetDbContext(DbContextOptions<PetDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pet> Pets { get; set; }
        public DbSet<CareReminder> CareReminders { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CareReminder>()
                .HasOne<Pet>()
                .WithMany(p => p.CareReminders)
                .HasForeignKey(cr => cr.PetId);

            modelBuilder.Entity<HealthRecord>()
                .HasOne<Pet>()
                .WithMany(p => p.HealthRecords)
                .HasForeignKey(hr => hr.PetId);
        }
    }
}
