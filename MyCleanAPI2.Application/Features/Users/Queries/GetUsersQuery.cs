using MediatR;
using MyCleanAPI2.Application.Common;
using MyCleanAPI2.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCleanAPI2.Application.Features.Users.Queries
{
    public class GetUsersQuery : IRequest<Result<List<UserDto>>>
    {
        // Empty query - gets all users
    }
}
