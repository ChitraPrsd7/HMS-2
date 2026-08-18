namespace HospitalManagementSystem.DTOs.Doctor
{
    public class UpdateDoctorRequest
    {
        public int? UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int? DepartmentId { get; set; }
        public string? Specialization { get; set; }
        public decimal Salary { get; set; }
        public string? Phone { get; set; }
    }
}
