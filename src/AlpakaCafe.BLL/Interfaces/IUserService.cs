using AlpakaCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AlpakaCafe.BLL.Interfaces
{
    public interface IUserService
    {
        User? GetUserById(int id);

        User? GetUserByEmail(string email);

        IEnumerable<User> GetAllUsers();

        void AddUser(User user);

        void UpdateUser(User user);

        void DeleteUser(int id);

        bool EmailExists(string email);

        Role? GetRoleByName(string name);
    }
}
