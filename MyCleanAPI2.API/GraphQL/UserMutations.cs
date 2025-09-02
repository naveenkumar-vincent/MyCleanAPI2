using HotChocolate;
using HotChocolate.Types;
using MediatR;
using MyCleanAPI2.Application.DTOs;
using MyCleanAPI2.Application.Features.Users.Commands;

namespace MyCleanAPI2.API.GraphQL
{
    [ExtendObjectType(typeof(RootMutation))]
    public class UserMutations
    {
        public async Task<MyCleanAPI2.Application.Common.Result<UserDto>> CreateUser(
            CreateUserCommand command,
            [Service] IMediator mediator) =>
            await mediator.Send(command);
    }

}
