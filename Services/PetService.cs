using Microsoft.EntityFrameworkCore;
using WebProgVetKlinik.Data;
using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Services
{
    public class PetService : IPetService
    {
        private readonly ApplicationDbContext _context;

        public PetService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Hayvan>> GetByUserIdAsync(string userId)
        {
            return await _context.Hayvanlar
                .Where(h => h.UserId == userId)
                .OrderBy(h => h.Name)
                .ToListAsync();
        }

        public async Task<Hayvan?> GetByIdAsync(int id, string userId)
        {
            return await _context.Hayvanlar
                .FirstOrDefaultAsync(h => h.Id == id && h.UserId == userId);
        }

        public async Task<ServiceCevap> CreateAsync(Hayvan pet)
        {
            pet.Name = pet.Name.Trim();
            pet.Tür = pet.Tür.Trim();

            _context.Hayvanlar.Add(pet);
            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }

        public async Task<ServiceCevap> UpdateAsync(Hayvan pet, string userId)
        {
            var existing = await _context.Hayvanlar
                .FirstOrDefaultAsync(h => h.Id == pet.Id && h.UserId == userId);

            if (existing == null)
                return ServiceCevap.Fail("Evcil hayvan bulunamadı veya bu işlem için yetkiniz yok.");

            existing.Name = pet.Name.Trim();
            existing.Tür = pet.Tür.Trim();
            existing.Irk = pet.Irk?.Trim();
            existing.Age = pet.Age;

            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }

        public async Task<ServiceCevap> DeleteAsync(int id, string userId)
        {
            var pet = await _context.Hayvanlar
                .FirstOrDefaultAsync(h => h.Id == id && h.UserId == userId);

            if (pet == null)
                return ServiceCevap.Fail("Evcil hayvan bulunamadı.");

            // Hayvana ait randevu varsa silme
            var hasAppointments = await _context.Randevular.AnyAsync(a => a.HayvanId == id);
            if (hasAppointments)
                return ServiceCevap.Fail("Bu hayvana ait randevu kaydı bulunduğu için silinemez.");

            _context.Hayvanlar.Remove(pet);
            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }
    }
}
