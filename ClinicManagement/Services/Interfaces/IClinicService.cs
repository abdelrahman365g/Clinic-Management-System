using ClinicManagement.DTOs.Clinics;

namespace ClinicManagement.Services.Interfaces;

public interface IClinicService
{
    Task<IEnumerable<ClinicDto>> GetAllClinicsAsync(CancellationToken token = default);
    Task<ClinicDto?> GetClinicAsync(int id,  CancellationToken token = default);
    Task<ClinicDto> CreateClinicAsync(CreateClinicDto createClinicDto, CancellationToken token = default);
    Task<bool> UpdateClinicAsync(int id, UpdateClinicDto updateClinicDto, CancellationToken token = default);
    Task<bool> DeleteClinicAsync(int id, CancellationToken token = default);
    Task<bool> ChangeStatusAsync(int id, ClinicStatusDto clinicStatusDto, CancellationToken token = default);
}