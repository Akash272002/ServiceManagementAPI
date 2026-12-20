using Microsoft.EntityFrameworkCore;
using ServiceManagementAPI.Data;
using ServiceManagementAPI.DTOs.Customer;
using ServiceManagementAPI.DTOs.User;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Repositories
{
    public class UserRepository:IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<(List<User> users, int totalCount)> GetAllUserAsync(UserQueryRequestDTO request)
        {
            var query = _context.Users.AsQueryable();

            //1.Search
            if (!string.IsNullOrWhiteSpace(request.search))
            {
                var search = request.search.Trim();
                
                query = query.Where(u =>
                u.Username.Contains(search) ||
                u.DisplayName.Contains(search)||
                u.MobileNo.Contains(search));
            }

            //2. Active / Inactive filter

            if (request.IsActive.HasValue)
            {
                query = query.Where(c => c.IsActive == request.IsActive.Value);
            }

            if (request.Role != null)
            {
                //var roles= await  GetRoleAsync();
                // int id = roles.FirstOrDefault(r => r.Name == request.Role).Id;
                query = query.Where(u => u.Role.Name == request.Role);
            }
            // 3. Total matching records before pagination - totalCount

            var totalCount = await query.CountAsync();

            // 4.sorting

            if (request.sortBy?.ToLower() == "username")
            {
                query = request.sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(u => u.Username)
                    : query.OrderBy(u => u.Username);
            }
            else if(request.sortBy?.ToLower()=="role")
            {
                query = request.sortOrder?.ToLower() == "desc"
                   ? query.OrderByDescending(u => u.Role.Name)
                   : query.OrderBy(u => u.Role.Name);
            }
            else
            {
                query = request.sortOrder?.ToLower() == "desc"
                   ? query.OrderByDescending(u => u.CreatedAt)
                   : query.OrderBy(u => u.CreatedAt);
            }

            //5.pagination

            var users = await query
                .Include(r=>r.Role)
                .Skip((request.pageNumber - 1) * request.pageSize)
                .Take(request.pageSize)
                .ToListAsync();

            return (users, totalCount);
        }

       public async Task<User> AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<List<Role>> GetRoleAsync()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task<User?> UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

      public async  Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.Include(u=>u.Role)
                .FirstOrDefaultAsync( u=>u.Id==id);
        }

    }
}
