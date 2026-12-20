using Microsoft.EntityFrameworkCore;
using ServiceManagementAPI.Data;
using ServiceManagementAPI.DTOs.Customer;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Repositories
{
    public class CustomerRepository:ICustomerRepository
    {
        private readonly AppDbContext _context;
        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Customer?> GetByMobileNOAsync(string mobileNo)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.MobileNo == mobileNo && c.IsActive);
        }

        public async Task<Customer> AddAsync(Customer customer)
        {
            _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<int> GetNextCustomerCodeNumberAsync()
        {
            var connection = _context.Database.GetDbConnection();

            await connection.OpenAsync();

            using var command = connection.CreateCommand();

            command.CommandText = "SELECT NEXT VALUE FOR CustomerCodeSequence";

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }


        //Get customr by id

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task<(List<Customer>customers, int totalCount)> GetAllCustomerAsync(CustomerQueryRequestDTO request)
        {
            var query = _context.Customers.AsQueryable();

            //1.Search
            if (!string.IsNullOrWhiteSpace(request.search))
            {
                var search = request.search.Trim();

                query = query.Where(c =>
                c.CustomerCode.Contains(search) ||
                c.Name.Contains(search) ||
                c.MobileNo.Contains(search));
            }

            //2. Active / Inactive filter

            if (request.IsActive.HasValue)
            {
                query = query.Where(c => c.IsActive == request.IsActive.Value);
            }

            // 3. Total matching records before pagination - totalCount

            var totalCount = await query.CountAsync();

            // 4.sorting

            if (request.sortBy?.ToLower() == "name")
            {
                query = request.sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(c => c.Name)
                    : query.OrderBy(c => c.Name);
            }
            else if (request.sortBy?.ToLower() == "customercode")
            {
                query = request.sortOrder?.ToLower() == "desc"
                   ? query.OrderByDescending(c => c.CustomerCode)
                   : query.OrderBy(c => c.CustomerCode);
            }
            else
            {
                query = request.sortOrder?.ToLower() == "desc"
                   ? query.OrderByDescending(c => c.CreatedAt)
                   : query.OrderBy(c => c.CreatedAt);
            }

            //5.pagination

            var customers = await query
                .Skip((request.pageNumber - 1) * request.pageSize)
                .Take(request.pageSize)
                .ToListAsync();

            return (customers, totalCount);
        }

        public async Task<Customer?> UpdateAsync(Customer customer)
        {
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

       
    }
}
