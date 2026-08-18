using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Model;

public class Nurse
{
    [Key]
    public int NurseId { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }

    [MaxLength(100)]
    public string? FirstName { get; set; }

    [MaxLength(100)]
    public string? LastName { get; set; }

    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }

    [MaxLength(50)]
    public string? Shift { get; set; }

    public decimal Salary { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();
}