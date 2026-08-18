using HospitalManagementSystem.Model;

public class Patient
{
    public int PatientId { get; set; }

    public int? UserId { get; set; }

    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Gender { get; set; }

    public int Age { get; set; }

    public DateTime DateOfBirth { get; set; }

    public string? BloodGroup { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    public string? EmergencyContact { get; set; }
    public string? Allergies { get; set; }
    public string? MedicalHistory { get; set; }

    public DateTime RegistrationDate { get; set; }

    public bool IsActive { get; set; }

    // User login account
    public User? User { get; set; }

    // Appointments
    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();

    // Bills
    public ICollection<Bill> Bills { get; set; }
        = new List<Bill>();

    // Reports
    public ICollection<Report> Reports { get; set; }
        = new List<Report>();
}