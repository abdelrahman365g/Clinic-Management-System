using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repositories.Classes;

public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
{
    public AppointmentRepository(ClinicDbContext context) : base(context)
    {
    }

    public Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime startTime, DateTime endTime,
        CancellationToken token = default)
    {
        return _dbSet.AnyAsync(
            a => a.DoctorId == doctorId && a.Status == AppointmentStatus.Scheduled && a.StartTime < endTime &&
                 a.EndTime > startTime, token);
    }

    public Task<bool> HasPatientOverlapAsync(int patientId, DateTime startTime, DateTime endTime,
        CancellationToken token = default)
    {
        return _dbSet.AnyAsync(
            a => a.PatientId == patientId && a.Status == AppointmentStatus.Scheduled && a.StartTime < endTime &&
                 a.EndTime > startTime, token);
    }

    public async Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date,
        CancellationToken token = default)
    {
        var query = _dbSet.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Clinic).AsNoTracking();

        if (doctorId is not null) query = query.Where(a => a.DoctorId == doctorId);
        if (date is not null)
        {
            var from = date.Value.ToDateTime(TimeOnly.MinValue);
            var to = from.AddDays(1);
            query = query.Where(a => a.StartTime >= from && a.StartTime < to);
        }

        return await query.OrderBy(a => a.StartTime).ToListAsync(token);
    }

    public async Task<IEnumerable<Appointment>> GetPatientHistoryAsync(int patientId, DateOnly? startTime,
        DateOnly? endTime, CancellationToken token = default)
    {
        var query = _dbSet.Include(a => a.Patient).Include(a => a.Doctor)
            .ThenInclude(d => d.Clinic).AsNoTracking();

        if (patientId != 0) query = query.Where(a => a.PatientId == patientId);
        if (startTime is not null)
        {
            var from = startTime.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(a => a.StartTime >= from);
        }

        if (endTime is not null)
        {
            var to = endTime.Value.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(a => a.StartTime < to);
        }

        return await query.OrderBy(a => a.StartTime).ToListAsync(token);
    }

    public Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken token = default)
    {
        return _dbSet.Include(a => a.Patient)
            .Include(a => a.Doctor).ThenInclude(d => d.Clinic)
            .FirstOrDefaultAsync(a => a.Id == id, token);
    }
}