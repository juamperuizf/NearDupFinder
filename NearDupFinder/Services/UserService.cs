using Services.Audit;

namespace Services;
using Repository.Interfaces; 
using Services.DTOs;
using Domain;

public class UserService
{
    private readonly IUserList _repository;
    private readonly AuditService _auditService;


    public UserService(IUserList repository, AuditService auditService)
    {
        if (repository == null)
            throw new ArgumentException("El repositorio no puede ser nulo");

        _repository = repository;
        _auditService = auditService;
    }

    
    
    public User CreateUser(UserDto dto, string password, string actingUserEmail)
    {
        User actingUser = SearchUser(actingUserEmail);
        ValidateAdminPrivileges(actingUser, "crear usuarios");
        
        User user = dto.ToDomain(password);
        User newUser = new User(user.Name, user.Surname, user.Email, user.BirthDate, password, user.UserRole);
        AddUser(newUser);
        
        _auditService.Log(
            actingUserEmail,
            "Created user",
            $"Created user '{newUser.Email}'."
        );
        
        return newUser;
    }

    public void AddUser(User user)
    {
        ValidateNullUser(user);
        ValidateDuplicateUser(user);
        _repository.AddUser(user);
    }
    
    public User EditUser(UserDto dto, string password, bool passwordChanged, string actingUserEmail)
    {
        var actingUser = SearchUser(actingUserEmail);
        ValidateAdminPrivileges(actingUser, "editar usuarios");

        var existingUser = GetExistingUser(dto);

        EnsureAdminRoleIsNotRemoved(existingUser, dto);
        UpdateUserFields(existingUser, dto, password, passwordChanged);

        
        _auditService.Log( actingUserEmail,"Edited user", $"Edited user '{dto.Email}'.");

        return existingUser;
    }

    private void ValidateLastAdmin(User user)
    {
        var allUsers = _repository.GetAll().ToList();
        int adminCount = allUsers.Count(u => u.UserRole == User.Role.AdminSupervisor);
        int totalUsers = allUsers.Count;
        if (totalUsers == 1)
        {
            throw new InvalidOperationException("No se puede eliminar el último usuario de la aplicación.");
        }
        if (user.UserRole == User.Role.AdminSupervisor && adminCount == 1)
        {
            throw new InvalidOperationException("No se puede eliminar el último administrador.");
        }
    }
    public void DeleteUser(string email,string actingUserEmail)
    {
        var actingUser = SearchUser(actingUserEmail);
        ValidateAdminPrivileges(actingUser, "eliminar usuarios");
        
        User user = ValidateReturnUserExistsWithEmail(email);
       ValidateLastAdmin(user);
       
        _repository.DeleteUser(user);

    }
    
    
    
    public User Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Email y contraseña son requeridos");
        
        User user = SearchUser(email)
           ?? throw new ArgumentException("Usuario no encontrado");

        if (user.Password != User.HashPassword(password))
            throw new UnauthorizedAccessException("Contraseña incorrecta");
        
        if (user.MustChangePassword)
            throw new UnauthorizedAccessException("Debe cambiar la contraseña antes de ingresar");
        
        return user;
    }
    public void ChangePassword(string email, string newPassword, string confirmPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            throw new ArgumentException("Debe ingresar la nueva contraseña en ambos campos");
        
        if (newPassword != confirmPassword)
            throw new ArgumentException("Las nuevas contraseñas no coinciden");

        User user = SearchUser(email);
        user.Password = newPassword;
        user.MustChangePassword = false;
    }
    
    
    
    public List<UserDto> GetAllUserDto()
    {
        return UserDto.GetAllUserDto(_repository.GetAll());
    }
    public List<User> GetAll()
    {
        return _repository.GetAll();
    }

    
    
    private void ValidateAdminPrivileges(User actingUser, string action)
    {
        if (actingUser.UserRole != User.Role.Admin && actingUser.UserRole != User.Role.AdminSupervisor)
            throw new UnauthorizedAccessException($"Solo un admin puede {action}");
    }
    private void ValidateNullUser(User user)
    {
        if (user == null)
            throw new ArgumentException("El user no puede ser nulo");
    }
    private void ValidateDuplicateUser(User user)
    {
        User userNull = SearchUser(user.Email);
        
        if (userNull != null)
            throw new ArgumentException("El user ya fue agregado a la lista");
    }
    private User ValidateReturnUserExistsWithEmail(string email)
    {
        User user = SearchUser(email)
                    ?? throw new ArgumentException("No existe un user con el Email especificado");
        
        return user;   
    }
    private User GetExistingUser(UserDto dto)
    {
        var existingUser = SearchUser(dto.Email)
            ?? throw new ArgumentException("No se encontró el usuario a editar");
        
        return existingUser;
    }
    private void EnsureAdminRoleIsNotRemoved(User existingUser, UserDto dto)
    {
        bool isAdmin = existingUser.UserRole == User.Role.Admin || existingUser.UserRole == User.Role.AdminSupervisor;
        if (!isAdmin) return;

        int totalAdmins = GetAdminCount();

        bool isRemovingAdminRole = !dto.EsAdmin;
        if (totalAdmins == 1 && isRemovingAdminRole)
            throw new InvalidOperationException("No se puede cambiar el rol del último admin a supervisor");
    }
    private int GetAdminCount()
    {
        return _repository
            .GetAll()
            .Count(u => u.UserRole == User.Role.Admin || u.UserRole == User.Role.AdminSupervisor);
    }
    private static void UpdateUserFields(User existingUser, UserDto dto, string password, bool passwordChanged)
    {
        existingUser.Name = dto.Name;
        existingUser.Surname = dto.Surname;
        existingUser.BirthDate = dto.BirthDate;

        if (passwordChanged)
        {
            existingUser.Password = password;
            existingUser.MustChangePassword = true;
        }

        existingUser.UserRole = dto.EsAdmin
            ? (existingUser.UserRole == User.Role.AdminSupervisor ? User.Role.AdminSupervisor : User.Role.Admin)
            : User.Role.Supervisor;
    }
    public User SearchUser(string email)
    {
        return _repository.SearchUser(email);
    }

    public void CreateFirstUser(string name, string surname, string email, DateTime birthDate, string password)
    {
        User user = new User(name, surname, email, birthDate, password, User.Role.AdminSupervisor);
        AddUser(user);
    }
    
}