using AutoMapper;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IGenericRepository<Clinic> _clinicRepository;
    private readonly IMapper _mapper;

    public DoctorService(IDoctorRepository doctorRepository, IGenericRepository<Clinic> clinicRepository,
        IMapper mapper)
    {
        _doctorRepository = doctorRepository;
        _clinicRepository = clinicRepository;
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
        if (clinic is null) throw new NotFoundException($"Clinic with ID {createDoctorDto.ClinicId}) does not exist.");

        var doctor = _mapper.Map<Doctor>(createDoctorDto);
        doctor.Clinic = clinic;

        await _doctorRepository.AddAsync(doctor, token);
        return _mapper.Map<DoctorDto>(doctor);
    }

    public async Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDto updateDoctorDto,
        CancellationToken token = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, token);
        if (doctor is null) return false;

        var clinic = await _clinicRepository.GetByIdAsync(updateDoctorDto.ClinicId, token);
        if (clinic is null) return false;

        _mapper.Map(updateDoctorDto, doctor);
        var result = await _doctorRepository.UpdateAsync(doctor, token);
        return result > 0;
    }

    public async Task<bool> DeleteDoctorAsync(int id, CancellationToken token = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, token);
        if (doctor is null) return false;
        var result = await _doctorRepository.DeleteAsync(doctor, token);
        return result > 0;
    }
}