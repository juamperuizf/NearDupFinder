using Domain;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;

namespace Repository.SqlRepository;

public class UserRepository : IUserList
{
    private SqlContext _context;
    
    public UserRepository(SqlContext context)
    {
        _context = context;
    }

    public List<User> Users => _context.Users
        .Include(u => u.Notifications)
        .ToList();

    
    public void AddUser(User u)
    {
        if (u == null) throw new ArgumentException("El user no puede ser nulo");
        if (_context.Users.Any(user => user.Email == u.Email))
            throw new ArgumentException("El user ya fue agregado a la lista");
        
        _context.Users.Add(u);
        _context.SaveChanges();
    }
    
    public User SearchUser(string email)
    {
        return _context.Users
            .Include(u => u.Notifications)
            .FirstOrDefault(u => u.Email == email);
    }


    public void DeleteUser(User user)
    {
        if (user == null)
            throw new ArgumentException("No existe un user con el email especificado");
        
        _context.Users.Remove(user);
        _context.SaveChanges();
    }
    
    public void UpdateUser(User u)
    {
        if (u == null) throw new ArgumentException("El user no puede ser nulo");
        _context.Users.Update(u); 
        _context.SaveChanges();
    }
}

