namespace HospitalManagementSystem.DTOs.Nurse
{
    public class UpdateNurseRequest
    {
        public int? UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int? DepartmentId { get; set; }
        public string? Shift { get; set; }
        public decimal Salary { get; set; }
        public string? Phone { get; set; }
    }
}
