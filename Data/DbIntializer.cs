using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceManagementAPI.Models;
using System.Data.SqlTypes;

namespace ServiceManagementAPI.Data
{
    public class DbIntializer
    {
        public static async Task InitializeAsync(AppDbContext _dbContext, PasswordHasher<User> _passwordHasher)
        {
            if (await _dbContext.Users.AnyAsync(u => u.Username != "admin"))
            {
                //Find Admin role
                var adminRole = await _dbContext.Roles.FirstAsync(r => r.Name == "Admin");

                //Create user
                var user = new User
                {
                    Username = "admin",
                    DisplayName = "Akash Shingare",
                    MobileNo = "9689361942",
                    RoleId = adminRole.Id,
                    IsActive = true
                };

                //Generate secure password hash
                user.PasswordHash = _passwordHasher.HashPassword(user, "Admin@123");

                _dbContext.Users.Add(user);

                await _dbContext.SaveChangesAsync();
            }
            if (await _dbContext.Users.AnyAsync(u => u.Username != "staff"))
            {
                //Find Admin role
                var adminRole = await _dbContext.Roles.FirstAsync(r => r.Name == "Staff");

                //Create user
                var user = new User
                {
                    Username = "Rahul",
                    DisplayName = "Rahul Patil",
                    MobileNo = "96893619876",
                    RoleId = adminRole.Id,
                    IsActive = true
                };

                //Generate secure password hash
                user.PasswordHash = _passwordHasher.HashPassword(user, "123");

                _dbContext.Users.Add(user);

                await _dbContext.SaveChangesAsync();
            }
            if (await _dbContext.Users.AnyAsync(u => u.Username != "employee"))
            {
                //Find Admin role
                var adminRole = await _dbContext.Roles.FirstAsync(r => r.Name == "Employee");

                //Create user
                var user = new User
                {
                    Username = "Ramesh",
                    DisplayName = "Ramesh Patil",
                    MobileNo = "88693619876",
                    RoleId = adminRole.Id,
                    IsActive = true
                };

                //Generate secure password hash
                user.PasswordHash = _passwordHasher.HashPassword(user, "123");

                _dbContext.Users.Add(user);

                await _dbContext.SaveChangesAsync();
            }


        }
    }
}
