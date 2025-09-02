using AutoMapper;
using MediatR;
using MyCleanAPI2.Application.Common;
using MyCleanAPI2.Application.DTOs;
using MyCleanAPI2.Domain.Entities;
using MyCleanAPI2.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCleanAPI2.Application.Features.Users.Commands
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<UserDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public CreateUserCommandHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<Result<UserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            // Check if user already exists
            if (await _userRepository.ExistsAsync(request.Email))
                return Result<UserDto>.Failure("User with this email already exists");

            // Create new user
            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Roles = request.Roles,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Save user
            var createdUser = await _userRepository.AddAsync(user);

            // Map to DTO
            var userDto = _mapper.Map<UserDto>(createdUser);

            return Result<UserDto>.Success(userDto);
        }
    }
}
