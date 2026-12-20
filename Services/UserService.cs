using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceManagementAPI.DTOs.Customer;
using ServiceManagementAPI.DTOs.User;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;
using ServiceManagementAPI.Repositories;

namespace ServiceManagementAPI.Services
{
    public class UserService:IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly PasswordHasher<User> _passwordHasher;

        public UserService(IUserRepository userRepository, IMapper mapper, PasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<UserListResponseDTO> GetUsersAsync(UserQueryRequestDTO request) {
            //unpack the two values returned by the repository
            var (users, totalCount) = await _userRepository.GetAllUserAsync(request);          

            var userResponses = _mapper.Map<List<UserResponseDTO>>(users);

            return new UserListResponseDTO
            {
                Users = userResponses,
                TotalCount = totalCount,
                PageNumber = request.pageNumber,
                PageSize = request.pageSize
            };
        }

        public async Task<UserResponseDTO> AddUserAsync(UserRequestDTO request)
        {
          
            // 1. Map request DTO to User entity
            var user = _mapper.Map<User>(request);
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            if(request.Role != "")
            {
                var roles =await _userRepository.GetRoleAsync();
                user.RoleId = roles.FirstOrDefault(r => r.Name == request.Role).Id;
            }
            user.IsActive = true;
            user.CreatedAt = DateTime.Now;
            //save customer
            var SavedUser = await _userRepository.AddAsync(user);
            //Map entity to response DTO
            var userRespons = _mapper.Map<UserResponseDTO>(SavedUser);
            return userRespons;

        }
        public async Task<UserResponseDTO> UpdateUserAsync(int id, UserUpdateRequestDTO request)
        {
            var user = await _userRepository.GetByIdAsync(id);

            _mapper.Map(request, user);

            var userResult = await _userRepository.UpdateAsync(user);

            var UserResponse = _mapper.Map<UserResponseDTO>(userResult);
            return UserResponse;
        }

        public async Task<UserResponseDTO> DeactivateUserAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new Exception("User not found");
            else if (user.IsActive == false)
                throw new Exception("User is already inactive.");

            user.IsActive = false;
            var updateUser = await _userRepository.UpdateAsync(user);
            var UserResult = _mapper.Map<UserResponseDTO>(updateUser);
            return UserResult;
        }

        public async Task<UserResponseDTO> ReactivateUserAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new Exception("User not found");
            else if (user.IsActive)
                throw new Exception("User is already active.");

            user.IsActive = true;
            var updateUser = await _userRepository.UpdateAsync(user);
            var UserResult = _mapper.Map<UserResponseDTO>(updateUser);
            return UserResult;
        }


        public async Task<UserResponseDTO> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new Exception("User not found");      
    
            var UserResult = _mapper.Map<UserResponseDTO>(user);
            return UserResult;
        }
    }
}
