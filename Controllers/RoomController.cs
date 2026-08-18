using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs.Room;
using HospitalManagementSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RoomController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public RoomController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
        public async Task<IActionResult> GetRooms()
        {
            var rooms = await _context.Rooms
                .AsNoTracking()
                .Select(r => new RoomResponseDto
                {
                    RoomId = r.RoomId,
                    RoomNumber = r.RoomNumber,
                    RoomType = r.RoomType,
                    FloorNumber = r.FloorNumber,
                    Status = r.Status,
                    DepartmentId = r.DepartmentId
                })
                .ToListAsync();

            return Ok(rooms);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
        public async Task<IActionResult> GetRoom(int id)
        {
            var room = await _context.Rooms
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RoomId == id);

            if (room == null) return NotFound("Room not found.");

            var response = new RoomResponseDto
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                RoomType = room.RoomType,
                FloorNumber = room.FloorNumber,
                Status = room.Status,
                DepartmentId = room.DepartmentId
            };

            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Receptionist")]
        public async Task<IActionResult> AddRoom(CreateRoomRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request.RoomNumber) &&
                await _context.Rooms.AnyAsync(r => r.RoomNumber == request.RoomNumber))
            {
                return Conflict(new { Message = "A room with this room number already exists." });
            }

            if (request.DepartmentId.HasValue)
            {
                var deptExists = await _context.Departments.AnyAsync(d => d.DepartmentId == request.DepartmentId.Value);
                if (!deptExists)
                {
                    return BadRequest(new { Message = "Invalid DepartmentId." });
                }
            }

            var room = new Room
            {
                RoomNumber = request.RoomNumber,
                RoomType = request.RoomType,
                FloorNumber = request.FloorNumber,
                Status = request.Status,
                DepartmentId = request.DepartmentId
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            var response = new RoomResponseDto
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                RoomType = room.RoomType,
                FloorNumber = room.FloorNumber,
                Status = room.Status,
                DepartmentId = room.DepartmentId
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Receptionist")]
        public async Task<IActionResult> UpdateRoom(int id, UpdateRoomRequest request)
        {
            var existingRoom = await _context.Rooms.FindAsync(id);
            if (existingRoom == null)
            {
                return NotFound("Room not found.");
            }

            if (!string.IsNullOrWhiteSpace(request.RoomNumber) &&
                await _context.Rooms.AnyAsync(r => r.RoomNumber == request.RoomNumber && r.RoomId != id))
            {
                return Conflict(new { Message = "A room with this room number already exists." });
            }

            if (request.DepartmentId.HasValue)
            {
                var deptExists = await _context.Departments.AnyAsync(d => d.DepartmentId == request.DepartmentId.Value);
                if (!deptExists)
                {
                    return BadRequest(new { Message = "Invalid DepartmentId." });
                }
                existingRoom.DepartmentId = request.DepartmentId.Value;
            }

            existingRoom.RoomNumber = request.RoomNumber;
            existingRoom.RoomType = request.RoomType;
            existingRoom.FloorNumber = request.FloorNumber;
            existingRoom.Status = request.Status;

            await _context.SaveChangesAsync();

            var response = new RoomResponseDto
            {
                RoomId = existingRoom.RoomId,
                RoomNumber = existingRoom.RoomNumber,
                RoomType = existingRoom.RoomType,
                FloorNumber = existingRoom.FloorNumber,
                Status = existingRoom.Status,
                DepartmentId = existingRoom.DepartmentId
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Receptionist")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
            {
                return NotFound("Room not found.");
            }

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Room deleted successfully." });
        }
    }
}