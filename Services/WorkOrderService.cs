using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using ServiceManagementAPI.DTOs.Customer;
using ServiceManagementAPI.DTOs.ServiceRequest;
using ServiceManagementAPI.DTOs.WorkNote;
using ServiceManagementAPI.DTOs.WorkOrder;
using ServiceManagementAPI.Helpers;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Services
{
    public class WorkOrderService : IWorkOrderService
    {
        private readonly IWorkOrderRepository _repository;
        private readonly IServiceRequestRepository _serviceRequestRepository;
        private readonly IMapper _mapper;
        private readonly IAuthRepository _AuthRepository;
        private readonly IWorkOrderStatusHistoryRepository _statusRepository;
        private readonly IWorkNoteRepository _noteRepository;
        public WorkOrderService(IWorkOrderRepository repository, IMapper mapper, IServiceRequestRepository serviceRequestRepository, IAuthRepository authRepository, IWorkOrderStatusHistoryRepository statusRepository,IWorkNoteRepository noteRepository )
        {
            _repository = repository;
            _mapper = mapper;
            _serviceRequestRepository = serviceRequestRepository;
            _AuthRepository = authRepository;
            _statusRepository = statusRepository;
            _noteRepository = noteRepository;
        }

        public async Task<WorkOrderResponseDTO> CreateWorkOrderAsync(WorkOrderRequestDTO request,int createdBy)
        {
            var serviceRequest = await _serviceRequestRepository.GetByIdAsync(request.ServiceRequestId);
            if (serviceRequest == null)
            {
                throw new Exception("Service request not fount.");
            }

            if (serviceRequest.Status != "Accepted")
                throw new Exception("Work Order can only be created for an Accepted Service Request.");

            var workOrderExist = await _repository.ExistsByServiceRequestIdAsync(request.ServiceRequestId);
            if (workOrderExist)
                throw new Exception("A Work Order already exists for this Service Request.");

            var workOrder=_mapper.Map<WorkOrder>(request);

            var nextNumber = await _repository.GetNextWorkOrderNumberAsync();
            workOrder.WorkOrderNumber = $"WO-{nextNumber:D4}";

            workOrder.Priority = string.IsNullOrWhiteSpace(request.Priority) ? serviceRequest.Priority : request.Priority;
            workOrder.Status = "New";
            workOrder.CreatedBy = createdBy;
            workOrder.CreatedAt = DateTime.Now;

            var history = WorkOrderStatusHistoryHelper.Create(0, null, "New", createdBy);
            //var savedWorkOrder = await _repository.AddAsync(workOrder);
            var savedWorkOrder = await _repository.AddWithHistoryAsync(workOrder, history);
            return  _mapper.Map<WorkOrderResponseDTO>(savedWorkOrder);
        }

        public async Task<WorkOrderResponseDTO?> GetWOByIdAsync(int id)
        {
            var workOrder = await _repository.getByidAsync(id);
            if (workOrder == null)
            {
                throw new Exception("Work order not found");
            }
            return _mapper.Map<WorkOrderResponseDTO>(workOrder);
            
        }

       public async Task<WorkOrderListResponseDTO> GetAllWorkOrderAsync(WorkOrderQueryRequestDTO reqyest)
        {
            var result = await _repository.GetAllAsync(reqyest);
            return new WorkOrderListResponseDTO
            {
                WorkOrders = _mapper.Map<List<WorkOrderResponseDTO>>(result.WorkOrders),
                TotalCount=result.TotalCount,
                PageNumber=reqyest.PageNumber,
                PageSize=reqyest.PageSize
            };
        }


        public async Task<WorkOrderResponseDTO?> UpdateWorkOrderAsync(int id, WorkOrderUpdateRequestDTO request)
        {
            var workOrder = await _repository.getByidAsync(id);

            if(workOrder == null)
            {
                throw new Exception("Work order not found.");
            }
             _mapper.Map(request,workOrder);

            var updateWorkOrder = await _repository.UpdateAsync(workOrder);
            return _mapper.Map<WorkOrderResponseDTO>(updateWorkOrder);
        }

        public async Task<WorkOrderResponseDTO?>AssignWorkOrderAsync(int id, WorkOrderAssignRequestDTO request,int changeBy)
        {
            var workOrder = await _repository.getByidAsync(id);
            if(workOrder == null)
            {
                throw new Exception("Work Order not found");
            }

            var user = await _AuthRepository.GetUserByIdAsync(request.AssignedToUserId);
            
            if(user == null)
            {
                throw new Exception("Employee not found.");
            }

            if (user.Role.Name != "Employee")
                throw new Exception("Selected user is not an Employee.");

            if (!user.IsActive)
                throw new Exception("Selected Employee is Inactive.");

            if (workOrder.Status != "New" && workOrder.Status != "Assigned")
                throw new Exception("Work Order can only be assigned or reassigned when it is new or Assigned.");

            workOrder.AssignedToUserId = request.AssignedToUserId;
            var oldStatus = workOrder.Status;
            if(oldStatus == "New")
            {
            workOrder.Status = "Assigned";
                var history = WorkOrderStatusHistoryHelper.Create(workOrder.Id, oldStatus, "Assigned", changeBy);

                var UdateWorkOrder = await _repository.UpdateStatusWithHistoryAsync(workOrder, history);

                return _mapper.Map<WorkOrderResponseDTO>(workOrder);
            }
            workOrder.Status = "Assigned";
            var UpdateWorkOrder = await _repository.UpdateAsync(workOrder);
            return _mapper.Map<WorkOrderResponseDTO>(UpdateWorkOrder);
        }

        public async Task<WorkOrderResponseDTO?> StartWorkOrderAsync(int id, int userId)
        {
            var workOrder = await _repository.getByidAsync(id);
            if(workOrder == null)            
                throw new Exception("Work Order not fount");            

            if (workOrder.AssignedToUserId != userId)
                throw new Exception("You cannot start this work order because it assigned to another employee.");

            if (workOrder.Status != "Assigned")
                throw new Exception("Work order can only be started when it is Assigned.");
            var oldStatus = workOrder.Status;
            workOrder.Status = "In Progress";
            var history = WorkOrderStatusHistoryHelper.Create(workOrder.Id, oldStatus, "In Progress", userId);
            var updateWorkOrder = await _repository.UpdateStatusWithHistoryAsync(workOrder, history);         
            return _mapper.Map<WorkOrderResponseDTO>(updateWorkOrder);
        }

        public async Task<WorkOrderResponseDTO?> CompleteWorkOrderAsync(int id, int userId)
        {
            var workOrder = await _repository.getByidAsync(id);
            if (workOrder == null)
                throw new Exception("Work Order not fount");

            if (workOrder.AssignedToUserId != userId)
                throw new Exception("You cannot Complete this work order because it assigned to another employee.");

            if (workOrder.Status != "In Progress")
                throw new Exception("Work order can only be Completed when it is In Progress.");
            var oldStatus = workOrder.Status;
            workOrder.Status = "Completed";
            var history = WorkOrderStatusHistoryHelper.Create(workOrder.Id, oldStatus, "Completed", userId);
            var updateWorkOrder = await _repository.UpdateStatusWithHistoryAsync(workOrder, history);
            return _mapper.Map<WorkOrderResponseDTO>(updateWorkOrder);
        }
        public async Task<WorkOrderResponseDTO?> CloseWorkOrderAsync(int id,int userId)
        {
            var workOrder =await _repository.getByidAsync(id);
            if(workOrder == null)
            {
                throw new Exception("Work Order not found.");
            }

            if (workOrder.Status != "Completed")
                throw new Exception("Work Order can Only be closed when it is Completed.");

            var oldStatus = workOrder.Status;
            workOrder.Status = "Closed";
            var history =  WorkOrderStatusHistoryHelper.Create(workOrder.Id, oldStatus, "Closed",userId);
            var updateWorkOrder = await _repository.UpdateStatusWithHistoryAsync(workOrder, history);
            return _mapper.Map<WorkOrderResponseDTO>(updateWorkOrder);
        }

       public async Task<List<WorkOrderStatusHistoryResponseDTO>> GetstatusHistoryAsync(int workOrderId)
        {
            var workOrder = await _repository.getByidAsync(workOrderId);

            if (workOrder == null)
                throw new Exception("Work Order not found.");

            var histories = await _statusRepository.GetByWorkOrderIdAsync(workOrderId);
            return _mapper.Map<List<WorkOrderStatusHistoryResponseDTO>>(histories);
        }

        public async Task<WorkOrderDetailsResponseDTO> GetDetailsByIdAsync(int id)
        {
            var workorder = await _repository.GetDetailsByIdAsync(id);

            if (workorder == null)
                throw new Exception("Work Order not found.");

            var workNote =await _noteRepository.GetByWorkOrderIdAsync(id);

            var statusHisotry =await _statusRepository.GetByWorkOrderIdAsync(id);

            var result = new WorkOrderDetailsResponseDTO
            {
                WorkOrder = _mapper.Map<WorkOrderResponseDTO>(workorder),
                ServiceRequest = _mapper.Map<ServiceRequestResponseDTO>(workorder.ServiceRequest),
                Customer = _mapper.Map<CustomerResponseDTO>(workorder.ServiceRequest.Customer),
                WorkNotes = _mapper.Map<List<WorkNoteResponseDTO>>(workNote),
                StatusHistory = _mapper.Map<List<WorkOrderStatusHistoryResponseDTO>>(statusHisotry),
            };
            return result;
        }
    }

}
