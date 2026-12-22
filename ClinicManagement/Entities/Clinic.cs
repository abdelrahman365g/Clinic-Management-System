namespace ClinicManagement.Entities;

public class Clinic : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Speciality { get; set; } = null!;
    public string Location { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public IEnumerable<Doctor> Doctors { get; set; } = new HashSet<Doctor>();
}