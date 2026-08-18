using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Model;

public class Room
{
    [Key]
    public int RoomId { get; set; }

    [MaxLength(50)]
    public string? RoomNumber { get; set; }

    [MaxLength(50)]
    public string? RoomType { get; set; }

    public int FloorNumber { get; set; }

    [MaxLength(30)]
    public string? Status { get; set; }

    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
}