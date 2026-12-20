namespace ServiceManagementAPI.DTOs.WorkOrder
{
    public class WorkOrderListResponseDTO
    {

        public List<WorkOrderResponseDTO> WorkOrders { get; set; }

        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
