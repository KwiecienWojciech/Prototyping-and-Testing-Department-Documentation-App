using MediatR;
using System.Collections.Generic;
using PrototypingAndTestingRotoDST.Application.Users.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Users.Queries.GetAllUsers
{
    public class GetAllUsersQuery : IRequest<List<UserDto>> { }
}
