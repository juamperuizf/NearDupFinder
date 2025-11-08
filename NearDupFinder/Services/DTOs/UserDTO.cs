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
                EsAdmin = user.IsAdmin(),
                EsSupervisor = user.IsSupervisor()
            };
        }
        public User ToDomain(string password)
        { 
           HashSet<string> roles = new HashSet<string>();
           if (EsAdmin)
           {
               roles.Add(UserRoles.Admin);
           }

           if (EsSupervisor)
           {
               roles.Add(UserRoles.Supervisor);
           }
            return new User(
                Name,
                Surname,
                Email,
                BirthDate,
                password,
                roles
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
                EsAdmin = (u.IsAdmin()),
                EsSupervisor = (u.IsSupervisor())
            }).ToList();
        }
    }
}