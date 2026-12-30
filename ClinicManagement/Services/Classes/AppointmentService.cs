using AutoMapper;
using ClinicManagement.DTOs.Appointments;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IGenericRepository<Patient> _patientRepository;
    private readonly IMapper _mapper;

    public AppointmentService(IAppointmentRepository appointmentRepository, IDoctorRepository doctorRepository,
        IGenericRepository<Patient> patientRepository, IMapper mapper)
    {
        _appointmentRepository = appointmentRepository;
        _doctorRepository = doctorRepository;
        _patientRepository = patientRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AppointmentDto>> SearchAsync(AppointmentsQueryParameters queryParameters,
        CancellationToken token = default)
    {
        var appointments =
            await _appointmentRepository.SearchAsync(queryParameters.DoctorId, queryParameters.Date, token);
        return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }

    public async Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken token = default)
    {
        var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(id, token) ??
                          throw new NotFoundException($"Appointment with Id '{id}' does not exist.");

        return _mapper.Map<AppointmentDto?>(appointment);
    }

    public async Task<IEnumerable<AppointmentDto>> GetPatientHistoryAsync(int patientId, DateOnly? startTime,
        DateOnly? endTime, CancellationToken token = default)
    {
        var appointments = await _appointmentRepository.GetPatientHistoryAsync(patientId, startTime, endTime, token);
        return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }

    public async Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken token = default)
    {
        var doctor = await _doctorRepository.GetByIdWithClinicAsync(dto.DoctorId, token) ??
                     throw new BadRequestException($"Doctor with Id '{dto.DoctorId}' does not exist.");

        if (!await _patientRepository.AnyAsync(p => p.Id == dto.PatientId, token))
            throw new BadRequestException($"Patient with Id '{dto.PatientId}' does not exist.");

        if (!doctor.Clinic.IsActive) throw new ConflictException($"Clinic '{doctor.Clinic.Name}' is not active.");

        var endTime = dto.StartTime.AddMinutes(dto.DurationMinutes);

        if (await _appointmentRepository.HasDoctorOverlapAsync(dto.DoctorId, dto.StartTime, endTime, token))
            throw new ConflictException($"Doctor has an overlapping appointment.");
        if (await _appointmentRepository.HasPatientOverlapAsync(dto.PatientId, dto.StartTime, endTime, token))
            throw new ConflictException($"Patient has an overlapping appointment.");

        var appointment = _mapper.Map<Appointment>(dto);

        await _appointmentRepository.AddAsync(appointment, token);
        return _mapper.Map<AppointmentDto>(await _appointmentRepository.GetByIdWithDetailsAsync(appointment.Id, token));
    }

    public async Task<bool> CancelAsync(int id, CancellationToken token = default)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id, token) ??
                          throw new NotFoundException($"Appointment with Id '{id}' does not exist.");

        if (appointment.Status != AppointmentStatus.Scheduled)
            throw new ConflictException($"Appointment is already '{appointment.Status}' and can not be canceled.");
        if (appointment.StartTime <= DateTime.Now)
            throw new ConflictException($"Appointment has already started and can not be canceled.");

        appointment.Status = AppointmentStatus.Canceled;
        await _appointmentRepository.UpdateAsync(appointment, token);

        return true;
    }
}