using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Interfaces.Repositories;
using TaskManagement.Application.Interfaces.Security;
using TaskManagement.Application.Interfaces.Services;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Services
{
    public class AuthService : IAuthService
    {
        //private readonly IGenericRepository<User> _userRepo;
        private readonly IUserRepository _userRepo;
        private readonly IJwtService _jwtService;

        public AuthService(IUserRepository userRepo, IJwtService jwtService)
        {
            _userRepo = userRepo;
            _jwtService = jwtService;
        }
        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            //var users = await _userRepo.GetAllAsync();
            var user = await _userRepo.GetUserWithRoleByEmailAsync(request.Email);

            //var user = users.FirstOrDefault(u =>
            //    u.Name == request.Username);

    //        var user = users.FirstOrDefault(u =>
    //u.Email == request.Email);

            if (user == null)
                //throw new Exception("Invalid username");
                throw new UnauthorizedException("Invalid email or password");

            // NOTE: For now simple check (later use hashing)
            if (user.PasswordHash != request.Password)
                //throw new Exception("Invalid password");
                throw new UnauthorizedException("Invalid email or password");

            var token = _jwtService.GenerateToken(user);

            //return new AuthResponseDto
            //{
            //    Token = token,
            //    Username = user.Username,
            //    Role = user.Role.Name
            //};

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                Role = user.Role.Name
            };
        }
    }
}
