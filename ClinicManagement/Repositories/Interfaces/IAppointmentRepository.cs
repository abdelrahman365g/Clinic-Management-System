using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces;

public interface IAppointmentRepository:IGenericRepository<Appointment>
{
    Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime startTime,  DateTime endTime, CancellationToken token =  default);
    Task<bool> HasPatientOverlapAsync(int patientId, DateTime startTime, DateTime endTime, CancellationToken token = default);
    Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken token = default);
    Task<IEnumerable<Appointment>> GetPatientHistoryAsync(int patientId, DateOnly? startTime, DateOnly? endTime, CancellationToken token = default);
    Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken token = default);
}