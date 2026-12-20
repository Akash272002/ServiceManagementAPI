using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Helpers
{
    public class WorkOrderStatusHistoryHelper
    {

        public static WorkOrderStatusHistory Create(int workOrderId, string? oldStatus, string newStatus, int changeBy, string? reason = null)
        {
            return new WorkOrderStatusHistory
            {
                WorkOrderId = workOrderId,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                ChangedBy = changeBy,
                ChangedAt = DateTime.Now,
                Reason = reason
            };
        }
    }
}
