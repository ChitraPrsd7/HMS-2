namespace HospitalManagementSystem.DTOs.Department
{
    public class CreateDepartmentRequest
    {
        public string DepartmentName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
