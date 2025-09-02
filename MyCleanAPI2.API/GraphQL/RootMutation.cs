using HotChocolate;
using MediatR;
using MyCleanAPI2.Application.DTOs;
using MyCleanAPI2.Application.Features.Users.Commands;

namespace MyCleanAPI2.API.GraphQL
{
    public class RootMutation
    {
        public string SayHello(string name) => $"Hello, {name}!";

        // Add CreateUser method directly here
        public async Task<MyCleanAPI2.Application.Common.Result<UserDto>> CreateUser(
            CreateUserCommand command,
            [Service] IMediator mediator) =>
            await mediator.Send(command);
    }
}
