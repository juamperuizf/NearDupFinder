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
    
    private void ValidateNullUser(User user)
    {
        if (user == null)
        {
            throw new ArgumentException("El user no puede ser nulo");
        }
    }

    private void ValidateDuplicateUser(User user)
    {
        int index = 0;
        while (index < _userList.GetAll().Count)
        {
            if (_userList.GetAll()[index].Email == user.Email)
            {
                throw new ArgumentException("El user ya fue agregado a la lista");
            }
            index++;
        }
    }
    public void AddUser(User user)
    {
        ValidateNullUser(user);
        ValidateDuplicateUser(user);
        _userList.AddUser(user);
    }
    
    public User SearchUser(string email) 
    {
        
        return _userList.SearchUser(email);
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