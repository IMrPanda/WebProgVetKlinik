using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Services
{
    public interface IServiceService
    {
        Task<List<Service>> GetAllAsync(int? clinicId = null);
        Task<Service?> GetByIdAsync(int id);
        Task<ServiceCevap> CreateAsync(Service service);
        Task<ServiceCevap> UpdateAsync(Service service);
        Task<ServiceCevap> DeleteAsync(int id);
    }
}
