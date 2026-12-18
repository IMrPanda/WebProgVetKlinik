using WebProgVetKlinik.Models;
namespace WebProgVetKlinik.Services
{
    public interface IVeterinerService
    {
        Task<List<Veteriner>> GetAllAsync(int? clinicId = null);
        Task<Veteriner?> GetByIdAsync(int id);
        Task<ServiceCevap> CreateAsync(Veteriner vet);
        Task<ServiceCevap> UpdateAsync(Veteriner vet);
        Task<ServiceCevap> DeleteAsync(int id);

        // müsaitlik işlemleri
        Task<ServiceCevap> AddAvailabilityAsync(VeterinerMüsait availability);
        Task<ServiceCevap> DeleteAvailabilityAsync(int availabilityId);
    }
}
