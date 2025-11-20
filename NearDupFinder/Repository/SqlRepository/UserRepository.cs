using Domain;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;

namespace Repository.SqlRepository;

public class UserRepository : IUserRepository
{
    private SqlContext _context;
    
    public UserRepository(SqlContext context)
    {
        _context = context;
    }

    public List<User> GetUsers()
    {
        return _context.Users
            .Include(u => u.Notifications)
                .ThenInclude(n => n.Item)
            .ToList();
    }

    public void AddUser(User u)
    {
        if (u == null) throw new ArgumentException("User cant be null.");
        if (_context.Users.Any(user => user.Email == u.Email))
            throw new ArgumentException("User already added to the database.");
        
        _context.Users.Add(u);
        _context.SaveChanges();
    }
    
    public User SearchUser(string email)
    {
        return _context.Users
            .Include(u => u.Notifications)
                .ThenInclude(n => n.Item)
            .FirstOrDefault(u => u.Email == email);
    }

    public void DeleteUser(User user)
    {
        if (user == null)
            throw new ArgumentException("No user exists with that email.");
        
        _context.Users.Remove(user);
        _context.SaveChanges();
    }
    
    public void UpdateUser(User u)
    {
        if (u == null) throw new ArgumentException("User cant be null.");
        _context.Users.Update(u); 
        _context.SaveChanges();
    }
}

