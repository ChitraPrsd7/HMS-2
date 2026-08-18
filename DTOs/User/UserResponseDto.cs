namespace HospitalManagementSystem.DTOs.User
{
    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string? RoleName { get; set; }

        public int? DoctorId { get; set; }
        public int? PatientId { get; set; }
        public int? NurseId { get; set; }
    }
}
