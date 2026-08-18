using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Doctor;
using HospitalManagementSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DoctorController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public DoctorController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetDoctors()
        {
            var doctors = await _context.Doctors
                .AsNoTracking()
                .Include(d => d.Department)
                .Select(d => new DoctorResponseDto
                {
                    DoctorId = d.DoctorId,
                    UserId = d.UserId,
                    FirstName = d.FirstName,
                    LastName = d.LastName,
                    DepartmentId = d.DepartmentId,
                    DepartmentName = d.Department != null ? d.Department.DepartmentName : null,
                    Specialization = d.Specialization,
                    Salary = d.Salary,
                    Phone = d.Phone
                })
                .ToListAsync();

            return Ok(doctors);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDoctor(int id)
        {
            var doctor = await _context.Doctors
                .AsNoTracking()
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.DoctorId == id);

            if (doctor == null)
            {
                return NotFound("Doctor not found.");
            }

            var response = new DoctorResponseDto
            {
                DoctorId = doctor.DoctorId,
                UserId = doctor.UserId,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                DepartmentId = doctor.DepartmentId,
                DepartmentName = doctor.Department?.DepartmentName,
                Specialization = doctor.Specialization,
                Salary = doctor.Salary,
                Phone = doctor.Phone
            };

            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddDoctor(CreateDoctorRequest request)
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

                if (!string.Equals(user.Role?.RoleName, "Doctor", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new { Message = "Linked user must have 'Doctor' role." });
                }

                if (await _context.Doctors.AnyAsync(d => d.UserId == request.UserId.Value))
                {
                    return BadRequest(new { Message = "User is already linked to another Doctor profile." });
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

            var doctor = new Doctor
            {
                UserId = request.UserId,
                FirstName = request.FirstName,
                LastName = request.LastName,
                DepartmentId = request.DepartmentId,
                Specialization = request.Specialization,
                Salary = request.Salary,
                Phone = request.Phone
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            var department = request.DepartmentId.HasValue ? await _context.Departments.FindAsync(request.DepartmentId.Value) : null;

            var response = new DoctorResponseDto
            {
                DoctorId = doctor.DoctorId,
                UserId = doctor.UserId,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                DepartmentId = doctor.DepartmentId,
                DepartmentName = department?.DepartmentName,
                Specialization = doctor.Specialization,
                Salary = doctor.Salary,
                Phone = doctor.Phone
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateDoctor(int id, UpdateDoctorRequest request)
        {
            var existingDoctor = await _context.Doctors.FindAsync(id);

            if (existingDoctor == null)
            {
                return NotFound("Doctor not found.");
            }

            if (request.UserId.HasValue && request.UserId != existingDoctor.UserId)
            {
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.UserId == request.UserId.Value);

                if (user == null)
                {
                    return BadRequest(new { Message = "Linked user account not found." });
                }

                if (!string.Equals(user.Role?.RoleName, "Doctor", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new { Message = "Linked user must have 'Doctor' role." });
                }

                if (await _context.Doctors.AnyAsync(d => d.UserId == request.UserId.Value && d.DoctorId != id))
                {
                    return BadRequest(new { Message = "User is already linked to another Doctor profile." });
                }
            }

            if (request.DepartmentId.HasValue && request.DepartmentId != existingDoctor.DepartmentId)
            {
                var deptExists = await _context.Departments.AnyAsync(d => d.DepartmentId == request.DepartmentId.Value);
                if (!deptExists)
                {
                    return BadRequest(new { Message = "Invalid DepartmentId." });
                }
            }

            existingDoctor.FirstName = request.FirstName;
            existingDoctor.LastName = request.LastName;
            existingDoctor.DepartmentId = request.DepartmentId;
            existingDoctor.Specialization = request.Specialization;
            existingDoctor.Salary = request.Salary;
            existingDoctor.Phone = request.Phone;
            existingDoctor.UserId = request.UserId;

            await _context.SaveChangesAsync();

            var department = existingDoctor.DepartmentId.HasValue ? await _context.Departments.FindAsync(existingDoctor.DepartmentId.Value) : null;

            var response = new DoctorResponseDto
            {
                DoctorId = existingDoctor.DoctorId,
                UserId = existingDoctor.UserId,
                FirstName = existingDoctor.FirstName,
                LastName = existingDoctor.LastName,
                DepartmentId = existingDoctor.DepartmentId,
                DepartmentName = department?.DepartmentName,
                Specialization = existingDoctor.Specialization,
                Salary = existingDoctor.Salary,
                Phone = existingDoctor.Phone
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);

            if (doctor == null)
            {
                return NotFound("Doctor not found.");
            }

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Doctor deleted successfully." });
        }
    }
}