using Domain;

namespace Services.DTOs
{
    public class UserDto
    {
        public string Name { get; set; } = null!;
        public string Surname { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime BirthDate { get; set; }
        public bool EsAdmin { get; set; }


        public static UserDto ToDto(User user)
        {
            return new UserDto
            {
                Name = user.Name,
                Surname = user.Surname,
                Email = user.Email,
                BirthDate = user.BirthDate,
                EsAdmin = user.UserRole == User.Role.Admin || user.UserRole == User.Role.AdminSupervisor
            };
        }
    }
}