using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Model
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        // Login account
        public int? UserId { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        // Department FK (replaces old string Department)
        public int? DepartmentId { get; set; }

        public string? Specialization { get; set; }

        public decimal Salary { get; set; }

        public string? Phone { get; set; }

        // User relationship
        public User? User { get; set; }

        // Department relationship
        public Department? Department { get; set; }

        // Appointments
        public ICollection<Appointment> Appointments { get; set; }
            = new List<Appointment>();
    }
}