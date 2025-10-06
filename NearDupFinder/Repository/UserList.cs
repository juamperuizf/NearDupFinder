namespace Repository;
using Domain;

public class UserList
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
        int index = 0;
        while ((index < _users.Count)&&(_users[index].Name != name))
        {
            index++;
        }
        _users.RemoveAt(index);
    }
    
    public UserList()
    {
        this.Users = new List<User>();
    }
}