using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceManagementAPI.DTOs.Customer;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize(Roles= "Admin,Staff")]
    public class CustomerController:ControllerBase
    {
        private readonly ICustomerService _customerService;
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpPost("Add")]
        public async Task<ActionResult<CustomerResponseDTO>> AddCustomer(CustomerRequestDTO request)
        {
            var customer = await _customerService.AddCustomerAsync(request);
            return Ok(customer);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerResponseDTO>> GetCustomerById(int id)
        {
            var CustomerResponse = await _customerService.GetCustomerByIdAsync(id);
            return Ok(CustomerResponse);
        }

        [HttpGet]
        public async Task<ActionResult<CustomerListResponseDTO>> GetCustomers([FromQuery] CustomerQueryRequestDTO request)
        {
            var customers = await _customerService.GetCustomerAsync(request);

            return Ok(customers);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CustomerResponseDTO>> UpdateCustomer(int id, CustomerRequestDTO reqest)
        {
            var result = await _customerService.UpdateCustomerAsync(id, reqest);
            return Ok(result);
        }

        [HttpPatch("{id}/deactivate")]
        public async Task<ActionResult<CustomerResponseDTO>> DeactivateCustomer(int id)
        {
            var customerResponse = await _customerService.DeactivateCustomerAsync(id);
            return Ok(customerResponse);
        }

        [HttpPatch("{id}/reactivate")]
        public async Task<ActionResult<CustomerResponseDTO>> ReactivateCustomer(int id)
        {
            var customerResponse = await _customerService.ReactivateCustomerAsync(id);
            return Ok(customerResponse);
        }
    }
}
