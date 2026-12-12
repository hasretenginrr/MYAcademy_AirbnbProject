namespace MYAcademy_AirbnbProject.Dtos.AppUserDtos
{
    public class CreateAppUserDto
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Country { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
