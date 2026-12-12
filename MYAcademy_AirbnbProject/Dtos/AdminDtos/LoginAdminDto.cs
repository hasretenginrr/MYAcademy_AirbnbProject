using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.AdminDtos
{
    public class LoginAdminDto
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
