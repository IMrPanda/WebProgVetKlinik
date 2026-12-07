using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Services;

public interface IClinicService
{
    Task<List<Clinic>> GetAllAsync();
    Task<Clinic?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(Clinic clinic);
    Task<ServiceResult> UpdateAsync(Clinic clinic);
    Task<ServiceResult> DeleteAsync(int id);
}
