using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.RolePermission;
using HospitalManagementSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class RolePermissionController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public RolePermissionController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rolePermissions = await _context.RolePermissions
                .AsNoTracking()
                .Include(rp => rp.Role)
                .Include(rp => rp.Permission)
                .Select(rp => new RolePermissionResponseDto
                {
                    RolePermissionId = rp.RolePermissionId,
                    RoleId = rp.RoleId,
                    RoleName = rp.Role != null ? rp.Role.RoleName : null,
                    PermissionId = rp.PermissionId,
                    PermissionName = rp.Permission != null ? rp.Permission.PermissionName : null
                })
                .ToListAsync();

            return Ok(rolePermissions);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateRolePermissionRequest request)
        {
            var role = await _context.Roles.FindAsync(request.RoleId);
            if (role == null)
            {
                return BadRequest(new { Message = "Invalid RoleId." });
            }

            var permission = await _context.Permissions.FindAsync(request.PermissionId);
            if (permission == null)
            {
                return BadRequest(new { Message = "Invalid PermissionId." });
            }

            var exists = await _context.RolePermissions.AnyAsync(rp => rp.RoleId == request.RoleId && rp.PermissionId == request.PermissionId);
            if (exists)
            {
                return Conflict(new { Message = "RolePermission association already exists." });
            }

            var rolePermission = new RolePermission
            {
                RoleId = request.RoleId,
                PermissionId = request.PermissionId
            };

            _context.RolePermissions.Add(rolePermission);
            await _context.SaveChangesAsync();

            var response = new RolePermissionResponseDto
            {
                RolePermissionId = rolePermission.RolePermissionId,
                RoleId = rolePermission.RoleId,
                RoleName = role.RoleName,
                PermissionId = rolePermission.PermissionId,
                PermissionName = permission.PermissionName
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var rolePermission = await _context.RolePermissions.FindAsync(id);
            if (rolePermission == null)
            {
                return NotFound("RolePermission not found.");
            }

            _context.RolePermissions.Remove(rolePermission);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "RolePermission deleted successfully." });
        }
    }
}