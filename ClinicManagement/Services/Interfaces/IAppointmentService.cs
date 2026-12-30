using ClinicManagement.DTOs.Appointments;

namespace ClinicManagement.Services.Interfaces;

public interface IAppointmentService
{
    Task<IEnumerable<AppointmentDto>> SearchAsync(AppointmentsQueryParameters queryParameters, CancellationToken token = default);
    Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken token = default);
    Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken token = default);
    Task<bool> CancelAsync(int id, CancellationToken token = default);
}