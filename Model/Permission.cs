using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Model
{
    public class Permission
    {
        [Key]
        public int PermissionId { get; set; }

        public string PermissionName { get; set; } = string.Empty;

        public ICollection<RolePermission> RolePermissions { get; set; }
            = new List<RolePermission>();
    }
}