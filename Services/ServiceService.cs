using Microsoft.EntityFrameworkCore;
using WebProgVetKlinik.Data;
using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Services
{
    public class ServiceCatalogService : IServiceService
    {
        private readonly ApplicationDbContext _context;

        public ServiceCatalogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Service>> GetAllAsync(int? clinicId = null)
        {
            var query = _context.Services
                .Include(s => s.Clinic)
                .AsQueryable();

            if (clinicId.HasValue)
                query = query.Where(s => s.ClinicId == clinicId.Value);

            return await query
                .OrderBy(s => s.Clinic!.Name)
                .ThenBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Service?> GetByIdAsync(int id)
        {
            return await _context.Services
                .Include(s => s.Clinic)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<ServiceCevap> CreateAsync(Service service)
        {
            var clinicExists = await _context.Clinics.AnyAsync(c => c.Id == service.ClinicId);
            if (!clinicExists)
                return ServiceCevap.Fail("Seçilen klinik bulunamadı.");

            var duplicate = await _context.Services.AnyAsync(s =>
                s.ClinicId == service.ClinicId &&
                s.Name.ToLower() == service.Name.Trim().ToLower());

            if (duplicate)
                return ServiceCevap.Fail("Bu klinikte aynı isimde bir hizmet zaten mevcut.");

            service.Name = service.Name.Trim();
            _context.Services.Add(service);
            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }

        public async Task<ServiceCevap> UpdateAsync(Service service)
        {
            var existing = await _context.Services.FindAsync(service.Id);
            if (existing == null)
                return ServiceCevap.Fail("Hizmet bulunamadı.");

            var clinicExists = await _context.Clinics.AnyAsync(c => c.Id == service.ClinicId);
            if (!clinicExists)
                return ServiceCevap.Fail("Seçilen klinik bulunamadı.");


            var duplicate = await _context.Services.AnyAsync(s =>
                s.Id != service.Id &&
                s.ClinicId == service.ClinicId &&
                s.Name.ToLower() == service.Name.Trim().ToLower());

            if (duplicate)
                return ServiceCevap.Fail("Bu klinikte aynı isimde başka bir hizmet zaten mevcut.");

            existing.Name = service.Name.Trim();
            existing.Description = service.Description;
            existing.DurationMinutes = service.DurationMinutes;
            existing.Price = service.Price;
            existing.ClinicId = service.ClinicId;

            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }

        public async Task<ServiceCevap> DeleteAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
                return ServiceCevap.Fail("Hizmet bulunamadı.");

            var hasAppointments = await _context.Randevular.AnyAsync(r => r.ServiceId == id);
            if (hasAppointments)
                return ServiceCevap.Fail("Bu hizmete bağlı randevular bulunduğu için silinemez.");

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }

    }
}
