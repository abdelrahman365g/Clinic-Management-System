using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces;

public interface IDoctorRepository:IGenericRepository<Doctor>
{
    Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken token = default);
    Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken token = default);
}