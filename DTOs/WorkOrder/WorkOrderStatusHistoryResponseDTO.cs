namespace ServiceManagementAPI.DTOs.WorkOrder
{
    public class WorkOrderStatusHistoryResponseDTO
    {
        public int Id { get; set; }
        public int WorkOrderId { get; set; }
        public string? OldStatus { get; set; }
        public string NewStatus { get; set; }
        public int ChangedBy { get; set; }
        public string ChangeByName { get; set; }
        public DateTime ChangedAt { get; set; }
        public string? Reason { get; set; }
    }
}
