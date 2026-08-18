using HospitalManagementSystem.Model;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HospitalManagementSystem.Services
{
    public class JwtService
    {
        private readonly IConfiguration _configuration;


        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }



        public string GenerateToken(User user)
        {

            var claims = new List<Claim>
            {

                new Claim(
                    ClaimTypes.Name,
                    user.UserName!
                ),


                new Claim(
                    ClaimTypes.Email,
                    user.Email!
                ),


                new Claim(
                    ClaimTypes.Role,
                    user.Role?.RoleName ?? string.Empty
                ),


                new Claim(
                    "UserId",
                    user.UserId.ToString()
                )

            };

            // Add Profile Claims when linked profiles exist
            if (user.Doctor != null)
            {
                claims.Add(new Claim("DoctorId", user.Doctor.DoctorId.ToString()));
            }

            if (user.Patient != null)
            {
                claims.Add(new Claim("PatientId", user.Patient.PatientId.ToString()));
            }

            if (user.Nurse != null)
            {
                claims.Add(new Claim("NurseId", user.Nurse.NurseId.ToString()));
            }



            // Add Permissions into JWT
            if (user.Role != null &&
               user.Role.RolePermissions != null)
            {

                foreach (var rolePermission in user.Role.RolePermissions)
                {

                    claims.Add(
                        new Claim(
                            "Permission",
                            rolePermission.Permission.PermissionName
                        )
                    );

                }

            }




            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!
                )
            );



            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256
                );



            var token = new JwtSecurityToken(

                issuer:
                _configuration["Jwt:Issuer"],


                audience:
                _configuration["Jwt:Audience"],


                claims:
                claims,


                expires:
                DateTime.UtcNow.AddHours(2),


                signingCredentials:
                credentials

            );



            return new JwtSecurityTokenHandler()
                .WriteToken(token);

        }

    }
}