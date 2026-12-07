using AlpakaCafe.BLL.Interfaces;
using AlpakaCafe.DAL;
using AlpakaCafe.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AlpakaCafe.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly AlpakaCafeDbContext _context;

        public UserService(AlpakaCafeDbContext context)
        {
            _context = context;
        }

        public User? GetUserById(int id)
        {
            return _context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.UserId == id);
        }

        public User? GetUserByEmail(string email)
        {
            return _context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Email == email);
        }

        public IEnumerable<User> GetAllUsers()
        {
            return _context.Users
                .Include(u => u.Role)
                .ToList();
        }

        public void AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void UpdateUser(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }

        public void DeleteUser(int id)
        {
            var user = _context.Users.Find(id);

            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }

        public bool EmailExists(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }


        public Role? GetRoleByName(string name)
        {
            return _context.Roles
                .FirstOrDefault(r => r.Name == name);
        }
    }
}