using ServiceManagementAPI.DTOs.Customer;

namespace ServiceManagementAPI.DTOs.ServiceRequest
{
    public class ServiceRequestResponseDTO
    {
        public int Id { get; set; }
        public string RequestNumber { get; set; }

        public int CustomerId { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Priority { get; set; }
        public string Source { get; set; }
        public string Status { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? RejectedReason { get; set; } 
        public CustomerResponseDTO customer { get; set; }
    }
}
