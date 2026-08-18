using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Nurse;
using HospitalManagementSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NurseController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public NurseController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetNurses()
        {
            var nurses = await _context.Nurses
                .AsNoTracking()
                .Include(n => n.Department)
                .Select(n => new NurseResponseDto
                {
                    NurseId = n.NurseId,
                    UserId = n.UserId,
                    FirstName = n.FirstName,
                    LastName = n.LastName,
                    DepartmentId = n.DepartmentId,
                    DepartmentName = n.Department != null ? n.Department.DepartmentName : null,
                    Shift = n.Shift,
                    Salary = n.Salary,
                    Phone = n.Phone
                })
                .ToListAsync();

            return Ok(nurses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetNurse(int id)
        {
            var nurse = await _context.Nurses
                .AsNoTracking()
                .Include(n => n.Department)
                .FirstOrDefaultAsync(n => n.NurseId == id);

            if (nurse == null)
            {
                return NotFound("Nurse not found.");
            }

            var response = new NurseResponseDto
            {
                NurseId = nurse.NurseId,
                UserId = nurse.UserId,
                FirstName = nurse.FirstName,
                LastName = nurse.LastName,
                DepartmentId = nurse.DepartmentId,
                DepartmentName = nurse.Department?.DepartmentName,
                Shift = nurse.Shift,
                Salary = nurse.Salary,
                Phone = nurse.Phone
            };

            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddNurse(CreateNurseRequest request)
        {
            if (request.UserId.HasValue)
            {
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.UserId == request.UserId.Value);

                if (user == null)
                {
                    return BadRequest(new { Message = "Linked user account not found." });
                }

                if (!string.Equals(user.Role?.RoleName, "Nurse", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new { Message = "Linked user must have 'Nurse' role." });
                }

                if (await _context.Nurses.AnyAsync(n => n.UserId == request.UserId.Value))
                {
                    return BadRequest(new { Message = "User is already linked to another Nurse profile." });
                }
            }

            if (request.DepartmentId.HasValue)
            {
                var deptExists = await _context.Departments.AnyAsync(d => d.DepartmentId == request.DepartmentId.Value);
                if (!deptExists)
                {
                    return BadRequest(new { Message = "Invalid DepartmentId." });
                }
            }

            var nurse = new Nurse
            {
                UserId = request.UserId,
                FirstName = request.FirstName,
                LastName = request.LastName,
                DepartmentId = request.DepartmentId,
                Shift = request.Shift,
                Salary = request.Salary,
                Phone = request.Phone
            };

            _context.Nurses.Add(nurse);
            await _context.SaveChangesAsync();

            var department = request.DepartmentId.HasValue ? await _context.Departments.FindAsync(request.DepartmentId.Value) : null;

            var response = new NurseResponseDto
            {
                NurseId = nurse.NurseId,
                UserId = nurse.UserId,
                FirstName = nurse.FirstName,
                LastName = nurse.LastName,
                DepartmentId = nurse.DepartmentId,
                DepartmentName = department?.DepartmentName,
                Shift = nurse.Shift,
                Salary = nurse.Salary,
                Phone = nurse.Phone
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateNurse(int id, UpdateNurseRequest request)
        {
            var existingNurse = await _context.Nurses.FindAsync(id);

            if (existingNurse == null)
            {
                return NotFound("Nurse not found.");
            }

            if (request.UserId.HasValue && request.UserId != existingNurse.UserId)
            {
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.UserId == request.UserId.Value);

                if (user == null)
                {
                    return BadRequest(new { Message = "Linked user account not found." });
                }

                if (!string.Equals(user.Role?.RoleName, "Nurse", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new { Message = "Linked user must have 'Nurse' role." });
                }

                if (await _context.Nurses.AnyAsync(n => n.UserId == request.UserId.Value && n.NurseId != id))
                {
                    return BadRequest(new { Message = "User is already linked to another Nurse profile." });
                }
            }

            if (request.DepartmentId.HasValue && request.DepartmentId != existingNurse.DepartmentId)
            {
                var deptExists = await _context.Departments.AnyAsync(d => d.DepartmentId == request.DepartmentId.Value);
                if (!deptExists)
                {
                    return BadRequest(new { Message = "Invalid DepartmentId." });
                }
            }

            existingNurse.FirstName = request.FirstName;
            existingNurse.LastName = request.LastName;
            existingNurse.DepartmentId = request.DepartmentId;
            existingNurse.Shift = request.Shift;
            existingNurse.Salary = request.Salary;
            existingNurse.Phone = request.Phone;
            existingNurse.UserId = request.UserId;

            await _context.SaveChangesAsync();

            var department = existingNurse.DepartmentId.HasValue ? await _context.Departments.FindAsync(existingNurse.DepartmentId.Value) : null;

            var response = new NurseResponseDto
            {
                NurseId = existingNurse.NurseId,
                UserId = existingNurse.UserId,
                FirstName = existingNurse.FirstName,
                LastName = existingNurse.LastName,
                DepartmentId = existingNurse.DepartmentId,
                DepartmentName = department?.DepartmentName,
                Shift = existingNurse.Shift,
                Salary = existingNurse.Salary,
                Phone = existingNurse.Phone
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteNurse(int id)
        {
            var nurse = await _context.Nurses.FindAsync(id);

            if (nurse == null)
            {
                return NotFound("Nurse not found.");
            }

            _context.Nurses.Remove(nurse);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Nurse deleted successfully." });
        }
    }
}