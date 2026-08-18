namespace HospitalManagementSystem.Model
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public int DepartmentId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string? Status { get; set; }

        public Patient? Patient { get; set; }

        public Doctor? Doctor { get; set; }

        public Department? Department { get; set; }
    }
}