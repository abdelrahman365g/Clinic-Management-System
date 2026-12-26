using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;

namespace ClinicManagement.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MappingClinics();
        MappingDoctors();
        MappingPatients();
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
        CreateMap<CreateDoctorDto, Doctor>();
        CreateMap<UpdateDoctorDto, Doctor>();
    }

    private void MappingPatients()
    {
        CreateMap<Patient, PatientDto>();
        CreateMap<CreatePatientDto, Patient>();
        CreateMap<UpdatePatientDto, Patient>();
    }
}