namespace Repository.Interfaces;
using Domain;

public interface IUserList
{
    void AddUser(User user);
    User SearchUser(string name);
    void DeleteUser(string name);
    List<User> Users { get; }
}