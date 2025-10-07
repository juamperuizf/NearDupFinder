namespace Repository;
using Repository.Interfaces;
using Domain;

public class UserList : IUserList
{
    private List<User> _users;
    public List<User> Users 
    { 
        get => _users; 
        private set => _users = value; 
    }

    public void AddUser(User u)
    {
        if (u == null)
        {
            throw new ArgumentException("El user no puede ser nulo");
        }
        int index = 0;
        while (index < _users.Count) 
        {
            
            
            if(_users[index].Name == u.Name) {
                throw new ArgumentException("El user ya fue agregado a la lista");
            }
            index++;
        }
        _users.Insert(index, u);
    }
    
    public User SearchUser(string name)
    {
        int index = 0;
        while (index < _users.Count)
        {
            if (_users[index].Name == name)
            {
                return _users[index];
            }
            index++;
        }

        return null; 
    }

    public void DeleteUser(string name)
    {
        User user = SearchUser(name); 
        if (user == null)
            throw new ArgumentException("No existe un user con el name especificado");

        _users.Remove(user);
    }
    
    public List<User> GetAll()
    {
        return new List<User>(_users);
    }
    
    public UserList()
    {
        this.Users = new List<User>();
    }
}