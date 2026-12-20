using ServiceManagementAPI.DTOs.ServiceRequest;

namespace ServiceManagementAPI.DTOs.WorkOrder
{
    public class WorkOrderResponseDTO
    {
        public int Id { get; set; }
        public string WorkOrderNumber { get; set; }
        //public int ServiceRequestId { get; set; }
        public ServiceRequestResponseDTO ServiceRequest { get; set; }
        public string WorkDescription { get; set; }
        public string Priority { get; set; }
        public DateTime DueDate { get; set; }
        public int? AssignedToUserId { get; set; }
        public string? AssignedToUserName { get; set; }
        public string Status { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
