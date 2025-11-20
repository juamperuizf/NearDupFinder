namespace Repository.Interfaces;
using Domain;

public interface IUserRepository
{
    void AddUser(User user);
    User SearchUser(string email);
    void DeleteUser(User user);
    List<User> GetUsers();
    void UpdateUser(User user);
}