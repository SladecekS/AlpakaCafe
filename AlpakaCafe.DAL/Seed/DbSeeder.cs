using AlpakaCafe.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AlpakaCafe.DAL.Seed
{
    public static class DbSeeder
    {
        public static async Task InitializeAsync(AlpakaCafeDbContext context)
        {
            await context.Database.MigrateAsync();
            await SeedAsync(context);
        }

        public static async Task SeedAsync(AlpakaCafeDbContext context)
        {
            await SeedUserAsync(context);
        } 

        private static async Task SeedUserAsync(AlpakaCafeDbContext context)
        {
            if (await context.Users.AnyAsync(u => u.Email == "admin@alpakacafe.com"))
                return;

            var adminRoleId = (await context.Roles.FirstAsync(r => r.Name == "Admin")).Id;

            context.Users.Add(
                new User {Name = "Admin", LastName = "AlpakaCafe", Email = "admin@alpakacafe.com", Password = "Admin123!", PhoneNumber = "", RoleId = adminRoleId}
                );

            await context.SaveChangesAsync();
        }
    }
}
