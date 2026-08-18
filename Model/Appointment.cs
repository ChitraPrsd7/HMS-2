using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Model;

public class Appointment
{
    [Key]
    public int AppointmentId { get; set; }

    public int? PatientId { get; set; }
    public Patient? Patient { get; set; }

    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public DateTime AppointmentDate { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = "Scheduled";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}