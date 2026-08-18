using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Permission;
using HospitalManagementSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class PermissionController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public PermissionController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var permissions = await _context.Permissions
                .AsNoTracking()
                .Select(p => new PermissionResponseDto
                {
                    PermissionId = p.PermissionId,
                    PermissionName = p.PermissionName
                })
                .ToListAsync();

            return Ok(permissions);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var permission = await _context.Permissions
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PermissionId == id);

            if (permission == null)
            {
                return NotFound("Permission not found.");
            }

            var response = new PermissionResponseDto
            {
                PermissionId = permission.PermissionId,
                PermissionName = permission.PermissionName
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreatePermissionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.PermissionName))
            {
                return BadRequest(new { Message = "Permission name is required." });
            }

            if (await _context.Permissions.AnyAsync(p => p.PermissionName == request.PermissionName))
            {
                return Conflict(new { Message = "Permission with this name already exists." });
            }

            var permission = new Permission
            {
                PermissionName = request.PermissionName
            };

            _context.Permissions.Add(permission);
            await _context.SaveChangesAsync();

            var response = new PermissionResponseDto
            {
                PermissionId = permission.PermissionId,
                PermissionName = permission.PermissionName
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdatePermissionRequest request)
        {
            var existingPermission = await _context.Permissions.FindAsync(id);

            if (existingPermission == null)
            {
                return NotFound("Permission not found.");
            }

            if (!string.IsNullOrWhiteSpace(request.PermissionName))
            {
                if (await _context.Permissions.AnyAsync(p => p.PermissionName == request.PermissionName && p.PermissionId != id))
                {
                    return Conflict(new { Message = "Permission with this name already exists." });
                }
                existingPermission.PermissionName = request.PermissionName;
            }

            await _context.SaveChangesAsync();

            var response = new PermissionResponseDto
            {
                PermissionId = existingPermission.PermissionId,
                PermissionName = existingPermission.PermissionName
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var permission = await _context.Permissions.FindAsync(id);

            if (permission == null)
            {
                return NotFound("Permission not found.");
            }

            _context.Permissions.Remove(permission);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Permission deleted successfully." });
        }
    }
}