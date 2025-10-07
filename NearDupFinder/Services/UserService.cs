namespace Services;
using Repository.Interfaces; 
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
    
    public void AddUser(User user)
    {
        _userList.AddUser(user);
    }
    
    public User SearchUser(string name) 
    {
        return _userList.SearchUser(name);
    }
    
    public void DeleteUser(string name)
    {
        _userList.DeleteUser(name);
    }
    
    
    public List<User> GetAll()
    {
        return _userList.GetAll();
    }
}