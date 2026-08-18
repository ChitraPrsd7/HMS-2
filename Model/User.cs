using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Model
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public int RoleId { get; set; }

        // Role
        public Role? Role { get; set; }

        // Profiles
        public Patient? Patient { get; set; }

        public Doctor? Doctor { get; set; }

        public Nurse? Nurse { get; set; }
    }
}