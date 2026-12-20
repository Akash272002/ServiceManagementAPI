using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ServiceManagementAPI.DTOs.WorkOrder;
using ServiceManagementAPI.Interfaces;
using System.Security.Claims;

namespace ServiceManagementAPI.Controllers
{
    [ApiController]
    [Route("api/v1/work-order")]
    [Authorize]
    public class WorkOrderController:ControllerBase
    {
        private readonly IWorkOrderService _workOrderService;

        public WorkOrderController(IWorkOrderService workOrderService)
        {
            _workOrderService = workOrderService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<WorkOrderResponseDTO>> CreateWorkOrder(WorkOrderRequestDTO request)
        {
            var userId =int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result =
                await _workOrderService.CreateWorkOrderAsync(request,userId);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkOrderResponseDTO>> GetWorkOrderById(int id)
       {
            var result =await _workOrderService.GetWOByIdAsync(id);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<WorkOrderListResponseDTO>> GetAllWorkOrders([FromQuery] WorkOrderQueryRequestDTO request)
        {
            var UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var role = User.FindFirstValue(ClaimTypes.Role);
            if (role == "Employee")
            {
                request.AssignedToUserId=UserId;
            }
            var response = await _workOrderService.GetAllWorkOrderAsync(request);
            return Ok(response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles ="Admin,Staff")]
        public async Task<ActionResult<WorkOrderResponseDTO>> UpdateWorkOrder(int id, WorkOrderUpdateRequestDTO request)
        {
            var result = await _workOrderService.UpdateWorkOrderAsync(id, request);
            return Ok(result);
        }

        [HttpPatch("{id}/assign")]
        [Authorize(Roles ="Admin,Staff")]
        public async Task<ActionResult<WorkOrderResponseDTO>> AssignWorkOrder(int id, WorkOrderAssignRequestDTO request)
        {
            var UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _workOrderService.AssignWorkOrderAsync(id, request, UserId);
            return Ok(result);
        }

        [HttpPatch("{id}/start")]
        [Authorize(Roles ="Employee")]
        public async Task<ActionResult<WorkOrderResponseDTO>> StartWorkOrder(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await _workOrderService.StartWorkOrderAsync(id, userId);
            return Ok(result);
        }

        [HttpPatch("{id}/complete")]
        [Authorize(Roles = "Employee")]
        public async Task<ActionResult<WorkOrderResponseDTO>> CompleteWorkOrder(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await _workOrderService.CompleteWorkOrderAsync(id, userId);
            return Ok(result);
        }

        [HttpPatch("{id}/close")]
        [Authorize(Roles ="Admin,Staff")]
        public async Task<ActionResult<WorkOrderResponseDTO>> ColseWorkOrder(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _workOrderService.CloseWorkOrderAsync(id,userId);
            return Ok(result);
        }

        [HttpGet("{id}/status-history")]
        public async Task<ActionResult<List<WorkOrderStatusHistoryResponseDTO>>> GetStatusHistory(int id)
        {
            var result = await _workOrderService.GetstatusHistoryAsync(id);
            return Ok(result);
        }

        [HttpGet("{id}/details")]
        public async Task<ActionResult<WorkOrderDetailsResponseDTO>> GetDetails(int id)
        {
            var result =
                await _workOrderService.GetDetailsByIdAsync(id);

            return Ok(result);
        }
    }
}
