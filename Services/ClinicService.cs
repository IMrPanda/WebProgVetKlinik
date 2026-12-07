using Microsoft.EntityFrameworkCore;
using WebProgVetKlinik.Data;
using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Services;

public class ClinicService : IClinicService
{
    private readonly ApplicationDbContext _context;

    public ClinicService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Clinic>> GetAllAsync()
    {
        return await _context.Clinics
            .Include(c => c.Services)
            .Include(c => c.Veterinarians)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<Clinic?> GetByIdAsync(int id)
    {
        return await _context.Clinics
            .Include(c => c.Services)
            .Include(c => c.Veterinarians)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<ServiceResult> CreateAsync(Clinic clinic)
    {
        if (clinic.ClosingTime <= clinic.OpeningTime)
        {
            return ServiceResult.Fail("Kapanış saati açılış saatinden sonra olmalıdır.");
        }

        _context.Clinics.Add(clinic);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateAsync(Clinic clinic)
    {
        if (clinic.ClosingTime <= clinic.OpeningTime)
        {
            return ServiceResult.Fail("Kapanış saati açılış saatinden sonra olmalıdır.");
        }

        var existing = await _context.Clinics.FindAsync(clinic.Id);
        if (existing is null)
        {
            return ServiceResult.Fail("Güncellenecek klinik bulunamadı.");
        }

        existing.Name = clinic.Name;
        existing.Address = clinic.Address;
        existing.Phone = clinic.Phone;
        existing.OpeningTime = clinic.OpeningTime;
        existing.ClosingTime = clinic.ClosingTime;

        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var clinic = await _context.Clinics
            .Include(c => c.Services)
            .Include(c => c.Veterinarians)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (clinic is null)
        {
            return ServiceResult.Fail("Silinecek klinik bulunamadı.");
        }

        if (clinic.Services.Any() || clinic.Veterinarians.Any())
        {
            return ServiceResult.Fail("Bu kliniğe bağlı hizmet veya veteriner bulunduğu için silinemez. Önce bağlı kayıtları kaldırınız.");
        }

        _context.Clinics.Remove(clinic);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
