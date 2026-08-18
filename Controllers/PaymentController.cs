using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Payment;
using HospitalManagementSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public PaymentController(HospitalDbContext context)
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
        public async Task<IActionResult> GetPayments()
        {
            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue)
                {
                    return BadRequest(new { Message = "Patient profile is not linked to this account." });
                }

                var myPayments = await _context.Payments
                    .Include(p => p.Bill)
                    .Where(p => p.Bill != null && p.Bill.PatientId == patientId.Value)
                    .Select(p => new PaymentResponseDto
                    {
                        PaymentId = p.PaymentId,
                        BillId = p.BillId,
                        Amount = p.Amount,
                        PaymentDate = p.PaymentDate,
                        PaymentMethod = p.PaymentMethod
                    })
                    .ToListAsync();

                return Ok(myPayments);
            }

            var payments = await _context.Payments
                .Select(p => new PaymentResponseDto
                {
                    PaymentId = p.PaymentId,
                    BillId = p.BillId,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    PaymentMethod = p.PaymentMethod
                })
                .ToListAsync();

            return Ok(payments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPayment(int id)
        {
            var payment = await _context.Payments.Include(p => p.Bill).FirstOrDefaultAsync(p => p.PaymentId == id);
            if (payment == null)
            {
                return NotFound("Payment not found.");
            }

            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue || payment.Bill == null || payment.Bill.PatientId != patientId.Value)
                {
                    return Forbid();
                }
            }

            var response = new PaymentResponseDto
            {
                PaymentId = payment.PaymentId,
                BillId = payment.BillId,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod
            };

            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Receptionist,Patient")]
        public async Task<IActionResult> AddPayment(CreatePaymentRequest request)
        {
            if (request.Amount <= 0)
            {
                return BadRequest(new { Message = "Payment amount must be greater than zero." });
            }

            var bill = await _context.Bills
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.BillId == request.BillId);

            if (bill == null)
            {
                return BadRequest(new { Message = "Associated bill not found." });
            }

            if (User.IsInRole("Patient"))
            {
                int? patientId = await GetPatientIdFromClaimsAsync();
                if (!patientId.HasValue || bill.PatientId != patientId.Value)
                {
                    return Forbid();
                }
            }

            var paidSoFar = (bill.Payments != null) ? bill.Payments.Sum(p => p.Amount) : 0m;
            var remainingBalance = bill.TotalAmount - paidSoFar;

            if (request.Amount > remainingBalance)
            {
                return BadRequest(new
                {
                    Message = $"Payment amount ({request.Amount:F2}) cannot exceed the remaining bill balance ({remainingBalance:F2})."
                });
            }

            var payment = new Payment
            {
                BillId = request.BillId,
                Amount = request.Amount,
                PaymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "Cash" : request.PaymentMethod,
                PaymentDate = DateTime.UtcNow
            };

            _context.Payments.Add(payment);

            var newTotalPaid = paidSoFar + request.Amount;
            if (newTotalPaid >= bill.TotalAmount)
            {
                bill.PaymentStatus = "Paid";
            }
            else if (newTotalPaid > 0)
            {
                bill.PaymentStatus = "PartiallyPaid";
            }
            else
            {
                bill.PaymentStatus = "Pending";
            }

            await _context.SaveChangesAsync();

            var response = new PaymentResponseDto
            {
                PaymentId = payment.PaymentId,
                BillId = payment.BillId,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Receptionist")]
        public async Task<IActionResult> UpdatePayment(int id, UpdatePaymentRequest request)
        {
            if (request.Amount <= 0)
            {
                return BadRequest(new { Message = "Payment amount must be greater than zero." });
            }

            var existingPayment = await _context.Payments.FindAsync(id);
            if (existingPayment == null)
            {
                return NotFound("Payment not found.");
            }

            var targetBillId = (request.BillId > 0) ? request.BillId : existingPayment.BillId;

            var bill = await _context.Bills
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.BillId == targetBillId);

            if (bill == null)
            {
                return BadRequest(new { Message = "Associated bill not found." });
            }

            var otherPaymentsSum = (bill.Payments != null)
                ? bill.Payments.Where(p => p.PaymentId != id).Sum(p => p.Amount)
                : 0m;

            var remainingBalance = bill.TotalAmount - otherPaymentsSum;

            if (request.Amount > remainingBalance)
            {
                return BadRequest(new
                {
                    Message = $"Updated payment amount ({request.Amount:F2}) cannot exceed remaining bill balance ({remainingBalance:F2})."
                });
            }

            existingPayment.BillId = targetBillId;
            existingPayment.Amount = request.Amount;
            if (!string.IsNullOrWhiteSpace(request.PaymentMethod))
            {
                existingPayment.PaymentMethod = request.PaymentMethod;
            }

            var newTotalPaid = otherPaymentsSum + request.Amount;
            if (newTotalPaid >= bill.TotalAmount)
            {
                bill.PaymentStatus = "Paid";
            }
            else if (newTotalPaid > 0)
            {
                bill.PaymentStatus = "PartiallyPaid";
            }
            else
            {
                bill.PaymentStatus = "Pending";
            }

            await _context.SaveChangesAsync();

            var response = new PaymentResponseDto
            {
                PaymentId = existingPayment.PaymentId,
                BillId = existingPayment.BillId,
                Amount = existingPayment.Amount,
                PaymentDate = existingPayment.PaymentDate,
                PaymentMethod = existingPayment.PaymentMethod
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Receptionist")]
        public async Task<IActionResult> DeletePayment(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null)
            {
                return NotFound("Payment not found.");
            }

            var bill = await _context.Bills
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.BillId == payment.BillId);

            _context.Payments.Remove(payment);

            if (bill != null)
            {
                var remainingPaid = (bill.Payments != null)
                    ? bill.Payments.Where(p => p.PaymentId != id).Sum(p => p.Amount)
                    : 0m;

                if (remainingPaid >= bill.TotalAmount)
                {
                    bill.PaymentStatus = "Paid";
                }
                else if (remainingPaid > 0)
                {
                    bill.PaymentStatus = "PartiallyPaid";
                }
                else
                {
                    bill.PaymentStatus = "Pending";
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new { Message = "Payment deleted successfully." });
        }
    }
}