using AutoMapper;
using MediatR;
using MyCleanAPI2.Application.Common;
using MyCleanAPI2.Application.DTOs;
using MyCleanAPI2.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCleanAPI2.Application.Features.Auth.Commands
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IJwtService _jwtService;

        public LoginCommandHandler(IUserRepository userRepository, IMapper mapper, IJwtService jwtService)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _jwtService = jwtService;
        }

        public async Task<Result<LoginResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            // Get user by email
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
                return Result<LoginResponseDto>.Failure("Invalid email or password");

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Result<LoginResponseDto>.Failure("Invalid email or password");

            // Check if user is active
            if (!user.IsActive)
                return Result<LoginResponseDto>.Failure("Account is deactivated");

            // Generate JWT token
            var token = _jwtService.GenerateToken(user);

            // Map to DTO
            var userDto = _mapper.Map<UserDto>(user);

            var response = new LoginResponseDto
            {
                Token = token,
                User = userDto
            };

            return Result<LoginResponseDto>.Success(response);
        }
    }
}
