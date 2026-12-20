namespace ServiceManagementAPI.DTOs.WorkOrder
{
    public class WorkOrderQueryRequestDTO
    {
        public string? search { get; set; }
        public string? Status { get; set; }

        public string? Priority { get; set; }

        public int? AssignedToUserId { get; set; }

        public DateTime? DueDate { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string? SortBy { get; set; }

        public string? SortOrder { get; set; }
    }
}
