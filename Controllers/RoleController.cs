using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Role;
using HospitalManagementSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class RoleController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public RoleController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _context.Roles
                .AsNoTracking()
                .Select(r => new RoleResponseDto
                {
                    RoleId = r.RoleId,
                    RoleName = r.RoleName
                })
                .ToListAsync();

            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRole(int id)
        {
            var role = await _context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RoleId == id);

            if (role == null)
            {
                return NotFound("Role not found.");
            }

            var response = new RoleResponseDto
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> AddRole(CreateRoleRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RoleName))
            {
                return BadRequest(new { Message = "Role name is required." });
            }

            if (await _context.Roles.AnyAsync(r => r.RoleName == request.RoleName))
            {
                return Conflict(new { Message = "Role with this name already exists." });
            }

            var role = new Role
            {
                RoleName = request.RoleName
            };

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            var response = new RoleResponseDto
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRole(int id, UpdateRoleRequest request)
        {
            var existingRole = await _context.Roles.FindAsync(id);

            if (existingRole == null)
            {
                return NotFound("Role not found.");
            }

            if (!string.IsNullOrWhiteSpace(request.RoleName))
            {
                if (await _context.Roles.AnyAsync(r => r.RoleName == request.RoleName && r.RoleId != id))
                {
                    return Conflict(new { Message = "Role with this name already exists." });
                }
                existingRole.RoleName = request.RoleName;
            }

            await _context.SaveChangesAsync();

            var response = new RoleResponseDto
            {
                RoleId = existingRole.RoleId,
                RoleName = existingRole.RoleName
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var role = await _context.Roles.FindAsync(id);

            if (role == null)
            {
                return NotFound("Role not found.");
            }

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Role deleted successfully." });
        }
    }
}