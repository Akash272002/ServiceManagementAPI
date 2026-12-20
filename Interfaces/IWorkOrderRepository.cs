using ServiceManagementAPI.DTOs.WorkOrder;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Interfaces
{
    public interface IWorkOrderRepository
    {
        Task<int> GetNextWorkOrderNumberAsync();

        Task<WorkOrder> AddAsync(WorkOrder workOrder);

        Task<bool> ExistsByServiceRequestIdAsync(int ServiceRequestId);

        Task<WorkOrder?> getByidAsync(int id);

        Task<(List<WorkOrder> WorkOrders, int TotalCount)> GetAllAsync(WorkOrderQueryRequestDTO request);

        Task<WorkOrder> UpdateAsync(WorkOrder workOrder);

        Task<WorkOrder> AddWithHistoryAsync(WorkOrder workOrder, WorkOrderStatusHistory history);
        Task<WorkOrder> UpdateStatusWithHistoryAsync(WorkOrder workOrder,WorkOrderStatusHistory history);

        Task<WorkOrder?> GetDetailsByIdAsync(int id);
    }
}
