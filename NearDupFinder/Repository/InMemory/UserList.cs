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

    public void AddUser(User user)
    {
        _users.Add(user);
    }
    
    public User SearchUser(string email)
    {
        int index = 0;
        while (index < _users.Count)
        {
            if (_users[index].Email == email)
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