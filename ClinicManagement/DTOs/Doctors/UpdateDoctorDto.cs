using System.ComponentModel.DataAnnotations;
using ClinicManagement.Entities.Enums;

namespace ClinicManagement.DTOs.Doctors;

public class UpdateDoctorDto
{
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public Title Title { get; set; }
    public int YearsOfExperience { get; set; }
    public int ClinicId { get; set; }
}