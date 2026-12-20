namespace ServiceManagementAPI.DTOs.ServiceRequest
{
    public class ServiceRequestListResponseDTO
    {
        public List<ServiceRequestResponseDTO> serviceRequests { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
