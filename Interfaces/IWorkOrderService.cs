using ServiceManagementAPI.DTOs.WorkOrder;

namespace ServiceManagementAPI.Interfaces
{
    public interface IWorkOrderService
    {
        Task<WorkOrderResponseDTO> CreateWorkOrderAsync(WorkOrderRequestDTO request,int createdBy);
        Task<WorkOrderResponseDTO?> GetWOByIdAsync(int id);

        Task<WorkOrderListResponseDTO> GetAllWorkOrderAsync(WorkOrderQueryRequestDTO reqyest);

        Task<WorkOrderResponseDTO?> UpdateWorkOrderAsync(int id, WorkOrderUpdateRequestDTO request);

        Task<WorkOrderResponseDTO?> AssignWorkOrderAsync(int id, WorkOrderAssignRequestDTO request,int changeBy);

        Task<WorkOrderResponseDTO?> StartWorkOrderAsync(int id, int userId);
        Task<WorkOrderResponseDTO?> CompleteWorkOrderAsync(int id, int userId);
        Task<WorkOrderResponseDTO?> CloseWorkOrderAsync(int id,int userId);

        Task<List<WorkOrderStatusHistoryResponseDTO>> GetstatusHistoryAsync(int workOrderId);

        Task<WorkOrderDetailsResponseDTO> GetDetailsByIdAsync(int id);
    }
}
