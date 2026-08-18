using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Bill;
using HospitalManagementSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BillController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public BillController(HospitalDbContext context)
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

        [HttpGet]
        public async Task<IActionResult> GetBills()
        {
            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue)
                {
                    return BadRequest(new { Message = "Patient profile is not linked to this account." });
                }

                var myBills = await _context.Bills
                    .Where(b => b.PatientId == patientId.Value)
                    .Select(b => new BillResponseDto
                    {
                        BillId = b.BillId,
                        PatientId = b.PatientId,
                        TotalAmount = b.TotalAmount,
                        BillDate = b.BillDate,
                        PaymentStatus = b.PaymentStatus
                    })
                    .ToListAsync();

                return Ok(myBills);
            }

            var bills = await _context.Bills
                .Select(b => new BillResponseDto
                {
                    BillId = b.BillId,
                    PatientId = b.PatientId,
                    TotalAmount = b.TotalAmount,
                    BillDate = b.BillDate,
                    PaymentStatus = b.PaymentStatus
                })
                .ToListAsync();

            return Ok(bills);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBill(int id)
        {
            var bill = await _context.Bills.FindAsync(id);
            if (bill == null)
            {
                return NotFound("Bill not found.");
            }

            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue || bill.PatientId != patientId.Value)
                {
                    return Forbid();
                }
            }

            var response = new BillResponseDto
            {
                BillId = bill.BillId,
                PatientId = bill.PatientId,
                TotalAmount = bill.TotalAmount,
                BillDate = bill.BillDate,
                PaymentStatus = bill.PaymentStatus
            };

            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Receptionist")]
        public async Task<IActionResult> AddBill(CreateBillRequest request)
        {
            if (request.TotalAmount <= 0)
            {
                return BadRequest(new { Message = "Bill total amount must be greater than zero." });
            }

            var patientExists = await _context.Patients.AnyAsync(p => p.PatientId == request.PatientId);
            if (!patientExists)
            {
                return BadRequest(new { Message = "Invalid PatientId." });
            }

            var bill = new Bill
            {
                PatientId = request.PatientId,
                TotalAmount = request.TotalAmount,
                BillDate = request.BillDate ?? DateTime.UtcNow,
                PaymentStatus = string.IsNullOrWhiteSpace(request.PaymentStatus) ? "Pending" : request.PaymentStatus
            };

            _context.Bills.Add(bill);
            await _context.SaveChangesAsync();

            var response = new BillResponseDto
            {
                BillId = bill.BillId,
                PatientId = bill.PatientId,
                TotalAmount = bill.TotalAmount,
                BillDate = bill.BillDate,
                PaymentStatus = bill.PaymentStatus
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Receptionist")]
        public async Task<IActionResult> UpdateBill(int id, UpdateBillRequest request)
        {
            if (request.TotalAmount <= 0)
            {
                return BadRequest(new { Message = "Bill total amount must be greater than zero." });
            }

            var existingBill = await _context.Bills
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.BillId == id);

            if (existingBill == null)
            {
                return NotFound("Bill not found.");
            }

            if (request.PatientId > 0 && request.PatientId != existingBill.PatientId)
            {
                var patientExists = await _context.Patients.AnyAsync(p => p.PatientId == request.PatientId);
                if (!patientExists)
                {
                    return BadRequest(new { Message = "Invalid PatientId." });
                }
                existingBill.PatientId = request.PatientId;
            }

            existingBill.TotalAmount = request.TotalAmount;
            if (request.BillDate.HasValue)
            {
                existingBill.BillDate = request.BillDate.Value;
            }

            var totalPaid = (existingBill.Payments != null) ? existingBill.Payments.Sum(p => p.Amount) : 0m;
            if (totalPaid >= existingBill.TotalAmount)
            {
                existingBill.PaymentStatus = "Paid";
            }
            else if (totalPaid > 0)
            {
                existingBill.PaymentStatus = "PartiallyPaid";
            }
            else if (!string.IsNullOrWhiteSpace(request.PaymentStatus))
            {
                existingBill.PaymentStatus = request.PaymentStatus;
            }

            await _context.SaveChangesAsync();

            var response = new BillResponseDto
            {
                BillId = existingBill.BillId,
                PatientId = existingBill.PatientId,
                TotalAmount = existingBill.TotalAmount,
                BillDate = existingBill.BillDate,
                PaymentStatus = existingBill.PaymentStatus
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Receptionist")]
        public async Task<IActionResult> DeleteBill(int id)
        {
            var bill = await _context.Bills
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.BillId == id);

            if (bill == null)
            {
                return NotFound("Bill not found.");
            }

            if (bill.Payments != null && bill.Payments.Any())
            {
                return BadRequest(new { Message = "Cannot delete a bill that has associated payment records." });
            }

            _context.Bills.Remove(bill);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Bill deleted successfully." });
        }
    }
}