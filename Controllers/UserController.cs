using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.User;
using HospitalManagementSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UserController : ControllerBase
    {
        private readonly HospitalDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserController(
            HospitalDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .Include(u => u.Doctor)
                .Include(u => u.Patient)
                .Include(u => u.Nurse)
                .Select(u => new UserResponseDto
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    Email = u.Email,
                    RoleId = u.RoleId,
                    RoleName = u.Role != null ? u.Role.RoleName : null,
                    DoctorId = u.Doctor != null ? u.Doctor.DoctorId : null,
                    PatientId = u.Patient != null ? u.Patient.PatientId : null,
                    NurseId = u.Nurse != null ? u.Nurse.NurseId : null
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _context.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .Include(u => u.Doctor)
                .Include(u => u.Patient)
                .Include(u => u.Nurse)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var response = new UserResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                RoleId = user.RoleId,
                RoleName = user.Role?.RoleName,
                DoctorId = user.Doctor?.DoctorId,
                PatientId = user.Patient?.PatientId,
                NurseId = user.Nurse?.NurseId
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(CreateUserRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { Message = "Email and Password are required." });
            }

            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { Message = "Email already exists." });
            }

            var role = await _context.Roles.FindAsync(request.RoleId);
            if (role == null)
            {
                return BadRequest(new { Message = "Invalid RoleId." });
            }

            var user = new User
            {
                UserName = string.IsNullOrWhiteSpace(request.UserName) ? request.Email : request.UserName,
                Email = request.Email,
                RoleId = request.RoleId
            };

            user.Password = _passwordHasher.HashPassword(user, request.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var response = new UserResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                RoleId = user.RoleId,
                RoleName = role.RoleName
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserRequest request)
        {
            var existingUser = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Doctor)
                .Include(u => u.Patient)
                .Include(u => u.Nurse)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (existingUser == null)
            {
                return NotFound("User not found.");
            }

            if (request.RoleId > 0 && request.RoleId != existingUser.RoleId)
            {
                var roleExists = await _context.Roles.AnyAsync(r => r.RoleId == request.RoleId);
                if (!roleExists)
                {
                    return BadRequest(new { Message = "Invalid RoleId." });
                }
                existingUser.RoleId = request.RoleId;
            }

            if (!string.IsNullOrWhiteSpace(request.UserName))
            {
                existingUser.UserName = request.UserName;
            }

            if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != existingUser.Email)
            {
                var emailInUse = await _context.Users.AnyAsync(u => u.Email == request.Email && u.UserId != id);
                if (emailInUse)
                {
                    return Conflict(new { Message = "Email is already in use by another account." });
                }
                existingUser.Email = request.Email;
            }

            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                existingUser.Password = _passwordHasher.HashPassword(existingUser, request.Password);
            }

            await _context.SaveChangesAsync();

            var response = new UserResponseDto
            {
                UserId = existingUser.UserId,
                UserName = existingUser.UserName,
                Email = existingUser.Email,
                RoleId = existingUser.RoleId,
                RoleName = existingUser.Role?.RoleName,
                DoctorId = existingUser.Doctor?.DoctorId,
                PatientId = existingUser.Patient?.PatientId,
                NurseId = existingUser.Nurse?.NurseId
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "User deleted successfully." });
        }
    }
}