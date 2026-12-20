using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ServiceManagementAPI.DTOs.CustomerCommunication;
using ServiceManagementAPI.DTOs.ServiceRequest;
using ServiceManagementAPI.Interfaces;

using System.Security.Claims;

namespace ServiceManagementAPI.Controllers
{
    [ApiController]
    [Route("api/v1/service-requests")]
    [Authorize(Roles = "Admin,Staff")]
    public class ServiceRequestController:ControllerBase
    {
        private readonly IServiceRequestService _serviceRequestService;
        private readonly ICustomerCommunicationService _customerCommunicationService;
        public ServiceRequestController(IServiceRequestService serviceRequest,ICustomerCommunicationService customerCommunicationService)
        {
            _serviceRequestService = serviceRequest;
            _customerCommunicationService = customerCommunicationService;
        }

        [HttpPost]
        public async Task<ActionResult<ServiceRequestResponseDTO>> AddServiceRequest(ServiceRequestRequestDTO request)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await _serviceRequestService.AddServiceRequestAsync(request,userId);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceRequestResponseDTO>> GetRequestById(int id)
       {
            var RequestResult = await _serviceRequestService.GetByIdAsync(id);
            return Ok(RequestResult);
        }

        [HttpGet]
        public async Task<ActionResult<ServiceRequestListResponseDTO>> GetAllServiceRequest([FromQuery] ServiceRequestQueryRequestDTO request)
        {
            var servicreRequests = await _serviceRequestService.GetAllServiceRequestAsync(request);
            return Ok(servicreRequests);
            
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ServiceRequestResponseDTO>> UpdateServiceRequest(int id,ServiceRequestUpdateRequestDTO request)
        {
            var result = await _serviceRequestService.UpdateServiceRequestAsync(id, request);
            return Ok(result);
        }

        [HttpPatch("{id}/request-accept")]
        public async Task<ActionResult<ServiceRequestResponseDTO>> AcceptServiceRequest(int id)
        {
            var result = await _serviceRequestService.AcceptServiceRequestAsync(id);
            return Ok(result);
        }


        [HttpPatch("{id}/request-reject")]
        public async Task<ActionResult<ServiceRequestResponseDTO>> RejecttServiceRequest(int id,string reason)
        {
            var result = await _serviceRequestService.RejectServiceRequestAsync(id,reason);
            return Ok(result);
        }

        [HttpPost("{id}/communications")]

        public async Task<ActionResult<CustomerCommunicationResponseDTO>>AddCommunication(int id,CustomerCommunicationRequestDTO request)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var result = await _customerCommunicationService.AddCommunicationAsync(id, request, userId);
            return Ok(result);
        }

        [HttpGet("{id}/communications")]
        public async Task<ActionResult<List<CustomerCommunicationResponseDTO>>>GetCommunications(int id)
        {
            var result = await _customerCommunicationService.GetCommunicationsAsync(id);
            return Ok(result);
        }
    }
}
