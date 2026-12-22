using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;

namespace ClinicManagement.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MappingClinics();
        MappingDoctors();
    }

    private void MappingClinics()
    {
        CreateMap<Clinic, ClinicDto>();
        CreateMap<CreateClinicDto, Clinic>();
        CreateMap<UpdateClinicDto, Clinic>();
    }

    private void MappingDoctors()
    {
        CreateMap<Doctor, DoctorDto>().ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Clinic.Name));
        CreateMap<CreateDoctorDto, Doctor>().ForMember(dest => dest.Title, opt => opt.MapFrom(src => Enum.Parse<Title>(src.Title)));
        CreateMap<UpdateDoctorDto, Doctor>().ForMember(dest => dest.Title, opt => opt.MapFrom(src => Enum.Parse<Title>(src.Title)));
    }
}