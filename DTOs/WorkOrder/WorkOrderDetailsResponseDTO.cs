using ServiceManagementAPI.DTOs.Customer;
using ServiceManagementAPI.DTOs.ServiceRequest;
using ServiceManagementAPI.DTOs.WorkNote;

namespace ServiceManagementAPI.DTOs.WorkOrder
{
    public class WorkOrderDetailsResponseDTO
    {
        public WorkOrderResponseDTO WorkOrder { get; set; }

        public ServiceRequestResponseDTO ServiceRequest { get; set; }

        public CustomerResponseDTO Customer { get; set; }

        public List<WorkNoteResponseDTO> WorkNotes { get; set; }

        public List<WorkOrderStatusHistoryResponseDTO> StatusHistory { get; set; }

    }
}
