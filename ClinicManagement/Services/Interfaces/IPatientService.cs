using ClinicManagement.DTOs.Patients;

namespace ClinicManagement.Services.Interfaces;

public interface IPatientService
{
    Task<IEnumerable<PatientDto>> GetAllPatients(CancellationToken token = default);
    Task<PatientDto?> GetPatientById(int id,  CancellationToken token = default);
    Task<PatientDto> CreatePatient(CreatePatientDto dto, CancellationToken token = default);
    Task<bool> UpdatePatient(int id, UpdatePatientDto dto, CancellationToken token = default);
    Task<bool> DeletePatient(int id, CancellationToken token = default);
}