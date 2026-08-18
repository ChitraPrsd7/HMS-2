namespace HospitalManagementSystem.DTOs.RolePermission
{
    public class RolePermissionResponseDto
    {
        public int RolePermissionId { get; set; }
        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public int PermissionId { get; set; }
        public string? PermissionName { get; set; }
    }
}
