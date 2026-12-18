using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Services
{
    public interface IPetService
    {
        Task<List<Hayvan>> GetByUserIdAsync(string userId);
        Task<Hayvan?> GetByIdAsync(int id, string userId);
        Task<ServiceCevap> CreateAsync(Hayvan pet);
        Task<ServiceCevap> UpdateAsync(Hayvan pet, string userId);
        Task<ServiceCevap> DeleteAsync(int id, string userId);
    }
}
