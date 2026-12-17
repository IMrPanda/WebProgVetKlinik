using Microsoft.EntityFrameworkCore;
using WebProgVetKlinik.Data;
using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Services
{
    public class ClinicService : IClinicService
    {
        private readonly ApplicationDbContext _context;

        public ClinicService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Clinic>> GetAllAsync() // kliniklerin listesi
        {
            return await _context.Clinics
                .Include(c => c.Services)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Clinic?> GetByIdAsync(int id) 
        {
            return await _context.Clinics
                .Include(c => c.Services)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<ServiceCevap> CreateAsync(Clinic clinic)
        {
            if (clinic.EndingTime <= clinic.OpTime)
                return ServiceCevap.Fail("Kapanış saati, açılış saatinden sonra olmalıdır.");

            var duplicate = await _context.Clinics.AnyAsync(c => c.Name.ToLower() == clinic.Name.Trim().ToLower());
            if (duplicate)
                return ServiceCevap.Fail("Bu isimde bir klinik zaten mevcut.");

            clinic.Name = clinic.Name.Trim();


            _context.Clinics.Add(clinic);
            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }

        public async Task<ServiceCevap> UpdateAsync(Clinic clinic)
        {
            if (clinic.EndingTime <= clinic.OpTime)
                return ServiceCevap.Fail("Kapanış saati, açılış saatinden sonra olmalıdır.");

            var existing = await _context.Clinics.FindAsync(clinic.Id);
            if (existing == null)
                return ServiceCevap.Fail("Klinik bulunamadı.");

            var duplicate = await _context.Clinics.AnyAsync(c => c.Id != clinic.Id && c.Name.ToLower() == clinic.Name.Trim().ToLower());
            if (duplicate)
                return ServiceCevap.Fail("Bu isimde başka bir klinik zaten mevcut.");


            existing.Name = clinic.Name;
            existing.Adres = clinic.Adres;
            existing.TelNo = clinic.TelNo;
            existing.OpTime = clinic.OpTime;
            existing.EndingTime = clinic.EndingTime;

            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }

        public async Task<ServiceCevap> DeleteAsync(int id)
        {
            var clinic = await _context.Clinics
                .Include(c => c.Services)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (clinic == null)
                return ServiceCevap.Fail("Klinik bulunamadı.");

            if (clinic.Services.Any())
                return ServiceCevap.Fail("Bu kliniğe bağlı hizmetler bulunduğu için silinemez. Önce hizmetleri silin.");

            _context.Clinics.Remove(clinic);
            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }
    }
}
