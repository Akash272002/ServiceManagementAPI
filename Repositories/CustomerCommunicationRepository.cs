using Microsoft.EntityFrameworkCore;
using ServiceManagementAPI.Data;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Repositories
{
    public class CustomerCommunicationRepository : ICustomerCommunicationRepository
    {
        private readonly AppDbContext _Context;
        public CustomerCommunicationRepository(AppDbContext context)
        {
            _Context = context;
        }
        public async Task<CustomerCommunication> AddAsync(CustomerCommunication communication)
        {
            _Context.CustomerCommunications.Add(communication);
            await _Context.SaveChangesAsync();
            return communication;
        }

        public async Task<List<CustomerCommunication>> GetByServiceRequestIdAsync(int serviceRequestId)
        {
            return await _Context.CustomerCommunications
                .Where(c => c.ServiceRequestId == serviceRequestId)
                .OrderBy(cc => cc.CreatedAt)
                .ToListAsync();
        }

    }
}
