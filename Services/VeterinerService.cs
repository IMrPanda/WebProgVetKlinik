using Microsoft.EntityFrameworkCore;
using WebProgVetKlinik.Data;
using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Services
{
    public class VeterinerService : IVeterinerService
    {
        private readonly ApplicationDbContext _context;

        public VeterinerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Veteriner>> GetAllAsync(int? clinicId = null)
        {
            var query = _context.Veterinarians
                .Include(v => v.Clinic)
                .Include(v => v.Availabilities)
                .AsQueryable();

            if (clinicId.HasValue)
                query = query.Where(v => v.ClinicId == clinicId.Value);

            return await query
                .OrderBy(v => v.Clinic!.Name)
                .ThenBy(v => v.FullName)
                .ToListAsync();
        }

        public async Task<Veteriner?> GetByIdAsync(int id)
        {
            return await _context.Veterinarians
                .Include(v => v.Clinic)
                .Include(v => v.Availabilities.OrderBy(a => a.DayOfWeek).ThenBy(a => a.StartTime))
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<ServiceCevap> CreateAsync(Veteriner vet)
        {
            var clinicExists = await _context.Clinics.AnyAsync(c => c.Id == vet.ClinicId);
            if (!clinicExists)
                return ServiceCevap.Fail("Seçilen klinik bulunamadı.");

            vet.FullName = vet.FullName.Trim();
            vet.Specialization = vet.Specialization.Trim();

            _context.Veterinarians.Add(vet);
            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }

        public async Task<ServiceCevap> UpdateAsync(Veteriner vet)
        {
            var existing = await _context.Veterinarians.FindAsync(vet.Id);
            if (existing == null)
                return ServiceCevap.Fail("Veteriner hekim bulunamadı.");

            var clinicExists = await _context.Clinics.AnyAsync(c => c.Id == vet.ClinicId);
            if (!clinicExists)
                return ServiceCevap.Fail("Seçilen klinik bulunamadı.");

            existing.FullName = vet.FullName.Trim();
            existing.Specialization = vet.Specialization.Trim();
            existing.Phone = vet.Phone;
            existing.ClinicId = vet.ClinicId;

            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }

        public async Task<ServiceCevap> DeleteAsync(int id)
        {
            var vet = await _context.Veterinarians.FindAsync(id);
            if (vet == null)
                return ServiceCevap.Fail("Veteriner hekim bulunamadı.");

            _context.Veterinarians.Remove(vet);
            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }

        public async Task<ServiceCevap> AddAvailabilityAsync(VeterinerMüsait availability)
        {
            if (availability.EndTime <= availability.StartTime)
                return ServiceCevap.Fail("Bitiş saati, başlangıç saatinden sonra olmalıdır.");

            var vet = await _context.Veterinarians
                .Include(v => v.Clinic)
                .Include(v => v.Availabilities)
                .FirstOrDefaultAsync(v => v.Id == availability.VeterinerId);

            if (vet == null)
                return ServiceCevap.Fail("Veteriner hekim bulunamadı.");

            // Hekimin müsaitliği, çalıştığı kliniğin açılış-kapanış saatleri içinde olmalı uyarısı
            if (vet.Clinic != null &&
                (availability.StartTime < vet.Clinic.OpTime || availability.EndTime > vet.Clinic.EndingTime))
            {
                return ServiceCevap.Fail(
                    $"Müsaitlik saatleri kliniğin çalışma saatleri ({vet.Clinic.OpTime:HH:mm} - {vet.Clinic.EndingTime:HH:mm}) içinde olmalıdır.");
            }

            //  Aynı gün içinde çakışan başka bir saat aralığı olmasın uyarısı
            var hasOverlap = vet.Availabilities.Any(a =>
                a.DayOfWeek == availability.DayOfWeek &&
                availability.StartTime < a.EndTime &&
                availability.EndTime > a.StartTime);

            if (hasOverlap)
                return ServiceCevap.Fail("Bu günde seçilen saatlerle çakışan başka bir müsaitlik kaydı zaten var.");

            _context.VeterinerMüsaitler.Add(availability);
            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }

        public async Task<ServiceCevap> DeleteAvailabilityAsync(int availabilityId)
        {
            var item = await _context.VeterinerMüsaitler.FindAsync(availabilityId);
            if (item == null)
                return ServiceCevap.Fail("Müsaitlik kaydı bulunamadı.");

            _context.VeterinerMüsaitler.Remove(item);
            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }
    }
}
