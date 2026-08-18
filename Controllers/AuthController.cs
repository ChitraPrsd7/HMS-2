using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Auth;
using HospitalManagementSystem.Model;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly HospitalDbContext _context;
        private readonly JwtService _jwtService;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthController(
            HospitalDbContext context,
            JwtService jwtService,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { Message = "Email and Password are required." });
            }

            // Check duplicate email
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == request.Email);

            if (existingUser != null)
            {
                return BadRequest(new { Message = "Email already exists" });
            }

            // Check role exists
            var role = await _context.Roles
                .FirstOrDefaultAsync(x => x.RoleId == request.RoleId);

            if (role == null)
            {
                return BadRequest(new { Message = "Invalid Role" });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                User user = new User
                {
                    UserName = string.IsNullOrWhiteSpace(request.UserName) ? request.Email : request.UserName,
                    Email = request.Email,
                    RoleId = request.RoleId
                };

                user.Password = _passwordHasher.HashPassword(user, request.Password);

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                int? createdPatientId = null;

                // Patient Self Registration Workflow:
                // Auto-create Patient profile when registering with Patient role
                if (string.Equals(role.RoleName, "Patient", StringComparison.OrdinalIgnoreCase))
                {
                    var patient = new Patient
                    {
                        UserId = user.UserId,
                        FirstName = !string.IsNullOrWhiteSpace(request.FirstName) ? request.FirstName : request.UserName,
                        LastName = request.LastName ?? string.Empty,
                        Email = request.Email,
                        Phone = request.Phone,
                        RegistrationDate = DateTime.UtcNow,
                        IsActive = true
                    };

                    _context.Patients.Add(patient);
                    await _context.SaveChangesAsync();
                    createdPatientId = patient.PatientId;
                }

                await transaction.CommitAsync();

                return Ok(new
                {
                    Message = "User registered successfully",
                    UserId = user.UserId,
                    PatientId = createdPatientId
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { Message = "An error occurred during registration.", Error = ex.Message });
            }
        }

        // LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { Message = "Email and Password are required." });
            }

            var user = await _context.Users
                .Include(x => x.Role)
                    .ThenInclude(x => x!.RolePermissions)
                        .ThenInclude(x => x.Permission)
                .Include(x => x.Doctor)
                .Include(x => x.Patient)
                .Include(x => x.Nurse)
                .FirstOrDefaultAsync(x => x.Email == request.Email);

            if (user == null)
            {
                return Unauthorized(new { Message = "Invalid Email or Password" });
            }

            // Verify password using IPasswordHasher with fallback for legacy plaintext passwords
            bool isPasswordValid = false;
            bool needsRehash = false;

            if (!string.IsNullOrEmpty(user.Password))
            {
                try
                {
                    var verification = _passwordHasher.VerifyHashedPassword(user, user.Password, request.Password);
                    if (verification == PasswordVerificationResult.Success)
                    {
                        isPasswordValid = true;
                    }
                    else if (verification == PasswordVerificationResult.SuccessRehashNeeded)
                    {
                        isPasswordValid = true;
                        needsRehash = true;
                    }
                }
                catch (FormatException)
                {
                    // Stored password is a legacy plaintext password (not base-64 encoded identity hash)
                    isPasswordValid = false;
                }
            }

            // Fallback for legacy unhashed/plaintext passwords from early dev
            if (!isPasswordValid && user.Password == request.Password)
            {
                isPasswordValid = true;
                needsRehash = true;
            }

            if (!isPasswordValid)
            {
                return Unauthorized(new { Message = "Invalid Email or Password" });
            }

            if (needsRehash)
            {
                // Auto-upgrade legacy plaintext or outdated password to secure hash
                user.Password = _passwordHasher.HashPassword(user, request.Password);
                await _context.SaveChangesAsync();
            }

            var token = _jwtService.GenerateToken(user);

            var permissions = user.Role != null && user.Role.RolePermissions != null
                ? user.Role.RolePermissions
                    .Select(x => x.Permission.PermissionName)
                    .ToList()
                : new List<string>();

            var response = new LoginResponseDto
            {
                Token = token,
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role?.RoleName ?? string.Empty,
                Permissions = permissions,
                DoctorId = user.Doctor?.DoctorId,
                PatientId = user.Patient?.PatientId,
                NurseId = user.Nurse?.NurseId
            };

            return Ok(response);
        }
    }
}