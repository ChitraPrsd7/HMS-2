using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Patient;
using HospitalManagementSystem.Model;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly HospitalDbContext _context;
        private readonly PermissionAuthorizationService _permissionService;

        public PatientController(
            HospitalDbContext context,
            PermissionAuthorizationService permissionService)
        {
            _context = context;
            _permissionService = permissionService;
        }

        private async Task<int?> GetPatientIdFromClaimsAsync()
        {
            var patientIdClaim = User.FindFirst("PatientId")?.Value;
            if (int.TryParse(patientIdClaim, out int pid))
            {
                return pid;
            }

            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (int.TryParse(userIdClaim, out int uid))
            {
                var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == uid);
                if (patient != null) return patient.PatientId;
            }

            return null;
        }

        // GET: api/Patient
        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue)
                {
                    return BadRequest(new { Message = "Patient profile is not linked to this account." });
                }

                var myPatients = await _context.Patients
                    .AsNoTracking()
                    .Where(p => p.PatientId == patientId.Value)
                    .Select(p => new PatientResponseDto
                    {
                        PatientId = p.PatientId,
                        UserId = p.UserId,
                        FirstName = p.FirstName,
                        LastName = p.LastName,
                        Gender = p.Gender,
                        Age = p.Age,
                        DateOfBirth = p.DateOfBirth,
                        BloodGroup = p.BloodGroup,
                        Phone = p.Phone,
                        Email = p.Email,
                        Address = p.Address,
                        EmergencyContact = p.EmergencyContact,
                        Allergies = p.Allergies,
                        MedicalHistory = p.MedicalHistory,
                        RegistrationDate = p.RegistrationDate,
                        IsActive = p.IsActive
                    })
                    .ToListAsync();

                return Ok(myPatients);
            }

            if (!_permissionService.HasPermission(User, "Patients") &&
                !User.IsInRole("Admin") && !User.IsInRole("Doctor") &&
                !User.IsInRole("Nurse") && !User.IsInRole("Receptionist"))
            {
                return Forbid();
            }

            var patients = await _context.Patients
                .AsNoTracking()
                .Select(p => new PatientResponseDto
                {
                    PatientId = p.PatientId,
                    UserId = p.UserId,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    Gender = p.Gender,
                    Age = p.Age,
                    DateOfBirth = p.DateOfBirth,
                    BloodGroup = p.BloodGroup,
                    Phone = p.Phone,
                    Email = p.Email,
                    Address = p.Address,
                    EmergencyContact = p.EmergencyContact,
                    Allergies = p.Allergies,
                    MedicalHistory = p.MedicalHistory,
                    RegistrationDate = p.RegistrationDate,
                    IsActive = p.IsActive
                })
                .ToListAsync();

            return Ok(patients);
        }

        // GET: api/Patient/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatient(int id)
        {
            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue || id != patientId.Value)
                {
                    return Forbid();
                }
            }
            else if (!_permissionService.HasPermission(User, "Patients") &&
                     !User.IsInRole("Admin") && !User.IsInRole("Doctor") &&
                     !User.IsInRole("Nurse") && !User.IsInRole("Receptionist"))
            {
                return Forbid();
            }

            var patient = await _context.Patients
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PatientId == id);

            if (patient == null)
            {
                return NotFound("Patient not found.");
            }

            var response = new PatientResponseDto
            {
                PatientId = patient.PatientId,
                UserId = patient.UserId,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                Gender = patient.Gender,
                Age = patient.Age,
                DateOfBirth = patient.DateOfBirth,
                BloodGroup = patient.BloodGroup,
                Phone = patient.Phone,
                Email = patient.Email,
                Address = patient.Address,
                EmergencyContact = patient.EmergencyContact,
                Allergies = patient.Allergies,
                MedicalHistory = patient.MedicalHistory,
                RegistrationDate = patient.RegistrationDate,
                IsActive = patient.IsActive
            };

            return Ok(response);
        }

        // POST: api/Patient
        [HttpPost]
        public async Task<IActionResult> AddPatient(CreatePatientRequest request)
        {
            if (!_permissionService.HasPermission(User, "Patients") &&
                !User.IsInRole("Admin") && !User.IsInRole("Receptionist"))
            {
                return Forbid();
            }

            if (request.UserId.HasValue)
            {
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.UserId == request.UserId.Value);

                if (user == null)
                {
                    return BadRequest(new { Message = "Linked user account not found." });
                }

                if (!string.Equals(user.Role?.RoleName, "Patient", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new { Message = "Linked user must have 'Patient' role." });
                }

                if (await _context.Patients.AnyAsync(p => p.UserId == request.UserId.Value))
                {
                    return BadRequest(new { Message = "User is already linked to another Patient profile." });
                }
            }

            var patient = new Patient
            {
                UserId = request.UserId,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Gender = request.Gender,
                Age = request.Age,
                DateOfBirth = request.DateOfBirth,
                BloodGroup = request.BloodGroup,
                Phone = request.Phone,
                Email = request.Email,
                Address = request.Address,
                EmergencyContact = request.EmergencyContact,
                Allergies = request.Allergies,
                MedicalHistory = request.MedicalHistory,
                RegistrationDate = DateTime.UtcNow,
                IsActive = request.IsActive
            };

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            var response = new PatientResponseDto
            {
                PatientId = patient.PatientId,
                UserId = patient.UserId,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                Gender = patient.Gender,
                Age = patient.Age,
                DateOfBirth = patient.DateOfBirth,
                BloodGroup = patient.BloodGroup,
                Phone = patient.Phone,
                Email = patient.Email,
                Address = patient.Address,
                EmergencyContact = patient.EmergencyContact,
                Allergies = patient.Allergies,
                MedicalHistory = patient.MedicalHistory,
                RegistrationDate = patient.RegistrationDate,
                IsActive = patient.IsActive
            };

            return Ok(response);
        }

        // PUT: api/Patient/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, UpdatePatientRequest request)
        {
            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue || id != patientId.Value)
                {
                    return Forbid();
                }
            }
            else if (!_permissionService.HasPermission(User, "Patients") &&
                     !User.IsInRole("Admin") && !User.IsInRole("Receptionist"))
            {
                return Forbid();
            }

            var existingPatient = await _context.Patients.FindAsync(id);
            if (existingPatient == null)
            {
                return NotFound("Patient not found.");
            }

            if (request.UserId.HasValue && request.UserId != existingPatient.UserId)
            {
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.UserId == request.UserId.Value);

                if (user == null)
                {
                    return BadRequest(new { Message = "Linked user account not found." });
                }

                if (!string.Equals(user.Role?.RoleName, "Patient", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new { Message = "Linked user must have 'Patient' role." });
                }

                if (await _context.Patients.AnyAsync(p => p.UserId == request.UserId.Value && p.PatientId != id))
                {
                    return BadRequest(new { Message = "User is already linked to another Patient profile." });
                }
            }

            existingPatient.FirstName = request.FirstName;
            existingPatient.LastName = request.LastName;
            existingPatient.Gender = request.Gender;
            existingPatient.Age = request.Age;
            existingPatient.DateOfBirth = request.DateOfBirth;
            existingPatient.BloodGroup = request.BloodGroup;
            existingPatient.Phone = request.Phone;
            existingPatient.Email = request.Email;
            existingPatient.Address = request.Address;
            existingPatient.EmergencyContact = request.EmergencyContact;
            existingPatient.Allergies = request.Allergies;
            existingPatient.MedicalHistory = request.MedicalHistory;
            existingPatient.IsActive = request.IsActive;
            if (request.UserId.HasValue) existingPatient.UserId = request.UserId;

            await _context.SaveChangesAsync();

            var response = new PatientResponseDto
            {
                PatientId = existingPatient.PatientId,
                UserId = existingPatient.UserId,
                FirstName = existingPatient.FirstName,
                LastName = existingPatient.LastName,
                Gender = existingPatient.Gender,
                Age = existingPatient.Age,
                DateOfBirth = existingPatient.DateOfBirth,
                BloodGroup = existingPatient.BloodGroup,
                Phone = existingPatient.Phone,
                Email = existingPatient.Email,
                Address = existingPatient.Address,
                EmergencyContact = existingPatient.EmergencyContact,
                Allergies = existingPatient.Allergies,
                MedicalHistory = existingPatient.MedicalHistory,
                RegistrationDate = existingPatient.RegistrationDate,
                IsActive = existingPatient.IsActive
            };

            return Ok(response);
        }

        // DELETE: api/Patient/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            if (!_permissionService.HasPermission(User, "Patients") &&
                !User.IsInRole("Admin") && !User.IsInRole("Receptionist"))
            {
                return Forbid();
            }

            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return NotFound("Patient not found.");
            }

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Patient deleted successfully" });
        }
    }
}