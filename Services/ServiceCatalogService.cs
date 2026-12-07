using Microsoft.EntityFrameworkCore;
using WebProgVetKlinik.Data;
using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Services;

public class ServiceCatalogService : IServiceCatalogService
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
        {
            query = query.Where(s => s.ClinicId == clinicId.Value);
        }

        return await query
            .OrderBy(s => s.Clinic!.Name)
            .ThenBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<Service?> GetByIdAsync(int id)
    {
        return await _context.Services
            .Include(s => s.Clinic)
            .Include(s => s.Veterinarians)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<ServiceResult> CreateAsync(Service service)
    {
        var clinicExists = await _context.Clinics.AnyAsync(c => c.Id == service.ClinicId);
        if (!clinicExists)
        {
            return ServiceResult.Fail("Seçilen klinik bulunamadı.");
        }

        var normalizedName = service.Name.Trim().ToLower();
        var duplicateExists = await _context.Services.AnyAsync(s =>
            s.ClinicId == service.ClinicId &&
            s.Name.ToLower() == normalizedName);

        if (duplicateExists)
        {
            return ServiceResult.Fail("Bu klinikte aynı isimde bir hizmet zaten mevcut.");
        }

        service.Name = service.Name.Trim();
        _context.Services.Add(service);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateAsync(Service service)
    {
        var existing = await _context.Services.FindAsync(service.Id);
        if (existing is null)
        {
            return ServiceResult.Fail("Güncellenecek hizmet bulunamadı.");
        }

        var clinicExists = await _context.Clinics.AnyAsync(c => c.Id == service.ClinicId);
        if (!clinicExists)
        {
            return ServiceResult.Fail("Seçilen klinik bulunamadı.");
        }

        var normalizedName = service.Name.Trim().ToLower();
        var duplicateExists = await _context.Services.AnyAsync(s =>
            s.Id != service.Id &&
            s.ClinicId == service.ClinicId &&
            s.Name.ToLower() == normalizedName);

        if (duplicateExists)
        {
            return ServiceResult.Fail("Bu klinikte aynı isimde başka bir hizmet zaten mevcut.");
        }

        existing.Name = service.Name.Trim();
        existing.Description = service.Description;
        existing.DurationMinutes = service.DurationMinutes;
        existing.Price = service.Price;
        existing.ClinicId = service.ClinicId;

        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var service = await _context.Services
            .Include(s => s.Appointments)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (service is null)
        {
            return ServiceResult.Fail("Silinecek hizmet bulunamadı.");
        }

        if (service.Appointments.Any())
        {
            return ServiceResult.Fail("Bu hizmete bağlı randevu kayıtları bulunduğu için silinemez.");
        }

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
