using System.ComponentModel.DataAnnotations;
using ClinicManagement.Entities.Enums;

namespace ClinicManagement.DTOs.Doctors;

public class CreateDoctorDto
{
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    [EnumDataType(typeof(Title))]
    public string Title { get; set; } = null!;
    public int YearsOfExperience { get; set; }
    public int ClinicId { get; set; }
}