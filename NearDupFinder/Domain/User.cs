namespace Domain;
using System.Text.RegularExpressions;


public class User
{

    private string _name;
    
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) // Validacion si es vacio 
            {
                throw new ArgumentException("El nombre no puede ser vacio");
            }
            
            _name = value;
        }
    }
    public User(string name)
    {
        this.Name = name; 
    }

}
