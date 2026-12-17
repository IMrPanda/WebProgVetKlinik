using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Services
{
    public interface IClinicService
    {
        Task<List<Clinic>> GetAllAsync();
        Task<Clinic?> GetByIdAsync(int id);
        Task<ServiceCevap> CreateAsync(Clinic clinic);
        Task<ServiceCevap> UpdateAsync(Clinic clinic);
        Task<ServiceCevap> DeleteAsync(int id);
    }
}
