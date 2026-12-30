using AutoMapper;
using ClinicManagement.DTOs.Appointments;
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
        MappingAppointments();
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

    private void MappingAppointments()
    {
        CreateMap<Appointment, AppointmentDto>()
            .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.FullName))
            .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.FullName))
            .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Doctor.Clinic.Name))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString())).ReverseMap();

        CreateMap<CreateAppointmentDto, Appointment>().ForMember(dest => dest.EndTime,
            opt => opt.MapFrom(src => src.StartTime.AddMinutes(src.DurationMinutes)));
    }
}