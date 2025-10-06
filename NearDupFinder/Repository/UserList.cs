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

    public void AddUser(User user)
    {
        _users.Add(user);
    }
    
    public UserList()
    {
        this.Users = new List<User>();
    }
}