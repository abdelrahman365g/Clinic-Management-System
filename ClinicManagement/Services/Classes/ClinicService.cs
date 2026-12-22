using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Entities;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes;

public class ClinicService:IClinicService
{
    private readonly IGenericRepository<Clinic> _clinicRepository;
    private readonly IMapper _mapper;

    public ClinicService(IGenericRepository<Clinic>  clinicRepository, IMapper mapper)
    {
        _clinicRepository = clinicRepository;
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
        var clinic = _mapper.Map<Clinic>(createClinicDto);
        await _clinicRepository.AddAsync(clinic, token);
        return _mapper.Map<ClinicDto>(clinic);
    }

    public async Task<bool> UpdateClinicAsync(int id, UpdateClinicDto updateClinicDto, CancellationToken token = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, token);
        if(clinic is null) return false;
        _mapper.Map(updateClinicDto, clinic);
        var result = await _clinicRepository.UpdateAsync(clinic, token);
        return result > 0;
    }

    public async Task<bool> DeleteClinicAsync(int id, CancellationToken token = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, token);
        if(clinic is null) return false;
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