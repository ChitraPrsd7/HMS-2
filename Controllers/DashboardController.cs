using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public DashboardController(HospitalDbContext context)
        {
            _context = context;
        }

        private async Task<int?> GetPatientIdFromClaimsAsync()
        {
            var patientIdClaim = User.FindFirst("PatientId")?.Value;
            if (int.TryParse(patientIdClaim, out int pid)) return pid;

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
            if (int.TryParse(doctorIdClaim, out int did)) return did;

            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (int.TryParse(userIdClaim, out int uid))
            {
                var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == uid);
                if (doctor != null) return doctor.DoctorId;
            }

            return null;
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminDashboard()
        {
            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            var totalPatients = await _context.Patients.CountAsync();
            var totalDoctors = await _context.Doctors.CountAsync();
            var totalNurses = await _context.Nurses.CountAsync();
            var totalDepartments = await _context.Departments.CountAsync();
            var totalRooms = await _context.Rooms.CountAsync();
            var totalMedicines = await _context.Medicines.CountAsync();
            var totalAppointments = await _context.Appointments.CountAsync();

            var appointmentsToday = await _context.Appointments
                .Where(a => a.AppointmentDate >= today && a.AppointmentDate < tomorrow)
                .CountAsync();

            var pendingBills = await _context.Bills
                .Where(b => b.PaymentStatus != "Paid")
                .CountAsync();

            var totalRevenue = await _context.Payments.SumAsync(p => (decimal?)p.Amount) ?? 0m;

            var dashboard = new AdminDashboardDto
            {
                TotalPatients = totalPatients,
                TotalDoctors = totalDoctors,
                TotalNurses = totalNurses,
                TotalDepartments = totalDepartments,
                TotalRooms = totalRooms,
                TotalMedicines = totalMedicines,
                TotalAppointments = totalAppointments,
                AppointmentsToday = appointmentsToday,
                PendingBillsCount = pendingBills,
                TotalRevenue = totalRevenue
            };

            return Ok(dashboard);
        }

        [HttpGet("doctor")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> GetDoctorDashboard()
        {
            int? doctorId = await GetDoctorIdFromClaimsAsync();
            if (!doctorId.HasValue)
            {
                return BadRequest(new { Message = "Doctor profile is not linked to this account." });
            }

            var doctor = await _context.Doctors
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.DoctorId == doctorId.Value);

            if (doctor == null)
            {
                return NotFound("Doctor not found.");
            }

            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            var appointmentsToday = await _context.Appointments
                .Where(a => a.DoctorId == doctorId.Value && a.AppointmentDate >= today && a.AppointmentDate < tomorrow)
                .CountAsync();

            var totalAppointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId.Value)
                .CountAsync();

            var uniquePatients = await _context.Appointments
                .Where(a => a.DoctorId == doctorId.Value)
                .Select(a => a.PatientId)
                .Distinct()
                .CountAsync();

            var dashboard = new DoctorDashboardDto
            {
                DoctorId = doctor.DoctorId,
                DoctorName = $"{doctor.FirstName} {doctor.LastName}".Trim(),
                DepartmentName = doctor.Department?.DepartmentName,
                AppointmentsTodayCount = appointmentsToday,
                TotalAppointmentsCount = totalAppointments,
                UniquePatientsTreatedCount = uniquePatients
            };

            return Ok(dashboard);
        }

        [HttpGet("patient")]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> GetPatientDashboard()
        {
            int? patientId = await GetPatientIdFromClaimsAsync();
            if (!patientId.HasValue)
            {
                return BadRequest(new { Message = "Patient profile is not linked to this account." });
            }

            var patient = await _context.Patients.FindAsync(patientId.Value);
            if (patient == null)
            {
                return NotFound("Patient not found.");
            }

            var now = DateTime.UtcNow;

            var upcomingAppointments = await _context.Appointments
                .Where(a => a.PatientId == patientId.Value && a.AppointmentDate >= now && a.Status != "Cancelled")
                .CountAsync();

            var totalAppointments = await _context.Appointments
                .Where(a => a.PatientId == patientId.Value)
                .CountAsync();

            var reportsCount = await _context.Reports
                .Where(r => r.PatientId == patientId.Value)
                .CountAsync();

            var bills = await _context.Bills
                .Include(b => b.Payments)
                .Where(b => b.PatientId == patientId.Value)
                .ToListAsync();

            var outstandingAmount = bills
                .Sum(b => Math.Max(0m, b.TotalAmount - (b.Payments?.Sum(p => p.Amount) ?? 0m)));

            var dashboard = new PatientDashboardDto
            {
                PatientId = patient.PatientId,
                PatientName = $"{patient.FirstName} {patient.LastName}".Trim(),
                UpcomingAppointmentsCount = upcomingAppointments,
                TotalAppointmentsCount = totalAppointments,
                ReportsCount = reportsCount,
                OutstandingBillsAmount = outstandingAmount,
                TotalBillsCount = bills.Count
            };

            return Ok(dashboard);
        }
    }
}
