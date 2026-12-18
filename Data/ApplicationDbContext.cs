using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Clinic> Clinics => Set<Clinic>();
        public DbSet<Service> Services => Set<Service>();

        public DbSet<Veteriner> Veterinarians => Set<Veteriner>();
        public DbSet<VeterinerMüsait> VeterinerMüsaitler => Set<VeterinerMüsait>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
            modelBuilder.Entity<Service>()
                .HasOne(s => s.Clinic)
                .WithMany(c => c.Services)
                .HasForeignKey(s => s.ClinicId)
                .OnDelete(DeleteBehavior.Restrict); // bir kliniğe bağlı hizmetler varken klinik silinmesin

            modelBuilder.Entity<Veteriner>()
                .HasOne(v => v.Clinic)
                .WithMany(c => c.Veteriners)
                .HasForeignKey(v => v.ClinicId)
                .OnDelete(DeleteBehavior.Restrict); // bir kliniğe bağlı veterinerler varken klinik silinmesin

            modelBuilder.Entity<VeterinerMüsait>()
                .HasOne(va => va.Veteriner)
                .WithMany(v => v.Availabilities)
                .HasForeignKey(va => va.VeterinerId)
                .OnDelete(DeleteBehavior.Cascade); // bir veteriner silindiğinde onun müsaitlik kayıtları da silinsin

        }
    }
}
