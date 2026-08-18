using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Profile;
using HospitalManagementSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public ProfileController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userIdClaim = User.FindFirst("UserId");

            if (userIdClaim == null)
            {
                return Unauthorized("UserId claim not found in token.");
            }

            if (!int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized("Invalid UserId in token.");
            }

            var user = await _context.Users
                .AsNoTracking()
                .Include(x => x.Role)
                .Include(x => x.Doctor)
                .Include(x => x.Patient)
                .Include(x => x.Nurse)
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var response = new ProfileResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                RoleId = user.RoleId,
                Role = user.Role?.RoleName,
                DoctorId = user.Doctor?.DoctorId,
                PatientId = user.Patient?.PatientId,
                NurseId = user.Nurse?.NurseId
            };

            return Ok(response);
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyProfile(UpdateProfileRequest request)
        {
            var userIdClaim = User.FindFirst("UserId");

            if (userIdClaim == null)
            {
                return Unauthorized("UserId claim not found.");
            }

            if (!int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized("Invalid UserId.");
            }

            var user = await _context.Users
                .Include(x => x.Role)
                .Include(x => x.Doctor)
                .Include(x => x.Patient)
                .Include(x => x.Nurse)
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            if (!string.IsNullOrWhiteSpace(request.UserName))
            {
                user.UserName = request.UserName;
            }

            if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != user.Email)
            {
                var emailInUse = await _context.Users.AnyAsync(u => u.Email == request.Email && u.UserId != userId);
                if (emailInUse)
                {
                    return Conflict(new { Message = "Email is already in use by another account." });
                }
                user.Email = request.Email;
            }

            await _context.SaveChangesAsync();

            var response = new ProfileResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                RoleId = user.RoleId,
                Role = user.Role?.RoleName,
                DoctorId = user.Doctor?.DoctorId,
                PatientId = user.Patient?.PatientId,
                NurseId = user.Nurse?.NurseId
            };

            return Ok(response);
        }
    }
}