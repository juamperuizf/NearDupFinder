using System.Security.Cryptography;
using System.Text;

namespace Domain;
using System.Text.RegularExpressions;


public class User
{
    public int Id { get; set; } 

    private string _name;
    private string _surname;
    private string _email;
    private DateTime _birthDate;
    private string _password;
    private HashSet<string> _roles;
    
    private List<Notification> _notifications;
    
    public string Name
    {
        get => _name;
        set
        {
            ValidateName(value, "Name");
            _name = value;
        }
    }
    public string Surname
    {
        get => _surname;
        set
        {
            ValidateName(value, "Surname");
            _surname = value;
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            ValidateEmail(value);
            _email = value;
        }
    }
    public DateTime BirthDate
    {
        get => _birthDate;
        set
        {
            ValidateBirthday(value);
            _birthDate = value;
        }
    }
    public string Password
    {
        get => _password;
        set
        {
            ValidatePassword(value);
            _password = HashPassword(value);
        }
    }
    
    public List<Notification> Notifications { get; set; } = new();

    public HashSet<string> Roles { get; set; } = new HashSet<string>();
    
    public bool MustChangePassword { get; set; } = false;
    
    public void AddNotification(Notification notification) =>
        Notifications.Add(notification);
    
    public User() { }
    public User(string name, string surname, string email, DateTime birthDate, string password, HashSet<string> roles )
    {
        Name = name;
        Surname = surname;
        Email = email;
        BirthDate = birthDate;
        Password = password;
        Roles = roles;
    }
    
    private void ValidateName(string value, string field)
    {
        EnsureNotEmpty(value, field);
        EnsureNotDigits(value, field);
        EnsureNoSpecialChars(value, field);
        EnsureMinLength(value, field);
    }
    private static void ValidateEmail(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email cant be empty.");

        if (!HasSingleAtSymbol(value))
            throw new ArgumentException("Email must contain only one @.");

        if (!HasDomainPart(value))
            throw new ArgumentException("Email must contain domain.");

        if (!HasDotInDomain(value))
            throw new ArgumentException("Email must contain fullstop.");

        if (ExceedsMaxLength(value))
            throw new ArgumentException("Email cant have more than 50 characters.");
        
    }
    
    private static void ValidateBirthday(DateTime value)
    {
        if (value > DateTime.Today || value < DateTime.Today.AddYears(-100))
            throw new ArgumentException("Birth date is not valid.");
        
    }
    private static void ValidatePassword(string value)
    {
        EnsureMinLength(value);
        EnsureContainsUppercase(value);
        EnsureContainsLowercase(value);
        EnsureContainsNumber(value);
        EnsureContainsSpecialCharacter(value);
    }
    

    private static void EnsureNotEmpty(string value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullException(field, $"{field} cant be empty.");
    }
    private static void EnsureNotDigits(string value, string field)
    {
        if (Regex.IsMatch(value, @"\d"))
            throw new ArgumentException($"{field} cant have numbers.");
    }
    private static void EnsureNoSpecialChars(string value, string field)
    {
        if (!Regex.IsMatch(value, @"^[\p{L}\s]+$"))
            throw new ArgumentException($"{field} cant have special characters.");
    }
    private static void EnsureMinLength(string value, string field)
    {
        if (value.Length > 30)
            throw new ArgumentOutOfRangeException(field, $"{field} cant have more than 30 characters.");
    }
    
    private static void EnsureContainsSpecialCharacter(string value)
    {
        if (!value.Any(ch => !char.IsLetterOrDigit(ch)))
            throw new ArgumentException("Password must contain at least one special character.");
    }
    private static void EnsureContainsNumber(string value)
    {
        if (!value.Any(char.IsNumber))
            throw new ArgumentException("Password must contain at least one number.");
    }
    private static void EnsureContainsLowercase(string value)
    {
        if (!value.Any(char.IsLower))
            throw new ArgumentException("Password must contain at least one lowercase.");
    }
    private static void EnsureContainsUppercase(string value)
    {
        if (!value.Any(char.IsUpper))
            throw new ArgumentException("Password must contain at least one uppercase.");
    }
    private static void EnsureMinLength(string value)
    {
        if (value.Length < 8)
            throw new ArgumentException("Password must contain at least 8 characters.");
    }
    
    private static bool HasSingleAtSymbol(string email)
    {
        return email.Split('@').Length == 2;
    }

    private static bool HasDomainPart(string email)
    {
        var parts = email.Split('@');
        return parts.Length == 2 && !string.IsNullOrWhiteSpace(parts[1]);
    }

    private static bool HasDotInDomain(string email)
    {
        var parts = email.Split('@');
        if (parts.Length != 2) return false;
        if (parts[0].Contains('.')) return false;
        var domainParts = parts[1].Split('.');
        return domainParts.Length == 2 &&
               !string.IsNullOrWhiteSpace(domainParts[0]) &&
               !string.IsNullOrWhiteSpace(domainParts[1]);
    }

    private static bool ExceedsMaxLength(string email)
    {
        return email.Length > 50;
    }

    
    public static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
    public void AddRole(string role)
    {
        this.Roles.Add(role); 
    }
    public void RemoveRole(string role)
    {
        this.Roles.Remove(role); 
    }
    public bool HasRole(string role) => Roles.Contains(role);
    public bool IsAdmin() => HasRole(UserRoles.Admin);
    public bool IsSupervisor() => HasRole(UserRoles.Supervisor);
    public bool IsOperator() => HasRole(UserRoles.Operator);

    public void UpdateUser(string name, string surname, DateTime birthDate, string password, bool passwordChanged, bool dtoIsAdmin,  bool dtoIsSupervisor, bool dtoIsOperator)
    {
        Name = name;
        Surname = surname;
        BirthDate = birthDate;

        if (passwordChanged)
        {
            Password = password;
            MustChangePassword = true;
        }

        if (dtoIsAdmin && !IsAdmin())
        {
            AddRole(UserRoles.Admin);
        }
        else if (!dtoIsAdmin && IsAdmin())
        {
           RemoveRole(UserRoles.Admin);
        }
        if (dtoIsSupervisor && !IsSupervisor())
        {
            AddRole(UserRoles.Supervisor);
        }
        else if (!dtoIsSupervisor && IsSupervisor())
        {
            RemoveRole(UserRoles.Supervisor);
        }
        if (dtoIsOperator && !IsOperator())
        {
            AddRole(UserRoles.Operator);
        }
        else if (!dtoIsOperator && IsOperator())
        {
            RemoveRole(UserRoles.Operator);
        }
    }

    public void ChangePassword(string newPassword)
    {
        Password = newPassword;
        MustChangePassword = false;
    }
    
    
}