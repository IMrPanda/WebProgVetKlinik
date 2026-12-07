using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Services;

public interface IServiceCatalogService
{
    Task<List<Service>> GetAllAsync(int? clinicId = null);
    Task<Service?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(Service service);
    Task<ServiceResult> UpdateAsync(Service service);
    Task<ServiceResult> DeleteAsync(int id);
}
