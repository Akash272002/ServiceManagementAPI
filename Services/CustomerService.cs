using AutoMapper;
using ServiceManagementAPI.DTOs.Customer;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;
        public CustomerService(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<CustomerResponseDTO> AddCustomerAsync(CustomerRequestDTO request)
        {
            // 1. Check whether an active customer already uses this mobile number
            var existingCustomer = await _customerRepository.GetByMobileNOAsync(request.MobileNo);
            if (existingCustomer != null)
            {
                throw new Exception("An active customer with this mobile number already exists.");
            }

            // 2. Map request DTO to Customer entity
            var customer = _mapper.Map<Customer>(request);
            //get next customer code
            int customerCode = await _customerRepository.GetNextCustomerCodeNumberAsync();
            customer.CustomerCode = $"CUS-{customerCode:D4}";
            //save customer
            var SavedCustomer = await _customerRepository.AddAsync(customer);
            //Map entity to response DTO
            var customerRespons = _mapper.Map<CustomerResponseDTO>(SavedCustomer);
            return customerRespons;

        }


        // get customer by id
        public async Task<CustomerResponseDTO> GetCustomerByIdAsync(int id)
        {
            var Customer = await _customerRepository.GetByIdAsync(id);
            if (Customer == null)
            {
                throw new Exception("Customer not found.");
            }

            var CustomerResponse = _mapper.Map<CustomerResponseDTO>(Customer);
            return CustomerResponse;
        }

        public async Task<CustomerListResponseDTO> GetCustomerAsync(CustomerQueryRequestDTO request)
        {
            //unpack the two values returned by the repository
            var (customers, totalCount) = await _customerRepository.GetAllCustomerAsync(request);

            var CustomerResponses = _mapper.Map<List<CustomerResponseDTO>>(customers);

            return new CustomerListResponseDTO
            {
                Customers = CustomerResponses,
                TotalCount = totalCount,
                PageNumber = request.pageNumber,
                PageSize = request.pageSize
            };
        }

        public async Task<CustomerResponseDTO> UpdateCustomerAsync(int id, CustomerRequestDTO request)
        {
            var customer = await _customerRepository.GetByIdAsync(id);

            _mapper.Map(request, customer);

            var customerResult = await _customerRepository.UpdateAsync(customer);

            var cusotmerResponse = _mapper.Map<CustomerResponseDTO>(customerResult);
            return cusotmerResponse;
        }

       public async Task<CustomerResponseDTO> DeactivateCustomerAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                throw new Exception("Customer not found");
            else if (customer.IsActive == false)
                throw new Exception("Customer is already inactive.");

            customer.IsActive = false;
            var updateCustomer = await _customerRepository.UpdateAsync(customer);
            var customerResult = _mapper.Map<CustomerResponseDTO>(updateCustomer);
            return customerResult;
        }

        public async Task<CustomerResponseDTO> ReactivateCustomerAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if(customer== null)            
                throw new Exception("Customer not found.");
            else if(customer.IsActive)
                throw new Exception("Customer is already active.");

            var existingcustomer = await _customerRepository.GetByMobileNOAsync(customer.MobileNo);
            if (existingcustomer != null)
                throw new Exception("Another active customer with this mobile number already exists.");
            customer.IsActive = true;
            var updateCustomer = await _customerRepository.UpdateAsync(customer);
            var customerResult = _mapper.Map<CustomerResponseDTO>(updateCustomer);
            return customerResult;

        }
    }
}
