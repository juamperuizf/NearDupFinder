using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;

namespace Domain;
using System.Text.RegularExpressions;


public class User
{

    private string _name;
    private string _surname;
    private string _email;
    private DateTime _birthDate;
    private string _password;
    
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) // Validacion si es vacio 
            {
                throw new ArgumentException("El nombre no puede ser vacio");
            }
            
            if (Regex.IsMatch(value, @"\d")) // Validacion si contiene un numero 
            {
                throw new ArgumentException("El nombre no puede tener numeros");
            }
            
            if (!Regex.IsMatch(value, @"^[\p{L}\s]+$")) // Validacion si contiene caracteres especiales. /p{L} es caracteres permitidos y /s los espacios  
            {
                throw new ArgumentException("El nombre no puede tener caracteres especiales");
            }
            if (value.Length >30) // Validacion si contiene mas de 30 caracteres   
            {
                throw new ArgumentException("El nombre no puede tener mas de 30 caracteres");
            }
            
            _name = value;
        }
    }

    public string Surname
    {
        get => _surname;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) // Validacion si es vacio 
            {
                throw new ArgumentException("El apellido no puede ser vacío");
            }
            if (Regex.IsMatch(value, @"\d")) // Validacion si contiene un numero 
            {
                throw new ArgumentException("El apellido no puede tener numeros");
            }
            if (!Regex.IsMatch(value, @"^[\p{L}\s]+$")) // Validacion si contiene caracteres especiales. /p{L} es caracteres permitidos y /s los espacios  
            {
                throw new ArgumentException("El apellido no puede tener caracteres especiales");
            }
            if (value.Length >30) // Validacion si contiene mas de 30 caracteres   
            {
                throw new ArgumentException("El apellido no puede tener mas de 30 caracteres");
            }
            
            _surname = value;
        } 
    }

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) // Validacion si es vacio 
            {
                throw new ArgumentException("El email no puede ser vacio");
            }
            if (value.Split('@').Length != 2) // Validacion si tiene una sola arroba
            {
                throw new ArgumentException("El email debe contener un solo @");
            }
            if (string.IsNullOrWhiteSpace(value.Split('@')[1])) // Validacion si tiene dominio
            {
                throw new ArgumentException("El email debe contener dominio");
            }
            if (value.Split('.').Length != 2  || (string.IsNullOrWhiteSpace(value.Split('@')[1].Split('.')[0])||string.IsNullOrWhiteSpace(value.Split('@')[1].Split('.')[1]))) // Validacion si tiene punto
            {
                throw new ArgumentException("El email debe contener punto");
            }
            if (value.Length >50) // Validacion si contiene mas de 30 caracteres   
            {
                throw new ArgumentException("El email no puede tener mas de 50 caracteres");
            }
            //VALIDACION EMAIL REPETIDO EN SISTEMA
            _email = value;
        }
    }

    public DateTime BirthDate
    {
        get => _birthDate;
        set
        {
            if (value == default)
                throw new ArgumentException("La fecha de nacimiento es obligatoria");
            if(value > DateTime.Today)
                throw new ArgumentException("La fecha de nacimiento no es válida");
            _birthDate = value;
        }
    }

    public string Password
    {
        get  => _password;
        set
        {
            if (value.Length < 8)
                throw new ArgumentException("La contraseña debe contener al menos 8 caracteres");
            if (!value.Any(char.IsUpper))
                throw new ArgumentException("La contraseña debe contener al menos una mayúscula");
            if (!value.Any(char.IsLower))
                throw new ArgumentException("La contraseña debe contener al menos una minúscula");
            if (!value.Any(char.IsNumber))
                throw new ArgumentException("La contraseña debe contener al menos un número");
            if (!value.Any(ch => !char.IsLetterOrDigit(ch)))
                throw new ArgumentException("La contraseña debe contener al menos un caracter especial");

            _password = HashPassword(value); // guardamos hash, no texto plano

        }
    }
    
    //Generado por la IA
    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
    
    public User(string name, string email)
    {
        this.Name = name;
        this.Email = email;
    }

    public User()
    {
    }
}
