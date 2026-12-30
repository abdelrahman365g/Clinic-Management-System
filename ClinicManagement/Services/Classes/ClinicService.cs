using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes;

public class ClinicService:IClinicService
{
    private readonly IGenericRepository<Clinic> _clinicRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IMapper _mapper;

    public ClinicService(IGenericRepository<Clinic>  clinicRepository, IDoctorRepository doctorRepository, IMapper mapper)
    {
        _clinicRepository = clinicRepository;
        _doctorRepository = doctorRepository;
        _mapper = mapper;
    }
    
    public async Task<IEnumerable<ClinicDto>> GetAllClinicsAsync(CancellationToken token = default)
    {
        var clinics = await _clinicRepository.GetAllAsync(token);
        return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
    }

    public async Task<ClinicDto?> GetClinicAsync(int id, CancellationToken token = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, token);
        return _mapper.Map<ClinicDto>(clinic);
    }

    public async Task<ClinicDto> CreateClinicAsync(CreateClinicDto createClinicDto, CancellationToken token = default)
    {
        if( await _clinicRepository.AnyAsync(c => c.Name == createClinicDto.Name, token))
        {
            throw new ConflictException($"Clinic with name '{createClinicDto.Name}' already exists.");
        }
        if( await _clinicRepository.AnyAsync(c => c.Phone == createClinicDto.Phone, token))
        {
            throw new ConflictException($"Clinic with phone '{createClinicDto.Phone}' already exists.");
        }
        var clinic = _mapper.Map<Clinic>(createClinicDto);
        await _clinicRepository.AddAsync(clinic, token);
        return _mapper.Map<ClinicDto>(clinic);
    }

    public async Task<bool> UpdateClinicAsync(int id, UpdateClinicDto updateClinicDto, CancellationToken token = default)
    {
        if( await _clinicRepository.AnyAsync(c => c.Name == updateClinicDto.Name && c.Id != id, token))
        {
            throw new ConflictException($"Clinic with name '{updateClinicDto.Name}' already exists.");
        }
        if( await _clinicRepository.AnyAsync(c => c.Phone == updateClinicDto.Phone && c.Id != id, token))
        {
            throw new ConflictException($"Clinic with phone '{updateClinicDto.Phone}' already exists.");
        }
        
        var clinic = await _clinicRepository.GetByIdAsync(id, token);
        if(clinic is null) return false;
        _mapper.Map(updateClinicDto, clinic);
        var result = await _clinicRepository.UpdateAsync(clinic, token);
        return result > 0;
    }

    public async Task<bool> DeleteClinicAsync(int id, CancellationToken token = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, token);
        if(clinic is null) throw new NotFoundException($"Clinic with ID {id} does not exist.");
        
        if(await _doctorRepository.AnyAsync(d => d.ClinicId == id, token))
        {
            throw new ConflictException($"Clinic with ID {id} has doctors and cannot be deleted.");
        }
        
        var result = await _clinicRepository.DeleteAsync(clinic, token);
        return result > 0;
    }

    public async Task<bool> ChangeStatusAsync(int id, ClinicStatusDto clinicStatusDto, CancellationToken token = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, token);
        if(clinic is null) return false;
        clinic.IsActive = clinicStatusDto.IsActive;
        var result = await _clinicRepository.UpdateAsync(clinic, token);
        return result > 0;
    }
}