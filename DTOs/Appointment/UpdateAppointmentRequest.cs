namespace HospitalManagementSystem.DTOs.Appointment
{
    public class UpdateAppointmentRequest
    {
        public int? PatientId { get; set; }
        public int DoctorId { get; set; }
        public int DepartmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string? Status { get; set; }
    }
}
