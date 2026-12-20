namespace ServiceManagementAPI.DTOs.Customer
{
    public class CustomerListResponseDTO
    {
        public List<CustomerResponseDTO> Customers { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
