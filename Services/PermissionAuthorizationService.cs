using System.Security.Claims;

namespace HospitalManagementSystem.Services
{
    public class PermissionAuthorizationService
    {
        public bool HasPermission(
            ClaimsPrincipal user,
            string permission)
        {
            return user.Claims.Any(c =>
                c.Type == "Permission" &&
                c.Value == permission);
        }
    }
}