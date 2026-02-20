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
                .HasOne(cr => cr.Pet)
                .WithMany(p => p.CareReminders)
                .HasForeignKey(cr => cr.PetId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<HealthRecord>()
                .HasOne(hr => hr.Pet)
                .WithMany(p => p.HealthRecords)
                .HasForeignKey(hr => hr.PetId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
