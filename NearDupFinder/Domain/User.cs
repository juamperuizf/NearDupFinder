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
            ValidateName(value, "nombre");
            _name = value;
        }
    }
    public string Surname
    {
        get => _surname;
        set
        {
            ValidateName(value, "apellido");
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
            throw new ArgumentException("El email no puede ser vacío");

        if (!HasSingleAtSymbol(value))
            throw new ArgumentException("El email debe contener un solo @");

        if (!HasDomainPart(value))
            throw new ArgumentException("El email debe contener dominio");

        if (!HasDotInDomain(value))
            throw new ArgumentException("El email debe contener punto");

        if (ExceedsMaxLength(value))
            throw new ArgumentException("El email no puede tener más de 50 caracteres");
        
    }
    
    private static void ValidateBirthday(DateTime value)
    {
        if (value > DateTime.Today || value < DateTime.Today.AddYears(-100))
            throw new ArgumentException("La fecha de nacimiento no es válida");
        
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
            throw new ArgumentNullException(field, $"El {field} no puede ser vacío");
    }
    private static void EnsureNotDigits(string value, string field)
    {
        if (Regex.IsMatch(value, @"\d"))
            throw new ArgumentException($"El {field} no puede tener números");
    }
    private static void EnsureNoSpecialChars(string value, string field)
    {
        if (!Regex.IsMatch(value, @"^[\p{L}\s]+$"))
            throw new ArgumentException($"El {field} no puede tener caracteres especiales");
    }
    private static void EnsureMinLength(string value, string field)
    {
        if (value.Length > 30)
            throw new ArgumentOutOfRangeException(field, $"El {field} no puede tener más de 30 caracteres");
    }
    
    private static void EnsureContainsSpecialCharacter(string value)
    {
        if (!value.Any(ch => !char.IsLetterOrDigit(ch)))
            throw new ArgumentException("La contraseña debe contener al menos un caracter especial");
    }
    private static void EnsureContainsNumber(string value)
    {
        if (!value.Any(char.IsNumber))
            throw new ArgumentException("La contraseña debe contener al menos un número");
    }
    private static void EnsureContainsLowercase(string value)
    {
        if (!value.Any(char.IsLower))
            throw new ArgumentException("La contraseña debe contener al menos una minúscula");
    }
    private static void EnsureContainsUppercase(string value)
    {
        if (!value.Any(char.IsUpper))
            throw new ArgumentException("La contraseña debe contener al menos una mayúscula");
    }
    private static void EnsureMinLength(string value)
    {
        if (value.Length < 8)
            throw new ArgumentException("La contraseña debe contener al menos 8 caracteres");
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
}