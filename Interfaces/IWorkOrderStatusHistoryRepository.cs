using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Interfaces
{
    public interface IWorkOrderStatusHistoryRepository
    {
        Task<WorkOrderStatusHistory> AddAsync(WorkOrderStatusHistory history);
        Task<List<WorkOrderStatusHistory>> GetByWorkOrderIdAsync(int workOrderId);
    }
}
