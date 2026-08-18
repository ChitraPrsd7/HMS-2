namespace HospitalManagementSystem.DTOs.Room
{
    public class UpdateRoomRequest
    {
        public string? RoomNumber { get; set; }
        public string? RoomType { get; set; }
        public int FloorNumber { get; set; }
        public string? Status { get; set; }
        public int? DepartmentId { get; set; }
    }
}
