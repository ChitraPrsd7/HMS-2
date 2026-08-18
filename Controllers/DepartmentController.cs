using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Department;
using HospitalManagementSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DepartmentController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public DepartmentController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await _context.Departments
                .AsNoTracking()
                .Select(d => new DepartmentResponseDto
                {
                    DepartmentId = d.DepartmentId,
                    DepartmentName = d.DepartmentName ?? string.Empty,
                    Description = d.Description
                })
                .ToListAsync();

            return Ok(departments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartment(int id)
        {
            var department = await _context.Departments
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (department == null) return NotFound("Department not found.");

            var response = new DepartmentResponseDto
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName ?? string.Empty,
                Description = department.Description
            };

            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddDepartment(CreateDepartmentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.DepartmentName))
            {
                return BadRequest(new { Message = "Department name is required." });
            }

            if (await _context.Departments.AnyAsync(d => d.DepartmentName == request.DepartmentName))
            {
                return Conflict(new { Message = "Department with this name already exists." });
            }

            var department = new Department
            {
                DepartmentName = request.DepartmentName,
                Description = request.Description
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            var response = new DepartmentResponseDto
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName,
                Description = department.Description
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateDepartment(int id, UpdateDepartmentRequest request)
        {
            var existingDepartment = await _context.Departments.FindAsync(id);

            if (existingDepartment == null)
            {
                return NotFound("Department not found.");
            }

            if (!string.IsNullOrWhiteSpace(request.DepartmentName))
            {
                if (await _context.Departments.AnyAsync(d => d.DepartmentName == request.DepartmentName && d.DepartmentId != id))
                {
                    return Conflict(new { Message = "Department with this name already exists." });
                }

                existingDepartment.DepartmentName = request.DepartmentName;
            }

            existingDepartment.Description = request.Description;

            await _context.SaveChangesAsync();

            var response = new DepartmentResponseDto
            {
                DepartmentId = existingDepartment.DepartmentId,
                DepartmentName = existingDepartment.DepartmentName ?? string.Empty,
                Description = existingDepartment.Description
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);

            if (department == null)
            {
                return NotFound("Department not found.");
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Department deleted successfully." });
        }
    }
}