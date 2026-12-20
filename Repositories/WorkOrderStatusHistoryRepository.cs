using Microsoft.EntityFrameworkCore;
using ServiceManagementAPI.Data;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Repositories
{
    public class WorkOrderStatusHistoryRepository:IWorkOrderStatusHistoryRepository
    {

        private readonly AppDbContext _context;

        public WorkOrderStatusHistoryRepository(AppDbContext context)
        {
            _context = context;
        }
      public async Task<WorkOrderStatusHistory> AddAsync(WorkOrderStatusHistory history)
        {
            _context.WorkOrderStatusHistory.Add(history);
            await _context.SaveChangesAsync();
            return history;
        }

        public async Task<List<WorkOrderStatusHistory>> GetByWorkOrderIdAsync(int workOrderId)
        {
            return await _context.WorkOrderStatusHistory
                .Include(h=>h.ChangedByUser)
                .Where(h => h.WorkOrderId == workOrderId)
                .OrderBy(h => h.ChangedAt)
                .ToListAsync();
        }

    }
}
