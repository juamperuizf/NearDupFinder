namespace Repository.Interfaces;
using Domain;

public interface IUserList
{
    void AddUser(User user);
    User SearchUser(string name);
    void DeleteUser(User user);
    List<User> Users{ get; }
    void UpdateUser(User user);
}