using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Medicine;
using HospitalManagementSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MedicineController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public MedicineController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
        public async Task<IActionResult> GetMedicines()
        {
            var medicines = await _context.Medicines
                .Select(m => new MedicineResponseDto
                {
                    MedicineId = m.MedicineId,
                    MedicineName = m.MedicineName ?? string.Empty,
                    Quantity = m.Quantity,
                    Price = m.Price,
                    Manufacturer = m.Manufacturer
                })
                .ToListAsync();

            return Ok(medicines);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
        public async Task<IActionResult> GetMedicine(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null) return NotFound("Medicine not found.");

            var response = new MedicineResponseDto
            {
                MedicineId = medicine.MedicineId,
                MedicineName = medicine.MedicineName ?? string.Empty,
                Quantity = medicine.Quantity,
                Price = medicine.Price,
                Manufacturer = medicine.Manufacturer
            };

            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> AddMedicine(CreateMedicineRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.MedicineName))
            {
                return BadRequest(new { Message = "Medicine name is required." });
            }

            if (request.Quantity < 0)
            {
                return BadRequest(new { Message = "Medicine quantity cannot be negative." });
            }

            if (request.Price < 0)
            {
                return BadRequest(new { Message = "Medicine price cannot be negative." });
            }

            var medicine = new Medicine
            {
                MedicineName = request.MedicineName,
                Quantity = request.Quantity,
                Price = request.Price,
                Manufacturer = request.Manufacturer
            };

            _context.Medicines.Add(medicine);
            await _context.SaveChangesAsync();

            var response = new MedicineResponseDto
            {
                MedicineId = medicine.MedicineId,
                MedicineName = medicine.MedicineName,
                Quantity = medicine.Quantity,
                Price = medicine.Price,
                Manufacturer = medicine.Manufacturer
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> UpdateMedicine(int id, UpdateMedicineRequest request)
        {
            var existingMedicine = await _context.Medicines.FindAsync(id);

            if (existingMedicine == null)
            {
                return NotFound("Medicine not found.");
            }

            if (request.Quantity < 0)
            {
                return BadRequest(new { Message = "Medicine quantity cannot be negative." });
            }

            if (request.Price < 0)
            {
                return BadRequest(new { Message = "Medicine price cannot be negative." });
            }

            if (!string.IsNullOrWhiteSpace(request.MedicineName))
            {
                existingMedicine.MedicineName = request.MedicineName;
            }

            existingMedicine.Quantity = request.Quantity;
            existingMedicine.Price = request.Price;
            existingMedicine.Manufacturer = request.Manufacturer;

            await _context.SaveChangesAsync();

            var response = new MedicineResponseDto
            {
                MedicineId = existingMedicine.MedicineId,
                MedicineName = existingMedicine.MedicineName ?? string.Empty,
                Quantity = existingMedicine.Quantity,
                Price = existingMedicine.Price,
                Manufacturer = existingMedicine.Manufacturer
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> DeleteMedicine(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);

            if (medicine == null)
            {
                return NotFound("Medicine not found.");
            }

            _context.Medicines.Remove(medicine);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Medicine deleted successfully." });
        }
    }
}