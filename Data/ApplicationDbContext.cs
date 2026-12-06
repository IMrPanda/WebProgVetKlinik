using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Veterinarian> Veterinarians => Set<Veterinarian>();
    public DbSet<VetAvailability> VetAvailabilities => Set<VetAvailability>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<VaccineRecord> VaccineRecords => Set<VaccineRecord>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Veteriner <-> Hizmet çoka-çok (Many-to-Many) ilişkisi
        modelBuilder.Entity<Veterinarian>()
            .HasMany(v => v.Services)
            .WithMany(s => s.Veterinarians)
            .UsingEntity(j => j.ToTable("VeterinarianServices"));

        // Klinik -> Hizmet ve Veteriner ilişkileri
        modelBuilder.Entity<Service>()
            .HasOne(s => s.Clinic)
            .WithMany(c => c.Services)
            .HasForeignKey(s => s.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Veterinarian>()
            .HasOne(v => v.Clinic)
            .WithMany(c => c.Veterinarians)
            .HasForeignKey(v => v.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);

        // Veteriner -> Müsaitlik (veteriner silinirse müsaitlikleri de silinir)
        modelBuilder.Entity<VetAvailability>()
            .HasOne(va => va.Veterinarian)
            .WithMany(v => v.Availabilities)
            .HasForeignKey(va => va.VeterinarianId)
            .OnDelete(DeleteBehavior.Cascade);

        // Hayvan -> Aşı Kaydı (hayvan silinirse aşı kayıtları da silinir)
        modelBuilder.Entity<VaccineRecord>()
            .HasOne(vr => vr.Pet)
            .WithMany(p => p.VaccineRecords)
            .HasForeignKey(vr => vr.PetId)
            .OnDelete(DeleteBehavior.Cascade);

        // Hayvan -> Sahip (ApplicationUser) ilişkisi
        modelBuilder.Entity<Pet>()
            .HasOne(p => p.Owner)
            .WithMany(u => u.Pets)
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Veteriner -> Kullanıcı (ApplicationUser) bire-bir opsiyonel ilişkisi
        modelBuilder.Entity<Veterinarian>()
            .HasOne(v => v.User)
            .WithOne(u => u.VeterinarianProfile)
            .HasForeignKey<Veterinarian>(v => v.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        // Randevu ilişkileri (randevu geçmişini korumak için Restrict)
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Pet)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PetId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Veterinarian)
            .WithMany(v => v.Appointments)
            .HasForeignKey(a => a.VeterinarianId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Service)
            .WithMany(s => s.Appointments)
            .HasForeignKey(a => a.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ücret hassasiyeti
        modelBuilder.Entity<Service>()
            .Property(s => s.Price)
            .HasPrecision(10, 2);

        // Sık sorgulanan alanlar için indeksler
        modelBuilder.Entity<Pet>()
            .HasIndex(p => p.OwnerId);

        modelBuilder.Entity<Appointment>()
            .HasIndex(a => new { a.VeterinarianId, a.StartTime });
    }
}
