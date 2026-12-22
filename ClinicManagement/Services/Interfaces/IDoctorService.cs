using ClinicManagement.DTOs.Doctors;

namespace ClinicManagement.Services.Interfaces;

public interface IDoctorService
{
    Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync(CancellationToken token = default);
    Task<DoctorDto?> GetDoctorByIdAsync(int id, CancellationToken token = default);
    Task<DoctorDto?> CreateDoctorAsync(CreateDoctorDto createDoctorDto, CancellationToken token = default);
    Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDto updateDoctorDto, CancellationToken token = default);
    Task<bool> DeleteDoctorAsync(int id, CancellationToken token = default);
}