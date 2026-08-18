using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Report;
using HospitalManagementSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public ReportController(HospitalDbContext context)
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

        [HttpGet]
        public async Task<IActionResult> GetReports()
        {
            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue)
                {
                    return BadRequest(new { Message = "Patient profile is not linked to this account." });
                }

                var myReports = await _context.Reports
                    .Where(r => r.PatientId == patientId.Value)
                    .Select(r => new ReportResponseDto
                    {
                        ReportId = r.ReportId,
                        PatientId = r.PatientId,
                        PatientName = r.Patient != null ? $"{r.Patient.FirstName} {r.Patient.LastName}".Trim() : null,
                        Title = r.Title ?? string.Empty,
                        Description = r.Description,
                        ReportDate = r.ReportDate
                    })
                    .ToListAsync();

                return Ok(myReports);
            }

            var reports = await _context.Reports
                .Select(r => new ReportResponseDto
                {
                    ReportId = r.ReportId,
                    PatientId = r.PatientId,
                    PatientName = r.Patient != null ? $"{r.Patient.FirstName} {r.Patient.LastName}".Trim() : null,
                    Title = r.Title ?? string.Empty,
                    Description = r.Description,
                    ReportDate = r.ReportDate
                })
                .ToListAsync();

            return Ok(reports);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReport(int id)
        {
            var report = await _context.Reports
                .Include(r => r.Patient)
                .FirstOrDefaultAsync(r => r.ReportId == id);

            if (report == null)
            {
                return NotFound("Report not found.");
            }

            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue || report.PatientId != patientId.Value)
                {
                    return Forbid();
                }
            }

            var response = new ReportResponseDto
            {
                ReportId = report.ReportId,
                PatientId = report.PatientId,
                PatientName = report.Patient != null ? $"{report.Patient.FirstName} {report.Patient.LastName}".Trim() : null,
                Title = report.Title ?? string.Empty,
                Description = report.Description,
                ReportDate = report.ReportDate
            };

            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Doctor,Nurse")]
        public async Task<IActionResult> AddReport(CreateReportRequest request)
        {
            if (!request.PatientId.HasValue || request.PatientId.Value <= 0)
            {
                return BadRequest(new { Message = "PatientId is required." });
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new { Message = "Title is required." });
            }

            var patient = await _context.Patients.FindAsync(request.PatientId.Value);
            if (patient == null)
            {
                return BadRequest(new { Message = "Patient not found." });
            }

            var report = new Report
            {
                PatientId = request.PatientId.Value,
                Title = request.Title,
                Description = request.Description,
                ReportDate = request.ReportDate ?? DateTime.UtcNow
            };

            _context.Reports.Add(report);
            await _context.SaveChangesAsync();

            var response = new ReportResponseDto
            {
                ReportId = report.ReportId,
                PatientId = report.PatientId,
                PatientName = $"{patient.FirstName} {patient.LastName}".Trim(),
                Title = report.Title,
                Description = report.Description,
                ReportDate = report.ReportDate
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> UpdateReport(int id, UpdateReportRequest request)
        {
            var existingReport = await _context.Reports.FindAsync(id);
            if (existingReport == null)
            {
                return NotFound("Report not found.");
            }

            if (request.PatientId.HasValue && request.PatientId.Value > 0)
            {
                var patientExists = await _context.Patients.AnyAsync(p => p.PatientId == request.PatientId.Value);
                if (!patientExists)
                {
                    return BadRequest(new { Message = "Invalid PatientId." });
                }
                existingReport.PatientId = request.PatientId.Value;
            }

            if (!string.IsNullOrWhiteSpace(request.Title))
            {
                existingReport.Title = request.Title;
            }

            existingReport.Description = request.Description;
            if (request.ReportDate.HasValue)
            {
                existingReport.ReportDate = request.ReportDate.Value;
            }

            await _context.SaveChangesAsync();

            var patient = await _context.Patients.FindAsync(existingReport.PatientId);

            var response = new ReportResponseDto
            {
                ReportId = existingReport.ReportId,
                PatientId = existingReport.PatientId,
                PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}".Trim() : null,
                Title = existingReport.Title ?? string.Empty,
                Description = existingReport.Description,
                ReportDate = existingReport.ReportDate
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteReport(int id)
        {
            var report = await _context.Reports.FindAsync(id);
            if (report == null)
            {
                return NotFound("Report not found.");
            }

            _context.Reports.Remove(report);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Report deleted successfully." });
        }
    }
}
