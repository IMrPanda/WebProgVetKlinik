using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Services
{
    public interface IRandevuService
    {
        Task<List<Randevu>> GetByUserIdAsync(string userId);
        Task<List<Randevu>> GetByVetUserIdAsync(string vetUserId);
        Task<List<Randevu>> GetAllAsync();
        Task<ServiceCevap> CreateAsync(Randevu randevu, string userId);
        Task<ServiceCevap> UpdateStatusAsync(int id, RandevuDurum newStatus, string userId, bool isAdmin, bool isVet);
    }
}
