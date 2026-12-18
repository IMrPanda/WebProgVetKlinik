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

        public DbSet<Veteriner> Veterinerler => Set<Veteriner>();
        public DbSet<VeterinerMüsait> VeterinerMüsaitler => Set<VeterinerMüsait>();

        public DbSet<Hayvan> Hayvanlar => Set<Hayvan>();
        public DbSet<Randevu> Randevular  => Set<Randevu>();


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

            modelBuilder.Entity<Randevu>()
                .HasOne(a => a.Hayvan)
                .WithMany()
                .HasForeignKey(a => a.HayvanId)
                .OnDelete(DeleteBehavior.Restrict); // bir hayvana bağlı randevular varken hayvan silinmesin

            modelBuilder.Entity<Randevu>()
                .HasOne(a => a.Clinic)
                .WithMany()
                .HasForeignKey(a => a.ClinicId)
                .OnDelete(DeleteBehavior.Restrict); // bir kliniğe bağlı randevular varken klinik silinmesin

            modelBuilder.Entity<Randevu>()
                .HasOne(a => a.Service)
                .WithMany()
                .HasForeignKey(a => a.ServiceId)
                .OnDelete(DeleteBehavior.Restrict); // bir hizmete bağlı randevular varken hizmet silinmesin

            modelBuilder.Entity<Randevu>()
                .HasOne(a => a.Veteriner)
                .WithMany()
                .HasForeignKey(a => a.VeterinerId)
                .OnDelete(DeleteBehavior.Restrict); // bir veteriner randevular varken veteriner silinmesin

        }
    }
}
