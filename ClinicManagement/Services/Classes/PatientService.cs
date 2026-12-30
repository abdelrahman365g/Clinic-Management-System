using AutoMapper;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes;

public class PatientService : IPatientService
{
    private readonly IGenericRepository<Patient> _patientRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IMapper _mapper;

    public PatientService(IGenericRepository<Patient> patientRepository, IAppointmentRepository appointmentRepository, IMapper mapper)
    {
        _patientRepository = patientRepository;
        _appointmentRepository = appointmentRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PatientDto>> GetAllPatients(CancellationToken token = default)
    {
        var patients = await _patientRepository.GetAllAsync(token);
        return _mapper.Map<IEnumerable<PatientDto>>(patients);
    }

    public async Task<PatientDto?> GetPatientById(int id, CancellationToken token = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, token);

        if (patient is null) return null;

        return _mapper.Map<PatientDto?>(patient);
    }

    public async Task<PatientDto> CreatePatient(CreatePatientDto dto, CancellationToken token = default)
    {
        if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone, token))
            throw new ConflictException($"Patient with phone '{dto.Phone}' already exists.");

        var patient = _mapper.Map<Patient>(dto);
        await _patientRepository.AddAsync(patient, token);
        return _mapper.Map<PatientDto>(patient);
    }

    public async Task<bool> UpdatePatient(int id, UpdatePatientDto dto, CancellationToken token = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, token);
        if (patient is null) throw new NotFoundException($"Patient with id {id} not found.");

        if (!string.IsNullOrEmpty(dto.Phone) &&
            await _patientRepository.AnyAsync(p => p.Phone == dto.Phone && p.Id != id, token))
            throw new ConflictException($"Patient with phone '{dto.Phone}' already exists.");

        _mapper.Map(dto, patient);
        await _patientRepository.UpdateAsync(patient, token);
        return true;
    }

    public async Task<bool> DeletePatient(int id, CancellationToken token = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, token);
        if (patient is null) throw new NotFoundException($"Patient with id {id} not found.");
        
        if(await _appointmentRepository.AnyAsync(a => a.PatientId == id && a.Status == AppointmentStatus.Scheduled, token))
            throw new ConflictException($"Patient with id {id} has scheduled appointments and cannot be deleted.");

        await _patientRepository.DeleteAsync(patient, token);
        return true;
    }
}