namespace HospitalManagementSystem.DTOs.Auth
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public List<string> Permissions { get; set; } = new();

        public int? DoctorId { get; set; }
        public int? PatientId { get; set; }
        public int? NurseId { get; set; }
    }
}
