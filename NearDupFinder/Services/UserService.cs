using Services.Audit;

namespace Services;
using Repository.Interfaces; 
using Services.DTOs;
using Domain;

public class UserService
{
    private readonly IUserList _userList;
    private readonly AuditService _auditService;

    public UserService(IUserList userList, AuditService auditService)
    {
        if (userList == null)
        {
            throw new ArgumentException("Repository can't be null");
        }

        _userList = userList;
        _auditService = auditService;
    }
    
    private void ValidateNullUser(User user)
    {
        if (user == null)
        {
            throw new ArgumentException("User can't be null");
        }
    }

    private void ValidateDuplicateUser(User user)
    {
        User userNull = SearchUser(user.Email);
        if (userNull != null)
        {
            throw new ArgumentException("User already added");
        }
    }
    
    private User ValidateReturnUserExistsWithEmail(string email)
    {
        User user = SearchUser(email);
        if (user == null)
        {
            throw new ArgumentException("No user with this email");
        }
        return user;   
    }

    public User CreateUser(UserDto dto, string password, string actingUserEmail)
    {
        User actingUser = SearchUser(actingUserEmail);
        if (actingUser.UserRole != User.Role.Admin && actingUser.UserRole != User.Role.AdminSupervisor)
        {
            throw new UnauthorizedAccessException("Only an admin can create users");
        }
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
        _userList.AddUser(user);
    }
    
    public User SearchUser(string email)
    {
        // User.ValidateEmail(email);
        return _userList.SearchUser(email);
    }

    
    public void DeleteUser(string email, string actingUserEmail)
    {
        User actingUser = SearchUser(actingUserEmail);
        if (actingUser.UserRole != User.Role.Admin && actingUser.UserRole != User.Role.AdminSupervisor)
        {
            throw new UnauthorizedAccessException("Only an admin can delete users");
        }
        User user = ValidateReturnUserExistsWithEmail(email);
        _userList.DeleteUser(user);
    }

    public User EditUser(UserDto dto, string password, bool passwordChanged, string actingUserEmail)
    {
        User actingUser = SearchUser(actingUserEmail);
        if (actingUser.UserRole != User.Role.Admin && actingUser.UserRole != User.Role.AdminSupervisor)
        {
            throw new UnauthorizedAccessException("Only an admin can edit users");
        }
        
        User existingUser = SearchUser(dto.Email); 
        if (existingUser == null)
            throw new ArgumentException("User not found");
       
        if (existingUser.UserRole == User.Role.Admin || existingUser.UserRole == User.Role.AdminSupervisor)
        {
            int totalAdmins = _userList.GetAll().Count(u => u.UserRole == User.Role.Admin || u.UserRole == User.Role.AdminSupervisor);
            if (totalAdmins == 1 && !dto.EsAdmin)
                throw new InvalidOperationException("Can't change rol");
        }
        
        existingUser.Name = dto.Name;
        existingUser.Surname = dto.Surname;
        existingUser.BirthDate = dto.BirthDate;
        if(passwordChanged){
            existingUser.Password = password;
            existingUser.MustChangePassword = true;
        }
        existingUser.UserRole = dto.EsAdmin ? 
            (existingUser.UserRole == User.Role.AdminSupervisor ? User.Role.AdminSupervisor : User.Role.Admin) 
            : User.Role.Supervisor;
        
        _auditService.Log(
            actingUserEmail,
            "Edited user",
            $"Edited user '{existingUser.Email}'."
        );
        
        return existingUser;
    }
    
    public User Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Email y password are required");
        
        User user = SearchUser(email);
        if (user == null)
            throw new ArgumentException("User not found");

        if (user.Password != User.HashPassword(password))
            throw new UnauthorizedAccessException("Wrong password");
        
        if (user.MustChangePassword)
            throw new UnauthorizedAccessException("Must change password before login");
        
        return user;
    }
    
    public void ChangePassword(string email, string newPassword, string confirmPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            throw new ArgumentException("Insert password in both fields");
        
        if (newPassword != confirmPassword)
            throw new ArgumentException("Passwords do not match");

        User user = SearchUser(email);
        user.Password = newPassword;
        user.MustChangePassword = false;
    }
    
    public List<UserDto> GetAllUserDto()
    {
        return UserDto.GetAllUserDto(_userList.GetAll());
    }
    
    public List<User> GetAll()
    {
        return _userList.GetAll();
    }
    
    
}