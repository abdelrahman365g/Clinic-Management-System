using AutoMapper;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IGenericRepository<Clinic> _clinicRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IMapper _mapper;

    public DoctorService(IDoctorRepository doctorRepository, IGenericRepository<Clinic> clinicRepository,
        IAppointmentRepository appointmentRepository,
        IMapper mapper)
    {
        _doctorRepository = doctorRepository;
        _clinicRepository = clinicRepository;
        _appointmentRepository = appointmentRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync(CancellationToken token = default)
    {
        var doctors = await _doctorRepository.GetAllWithClinicAsync(token);
        return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
    }

    public async Task<DoctorDto?> GetDoctorByIdAsync(int id, CancellationToken token = default)
    {
        var doctor = await _doctorRepository.GetByIdWithClinicAsync(id, token);
        return _mapper.Map<DoctorDto>(doctor);
    }

    public async Task<DoctorDto?> CreateDoctorAsync(CreateDoctorDto createDoctorDto, CancellationToken token = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(createDoctorDto.ClinicId, token);
        if (clinic is null) throw new BadRequestException($"Clinic with ID {createDoctorDto.ClinicId}) does not exist.");
        
        if(await _doctorRepository.AnyAsync(d => d.Email == createDoctorDto.Email, token))
            throw new ConflictException($"Doctor with email '{createDoctorDto.Email}' already exists.");
        
        if(await _doctorRepository.AnyAsync(d => d.Phone == createDoctorDto.Phone, token))
            throw new ConflictException($"Doctor with phone number '{createDoctorDto.Phone}' already exists.");

        var doctor = _mapper.Map<Doctor>(createDoctorDto);
        doctor.Clinic = clinic;

        await _doctorRepository.AddAsync(doctor, token);
        return _mapper.Map<DoctorDto>(doctor);
    }

    public async Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDto updateDoctorDto,
        CancellationToken token = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, token);
        if (doctor is null) throw new NotFoundException($"Doctor with ID {id} does not exist.");

        var clinic = await _clinicRepository.GetByIdAsync(updateDoctorDto.ClinicId, token);
        if (clinic is null) throw new NotFoundException($"Clinic with ID {updateDoctorDto.ClinicId} does not exist.");
        
        if (await _doctorRepository.AnyAsync(d => d.Email == updateDoctorDto.Email && d.Id != id, token))
            throw new ConflictException("Another doctor already uses this email.");
        if (await _doctorRepository.AnyAsync(d => d.Phone == updateDoctorDto.Phone && d.Id != id, token))
            throw new ConflictException("Another doctor already uses this phone number.");

        _mapper.Map(updateDoctorDto, doctor);
        var result = await _doctorRepository.UpdateAsync(doctor, token);
        return result > 0;
    }

    public async Task<bool> DeleteDoctorAsync(int id, CancellationToken token = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, token);
        if (doctor is null) throw new NotFoundException($"Doctor with ID {id} does not exist.");
        
        if(await _appointmentRepository.AnyAsync(a => a.DoctorId == id && a.Status == AppointmentStatus.Scheduled, token))
            throw new ConflictException($"Doctor with ID {id} has scheduled appointments and cannot be deleted.");
        
        var result = await _doctorRepository.DeleteAsync(doctor, token);
        return result > 0;
    }
}