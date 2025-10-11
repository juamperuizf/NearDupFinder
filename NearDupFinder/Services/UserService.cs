namespace Services;
using Repository.Interfaces; 
using Services.DTOs;
using Domain;

public class UserService
{
    private readonly IUserList _userList;

    public UserService(IUserList userList)
    {
        if (userList == null)
        {
            throw new ArgumentException("El repositorio no puede ser nulo");
        }

        _userList = userList;
    }
    
    private void ValidateNullUser(User user)
    {
        if (user == null)
        {
            throw new ArgumentException("El user no puede ser nulo");
        }
    }

    private void ValidateDuplicateUser(User user)
    {
        User userNull = SearchUser(user.Email);
        if (userNull != null)
        {
            throw new ArgumentException("El user ya fue agregado a la lista");
        }
    }
    
    private User ValidateReturnUserExistsWithEmail(string email)
    {
        User user = SearchUser(email);
        if (user == null)
        {
            throw new ArgumentException("No existe un user con el Email especificado");
        }
        return user;   
    }

    public User CreateUser(UserDto dto, string password)
    {
        User user = dto.ToDomain(password);
        User newUser = new User(user.Name, user.Surname, user.Email, user.BirthDate, password, user.UserRole);
        AddUser(newUser);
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

    
    public void DeleteUser(string email)
    {
        User user = ValidateReturnUserExistsWithEmail(email);
        _userList.DeleteUser(user);
    }
    
    
    public List<User> GetAll()
    {
        return _userList.GetAll();
    }
}