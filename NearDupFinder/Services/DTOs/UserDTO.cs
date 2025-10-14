using System.ComponentModel.DataAnnotations;
using Domain;

namespace Services.DTOs
{
    public class UserDto
    {
        [Required(ErrorMessage = "The name is required")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "The surname is required")]
        public string Surname { get; set; } = null!;

        [Required(ErrorMessage = "The Email is required")]
        [EmailAddress(ErrorMessage = "The Email is not valid")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Birthdate is required")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Should indicate if it is admin")]
        public bool EsAdmin { get; set; }

        [Required(ErrorMessage = "Should indicate if it is supervisor")]
        public bool EsSupervisor { get; set; }

        public static UserDto ToDto(User user)
        {
            return new UserDto
            {
                Name = user.Name,
                Surname = user.Surname,
                Email = user.Email,
                BirthDate = user.BirthDate,
                EsAdmin = user.UserRole == User.Role.Admin || user.UserRole == User.Role.AdminSupervisor,
                EsSupervisor = user.UserRole == User.Role.Supervisor || user.UserRole == User.Role.AdminSupervisor
            };
        }
        public User ToDomain(string password)
        {
            User.Role role;

            if (EsAdmin && EsSupervisor)
                role = User.Role.AdminSupervisor;
            else if (EsAdmin)
                role = User.Role.Admin;
            else
                role = User.Role.Supervisor;

            return new User(
                Name,
                Surname,
                Email,
                BirthDate,
                password,
                role
            );
        }
        public static List<UserDto> GetAllUserDto(List<User> users)
        {
            return users.Select(u => new UserDto
            {
                Name = u.Name,
                Surname = u.Surname,
                Email = u.Email,
                BirthDate = u.BirthDate,
                EsAdmin = (u.UserRole == User.Role.Admin || u.UserRole == User.Role.AdminSupervisor),
                EsSupervisor = (u.UserRole == User.Role.Supervisor || u.UserRole == User.Role.AdminSupervisor)
            }).ToList();
        }
    }
}