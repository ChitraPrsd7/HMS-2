namespace HospitalManagementSystem.DTOs.Department
{
    public class UpdateDepartmentRequest
    {
        public string DepartmentName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
