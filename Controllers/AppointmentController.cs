using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Appointment;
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
    public class AppointmentController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public AppointmentController(HospitalDbContext context)
        {
            _context = context;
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

        private async Task<int?> GetDoctorIdFromClaimsAsync()
        {
            var doctorIdClaim = User.FindFirst("DoctorId")?.Value;
            if (int.TryParse(doctorIdClaim, out int did))
            {
                return did;
            }

            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (int.TryParse(userIdClaim, out int uid))
            {
                var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == uid);
                if (doctor != null) return doctor.DoctorId;
            }

            return null;
        }

        // =====================================================
        // GET ALL APPOINTMENTS
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> GetAppointments()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (role == "Patient")
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue)
                {
                    return BadRequest(new { Message = "Patient profile is not linked to this account." });
                }

                var patientAppointments = await _context.Appointments
                    .Where(a => a.PatientId == patientId.Value)
                    .Select(a => new AppointmentResponseDto
                    {
                        AppointmentId = a.AppointmentId,
                        PatientId = a.PatientId,
                        DoctorId = a.DoctorId,
                        DepartmentId = a.DepartmentId,
                        AppointmentDate = a.AppointmentDate,
                        Status = a.Status ?? "Scheduled",

                        PatientName =
                            (a.Patient!.FirstName ?? "") +
                            " " +
                            (a.Patient.LastName ?? ""),

                        DoctorName =
                            (a.Doctor!.FirstName ?? "") +
                            " " +
                            (a.Doctor.LastName ?? ""),

                        DepartmentName = a.Department!.DepartmentName
                    })
                    .ToListAsync();

                return Ok(patientAppointments);
            }

            if (role == "Doctor")
            {
                int? doctorId = await GetDoctorIdFromClaimsAsync();
                if (!doctorId.HasValue)
                {
                    return BadRequest(new { Message = "Doctor profile is not linked to this account." });
                }

                var doctorAppointments = await _context.Appointments
                    .Where(a => a.DoctorId == doctorId.Value)
                    .Select(a => new AppointmentResponseDto
                    {
                        AppointmentId = a.AppointmentId,
                        PatientId = a.PatientId,
                        DoctorId = a.DoctorId,
                        DepartmentId = a.DepartmentId,
                        AppointmentDate = a.AppointmentDate,
                        Status = a.Status ?? "Scheduled",

                        PatientName =
                            (a.Patient!.FirstName ?? "") +
                            " " +
                            (a.Patient.LastName ?? ""),

                        DoctorName =
                            (a.Doctor!.FirstName ?? "") +
                            " " +
                            (a.Doctor.LastName ?? ""),

                        DepartmentName = a.Department!.DepartmentName
                    })
                    .ToListAsync();

                return Ok(doctorAppointments);
            }

            // Other hospital staff (Admin / Nurse / Receptionist) can see all appointments
            var appointments = await _context.Appointments
                .Select(a => new AppointmentResponseDto
                {
                    AppointmentId = a.AppointmentId,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    DepartmentId = a.DepartmentId,
                    AppointmentDate = a.AppointmentDate,
                    Status = a.Status ?? "Scheduled",

                    PatientName =
                        (a.Patient!.FirstName ?? "") +
                        " " +
                        (a.Patient.LastName ?? ""),

                    DoctorName =
                        (a.Doctor!.FirstName ?? "") +
                        " " +
                        (a.Doctor.LastName ?? ""),

                    DepartmentName = a.Department!.DepartmentName
                })
                .ToListAsync();

            return Ok(appointments);
        }

        // =====================================================
        // GET APPOINTMENT BY ID
        // =====================================================

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAppointment(int id)
        {
            var appointment = await _context.Appointments
                .Where(a => a.AppointmentId == id)
                .Select(a => new AppointmentResponseDto
                {
                    AppointmentId = a.AppointmentId,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    DepartmentId = a.DepartmentId,
                    AppointmentDate = a.AppointmentDate,
                    Status = a.Status ?? "Scheduled",

                    PatientName =
                        (a.Patient!.FirstName ?? "") +
                        " " +
                        (a.Patient.LastName ?? ""),

                    DoctorName =
                        (a.Doctor!.FirstName ?? "") +
                        " " +
                        (a.Doctor.LastName ?? ""),

                    DepartmentName = a.Department!.DepartmentName
                })
                .FirstOrDefaultAsync();

            if (appointment == null)
            {
                return NotFound("Appointment not found.");
            }

            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue || appointment.PatientId != patientId.Value)
                {
                    return Forbid();
                }
            }

            if (User.IsInRole("Doctor"))
            {
                int? doctorId = await GetDoctorIdFromClaimsAsync();
                if (!doctorId.HasValue || appointment.DoctorId != doctorId.Value)
                {
                    return Forbid();
                }
            }

            return Ok(appointment);
        }

        // =====================================================
        // CREATE APPOINTMENT
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> AddAppointment(CreateAppointmentRequest request)
        {
            int targetPatientId;

            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue)
                {
                    return BadRequest(new { Message = "Patient profile is not linked to this account." });
                }

                // Authoritative identity override for logged-in Patient
                targetPatientId = patientId.Value;
            }
            else
            {
                if (!request.PatientId.HasValue || request.PatientId.Value <= 0)
                {
                    return BadRequest(new { Message = "PatientId is required." });
                }
                targetPatientId = request.PatientId.Value;
            }

            if (request.DoctorId <= 0)
            {
                return BadRequest(new { Message = "DoctorId is required." });
            }

            if (request.DepartmentId <= 0)
            {
                return BadRequest(new { Message = "DepartmentId is required." });
            }

            // Check patient
            var patient = await _context.Patients.FindAsync(targetPatientId);
            if (patient == null)
            {
                return BadRequest(new { Message = "Patient not found." });
            }

            if (!patient.IsActive)
            {
                return BadRequest(new { Message = "Cannot schedule an appointment for an inactive patient." });
            }

            // Check doctor
            var doctor = await _context.Doctors.FindAsync(request.DoctorId);
            if (doctor == null)
            {
                return BadRequest(new { Message = "Doctor not found." });
            }

            // Check department
            var department = await _context.Departments.FindAsync(request.DepartmentId);
            if (department == null)
            {
                return BadRequest(new { Message = "Department not found." });
            }

            if (doctor.DepartmentId.HasValue && doctor.DepartmentId.Value != request.DepartmentId)
            {
                return BadRequest(new { Message = "The selected doctor does not belong to the chosen department." });
            }

            // Check for double booking conflict
            var isConflicted = await _context.Appointments.AnyAsync(a =>
                a.DoctorId == request.DoctorId &&
                a.AppointmentDate == request.AppointmentDate &&
                a.Status != "Cancelled");

            if (isConflicted)
            {
                return Conflict(new { Message = "Doctor is already booked for an appointment at the requested date and time." });
            }

            var appointment = new Appointment
            {
                PatientId = targetPatientId,
                DoctorId = request.DoctorId,
                DepartmentId = request.DepartmentId,
                AppointmentDate = request.AppointmentDate,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "Scheduled" : request.Status
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            var response = new AppointmentResponseDto
            {
                AppointmentId = appointment.AppointmentId,
                PatientId = appointment.PatientId,
                PatientName = $"{patient.FirstName} {patient.LastName}".Trim(),
                DoctorId = appointment.DoctorId,
                DoctorName = $"{doctor.FirstName} {doctor.LastName}".Trim(),
                DepartmentId = appointment.DepartmentId,
                DepartmentName = department.DepartmentName,
                AppointmentDate = appointment.AppointmentDate,
                Status = appointment.Status ?? "Scheduled"
            };

            return Ok(response);
        }

        // =====================================================
        // UPDATE APPOINTMENT
        // =====================================================

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAppointment(int id, UpdateAppointmentRequest request)
        {
            var existingAppointment = await _context.Appointments.FindAsync(id);

            if (existingAppointment == null)
            {
                return NotFound("Appointment not found.");
            }

            int targetPatientId;

            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue || existingAppointment.PatientId != patientId.Value)
                {
                    return Forbid();
                }

                targetPatientId = patientId.Value;
            }
            else
            {
                targetPatientId = (request.PatientId.HasValue && request.PatientId.Value > 0)
                    ? request.PatientId.Value
                    : existingAppointment.PatientId;
            }

            // Check patient
            var patient = await _context.Patients.FindAsync(targetPatientId);
            if (patient == null)
            {
                return BadRequest(new { Message = "Patient not found." });
            }

            if (!patient.IsActive)
            {
                return BadRequest(new { Message = "Cannot update an appointment for an inactive patient." });
            }

            // Check doctor
            var doctor = await _context.Doctors.FindAsync(request.DoctorId);
            if (doctor == null)
            {
                return BadRequest(new { Message = "Doctor not found." });
            }

            // Check department
            var department = await _context.Departments.FindAsync(request.DepartmentId);
            if (department == null)
            {
                return BadRequest(new { Message = "Department not found." });
            }

            if (doctor.DepartmentId.HasValue && doctor.DepartmentId.Value != request.DepartmentId)
            {
                return BadRequest(new { Message = "The selected doctor does not belong to the chosen department." });
            }

            // Check conflict for new time slot if changed
            if (existingAppointment.DoctorId != request.DoctorId || existingAppointment.AppointmentDate != request.AppointmentDate)
            {
                var isConflicted = await _context.Appointments.AnyAsync(a =>
                    a.AppointmentId != id &&
                    a.DoctorId == request.DoctorId &&
                    a.AppointmentDate == request.AppointmentDate &&
                    a.Status != "Cancelled");

                if (isConflicted)
                {
                    return Conflict(new { Message = "Doctor is already booked for another appointment at this date and time." });
                }
            }

            existingAppointment.PatientId = targetPatientId;
            existingAppointment.DoctorId = request.DoctorId;
            existingAppointment.DepartmentId = request.DepartmentId;
            existingAppointment.AppointmentDate = request.AppointmentDate;
            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                existingAppointment.Status = request.Status;
            }

            await _context.SaveChangesAsync();

            var response = new AppointmentResponseDto
            {
                AppointmentId = existingAppointment.AppointmentId,
                PatientId = existingAppointment.PatientId,
                PatientName = $"{patient.FirstName} {patient.LastName}".Trim(),
                DoctorId = existingAppointment.DoctorId,
                DoctorName = $"{doctor.FirstName} {doctor.LastName}".Trim(),
                DepartmentId = existingAppointment.DepartmentId,
                DepartmentName = department.DepartmentName,
                AppointmentDate = existingAppointment.AppointmentDate,
                Status = existingAppointment.Status ?? "Scheduled"
            };

            return Ok(response);
        }

        // =====================================================
        // DELETE APPOINTMENT
        // =====================================================

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null)
            {
                return NotFound("Appointment not found.");
            }

            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue || appointment.PatientId != patientId.Value)
                {
                    return Forbid();
                }
            }

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Appointment deleted successfully." });
        }
    }
}