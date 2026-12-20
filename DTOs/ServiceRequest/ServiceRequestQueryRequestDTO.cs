namespace ServiceManagementAPI.DTOs.ServiceRequest
{
    public class ServiceRequestQueryRequestDTO
    {
        public string? Search { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public string? Category { get; set; }
        public int? CustomerId { get; set; }
        public string? SortBy { get; set; }
        public string? SortOrder{ get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
