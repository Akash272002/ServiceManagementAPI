using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceManagementAPI.DTOs.Customer;
using ServiceManagementAPI.DTOs.User;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Services;

namespace ServiceManagementAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UserController:ControllerBase
    {
        private readonly IUserService _userService;
    public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<UserListResponseDTO>> GetAlluser([FromQuery] UserQueryRequestDTO request)
        {
            var users = await _userService.GetUsersAsync(request);
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDTO>> GetUserById(int id)
        {
            var users = await _userService.GetUserByIdAsync(id);
            return Ok(users);
        }

        [HttpPost("Add")]
        public async Task<ActionResult<UserResponseDTO>> AddUser(UserRequestDTO request)
        {
            var customer = await _userService.AddUserAsync(request);
            return Ok(customer);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserResponseDTO>> UpdateUser(int id, UserUpdateRequestDTO reqest)
        {
            var result = await _userService.UpdateUserAsync(id,reqest);
            return Ok(result);
        }

        [HttpPatch("{id}/deactivate")]
        public async Task<ActionResult<UserResponseDTO>> DeactivateUser(int id)
        {
            var userResponse = await _userService.DeactivateUserAsync(id);
            return Ok(userResponse);
        }

        [HttpPatch("{id}/reactivate")]
        public async Task<ActionResult<UserResponseDTO>> ReactivateUser(int id)
        {
            var UserResponse = await _userService.ReactivateUserAsync(id);
            return Ok(UserResponse);
        }
    }
}
