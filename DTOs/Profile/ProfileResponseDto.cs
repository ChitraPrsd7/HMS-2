namespace HospitalManagementSystem.DTOs.Profile
{
    public class ProfileResponseDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string? Role { get; set; }

        public int? DoctorId { get; set; }
        public int? PatientId { get; set; }
        public int? NurseId { get; set; }
    }
}
