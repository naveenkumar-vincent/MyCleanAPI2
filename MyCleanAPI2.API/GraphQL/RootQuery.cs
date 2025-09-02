using HotChocolate;
using MediatR;
using MyCleanAPI2.Application.DTOs;
using MyCleanAPI2.Application.Features.Users.Queries;

namespace MyCleanAPI2.API.GraphQL
{
    public class RootQuery
    {
        public string Hello() => "Hello World from GraphQL!";

        public string Version() => "1.0.0";

        // Add GetUsers method directly here
        public async Task<MyCleanAPI2.Application.Common.Result<List<UserDto>>> GetUsers(
            [Service] IMediator mediator) =>
            await mediator.Send(new GetUsersQuery());
    }
}
