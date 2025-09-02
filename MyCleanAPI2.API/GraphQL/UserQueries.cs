using HotChocolate;
using HotChocolate.Types;
using MediatR;
using MyCleanAPI2.Application.Common;
using MyCleanAPI2.Application.DTOs;
using MyCleanAPI2.Application.Features.Users.Queries;

namespace MyCleanAPI2.API.GraphQL
{
    [ExtendObjectType(typeof(RootQuery))]
    public class UserQueries
    {
        public async Task<MyCleanAPI2.Application.Common.Result<List<UserDto>>> GetUsers(
            [Service] IMediator mediator) =>
            await mediator.Send(new GetUsersQuery());
    }

}
