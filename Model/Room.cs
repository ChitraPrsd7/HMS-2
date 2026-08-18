namespace HospitalManagementSystem.Model
{
    public class Room
    {
        public int RoomId { get; set; }

        public string? RoomNumber { get; set; }

        public string? RoomType { get; set; }

        public int FloorNumber { get; set; }

        public string? Status { get; set; }

        // Department FK
        public int? DepartmentId { get; set; }

        // Department relationship
        public Department? Department { get; set; }
    }
}