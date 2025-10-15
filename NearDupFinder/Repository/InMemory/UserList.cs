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

    public void DeleteUser(User user)
    {
        _users.Remove(user);
    }
    
    public List<User> GetAll()
    {
        return new List<User>(_users);
    }
    
    public UserList()
    {
        this.Users = new List<User>();
        /*
        _users.Add(new User(
            name: "Juan",
            surname: "Pérez",
            email: "juanperez@example.com",
            birthDate: new DateTime(1990, 5, 20),
            password: "1234P.kkk",
            role: User.Role.Admin
        ));

        _users.Add(new User(
            name: "Ana",
            surname: "García",
            email: "anagarcia@example.com",
            birthDate: new DateTime(1995, 3, 15),
            password: "1abcdP.kkk",
            role: User.Role.Supervisor
        ));

        _users.Add(new User(
            name: "Luis",
            surname: "Martínez",
            email: "luismartinez@example.com",
            birthDate: new DateTime(1988, 7, 10),
            password: "1passP.kkk",
            role: User.Role.AdminSupervisor
        ));
        
        */
    }
}