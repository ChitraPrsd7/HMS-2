using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Model;

public class Doctor
{
    [Key]
    public int DoctorId { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }

    [MaxLength(100)]
    public string? FirstName { get; set; }

    [MaxLength(100)]
    public string? LastName { get; set; }

    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }

    [MaxLength(150)]
    public string? Specialization { get; set; }

    public decimal Salary { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public string FullName => $"{FirstName} {LastName}".Trim();
}