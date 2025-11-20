using Services.Audit;

namespace Services;
using Repository.Interfaces; 
using Services.DTOs;
using Domain;

public class UserService
{
    private readonly IUserRepository _repository;
    private readonly AuditService _auditService;
    
    public UserService(IUserRepository repository, AuditService auditService)
    {
        if (repository == null)
            throw new ArgumentException("Repository cant be null.");

        _repository = repository;
        _auditService = auditService;
    }

    
    
    public User CreateUser(UserDto dto, string password, string actingUserEmail)
    {
        User actingUser = SearchUser(actingUserEmail);
        ValidateAdminPrivileges(actingUser, "create user");
        
        User user = dto.ToDomain(password);
        User newUser = new User(user.Name, user.Surname, user.Email, user.BirthDate, password, user.Roles);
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
        ValidateAdminPrivileges(actingUser, "edit user");

        var existingUser = GetExistingUser(dto);

        EnsureAdminRoleIsNotRemoved(existingUser, dto);
        UpdateUserFields(existingUser, dto, password, passwordChanged);
        _repository.UpdateUser(existingUser);
        
        _auditService.Log( actingUserEmail,"Edited user", $"Edited user '{dto.Email}'.");

        return existingUser;
    }

    private void ValidateLastAdmin(User user)
    {
        var allUsers = GetAll().ToList();
        int adminCount = allUsers.Count(u => u.IsAdmin());
        int totalUsers = allUsers.Count;
        if (totalUsers == 1)
        {
            throw new InvalidOperationException("Can not eliminate the last admin registrated.");
        }
        if (user.IsAdmin() && adminCount == 1)
        {
            throw new InvalidOperationException("Can not eliminate the last admin registrated.");
        }
    }
    
    public void DeleteUser(string email,string actingUserEmail)
    {
        var actingUser = SearchUser(actingUserEmail);
        ValidateAdminPrivileges(actingUser, "elminate user");
        
        User user = ValidateReturnUserExistsWithEmail(email);
       ValidateLastAdmin(user);
       
        _repository.DeleteUser(user);

    }
    
    public User Login(string email, string password, bool checkedChangePassword)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Email and password are required.");
        
        User user = SearchUser(email)
           ?? throw new ArgumentException("User not found.");

        if (user.Password != User.HashPassword(password))
            throw new UnauthorizedAccessException("Incorrect password.");
        
        if (user.MustChangePassword && !checkedChangePassword)
            throw new UnauthorizedAccessException("Should change password before accesing system.");
        
        return user;
    }
    public void ChangePassword(string email, string newPassword, string confirmPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            throw new ArgumentException("Should add new password in both fields.");
        
        if (newPassword != confirmPassword)
            throw new ArgumentException("Passwords do not match.");

        User user = SearchUser(email);
        user.ChangePassword(newPassword);
        _repository.UpdateUser(user);

    }
    
    public List<UserDto> GetAllUserDto()
    {
        return UserDto.GetAllUserDto(GetAll());
    }
    
    public List<User> GetAll()
    {
        return _repository.GetUsers();
    }
    
    private void ValidateAdminPrivileges(User actingUser, string action)
    {
        if (!actingUser.IsAdmin())
            throw new UnauthorizedAccessException($"Only a admin can {action}.");
    }
    
    private void ValidateNullUser(User user)
    {
        if (user == null)
            throw new ArgumentException("User cant be null.");
    }
    
    private void ValidateDuplicateUser(User user)
    {
        User userNull = SearchUser(user.Email);
        
        if (userNull != null)
            throw new ArgumentException("User already in database.");
    }
    
    private User ValidateReturnUserExistsWithEmail(string email)
    {
        User user = SearchUser(email)
                    ?? throw new ArgumentException("No user with that email exists.");
        
        return user;   
    }
    
    private User GetExistingUser(UserDto dto)
    {
        var existingUser = SearchUser(dto.Email)
            ?? throw new ArgumentException("User to edit not found.");
        
        return existingUser;
    }
    
    private void EnsureAdminRoleIsNotRemoved(User existingUser, UserDto dto)
    {
        bool isAdmin = existingUser.IsAdmin();
        if (!isAdmin) return;

        int totalAdmins = GetAdminCount();

        bool isRemovingAdminRole = !dto.IsAdmin;
        if (totalAdmins == 1 && isRemovingAdminRole)
            throw new InvalidOperationException("Cant take away last admin role.");
    }
    
    private int GetAdminCount()
    {
        return GetAll()
            .Count(u => u.IsAdmin());
    }
    
    private static void UpdateUserFields(User existingUser, UserDto dto, string password, bool passwordChanged)
    {
        existingUser.UpdateUser(dto.Name, dto.Surname, dto.BirthDate, password, passwordChanged, dto.IsAdmin, dto.IsSupervisor, dto.IsOperator);
    }
    
    public User SearchUser(string email)
    {
        return _repository.SearchUser(email);
    }

    public void CreateFirstUser(string name, string surname, string email, DateTime birthDate, string password)
    {
        HashSet<string> roles = new HashSet<string> { UserRoles.Admin };
        User user = new User(name, surname, email, birthDate, password, roles);
        
        AddUser(user);
    }
    
    public List<NotificationDto> GetNotificationsForUser(string email)
    {
        var user = SearchUser(email)
                   ?? throw new ArgumentException("User not found.");

        return NotificationDto.GetAllNotificationDto(user.Notifications);
    }
    
    public void MarkNotificationAsRead(int notificationId, string email)
    {
        var user = SearchUser(email)
                   ?? throw new ArgumentException("User not found.");

        var notif = user.Notifications.FirstOrDefault(n => n.Id == notificationId)
                    ?? throw new ArgumentException("Notification not found.");

        notif.MarkAsRead();
        _repository.UpdateUser(user);
    }

    public bool HasUserChangedPassword(string email)
    {
        User user = SearchUser(email);
        if (user.MustChangePassword)
        {
            return false;
        }
        
        return true;
    }
    
}