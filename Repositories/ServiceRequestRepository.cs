using Microsoft.EntityFrameworkCore;
using ServiceManagementAPI.Data;
using ServiceManagementAPI.DTOs.ServiceRequest;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Repositories
{
    public class ServiceRequestRepository:IServiceRequestRepository
    {
        private readonly AppDbContext _context;
        public ServiceRequestRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<int> GetNextServiceRequestNumberAsync()
        {
            var connection = _context.Database.GetDbConnection();

            await connection.OpenAsync();

            using var command = connection.CreateCommand();

            command.CommandText =
                "SELECT NEXT VALUE FOR ServiceRequestNumberSequence";

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task<ServiceRequest> AddAsync(ServiceRequest serviceRequest)
        {
            _context.ServiceRequests.Add(serviceRequest);

            await _context.SaveChangesAsync();

            return serviceRequest;
        }

        public async Task<ServiceRequest?> GetByIdAsync(int id)
        {
            return await _context.ServiceRequests.FirstOrDefaultAsync(s => s.Id == id);
        }

       public async Task<(List<ServiceRequest> ServiceRequests, int TotalCount)> GetAllAsync(ServiceRequestQueryRequestDTO request)
        {
            var query = _context.ServiceRequests.AsQueryable();

            //add search conditions
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(sr =>
                sr.RequestNumber.Contains(search) ||
                sr.RequestNumber.Contains(search) ||
                sr.RequestNumber.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Status)){
                query = query.Where(sr => sr.Status == request.Status);
            }

            if (!string.IsNullOrWhiteSpace(request.Priority))
            {
                query = query.Where(sr => sr.Priority == request.Priority);
            }

            if (!string.IsNullOrWhiteSpace(request.Category))
            {
                query = query.Where(sr => sr.Category == request.Category);
            }

            if (request.CustomerId.HasValue)
                query = query.Where(sr => sr.CustomerId == request.CustomerId.Value);
            // get total records count
            var totalCount = await query.CountAsync();

            if(request.SortBy?.ToLower() == "requestnumber")
            {
                query = request.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(sr => sr.RequestNumber)
                    : query.OrderBy(sr => sr.RequestNumber);
            }
            else if(request.SortBy?.ToLower()=="title")
            {
                query = request.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(sr => sr.Title)
                    : query.OrderBy(sr => sr.Title);
            }
            else if (request.SortBy?.ToLower() == "priority")
            {
                query = request.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(sr => sr.Priority)
                    : query.OrderBy(sr => sr.Priority);
            }
            else
            {
                query = request.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(sr => sr.CreatedAt)
                    : query.OrderBy(sr => sr.CreatedAt);
            }

            var serviceRequests = await query
                .Include(sr=>sr.Customer)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();
            return (serviceRequests, totalCount);

        }

        public async Task<ServiceRequest> UpdateAsync(ServiceRequest serviceRequest)
        {
            _context.ServiceRequests.Update(serviceRequest);
            await _context.SaveChangesAsync();
            return serviceRequest;
        }
    }
}
