using Application.Result;
using Domain.Dto.Users;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Query.Users
{
    public record GetAllUsersOfGroupQuery(int IdGroup) : IRequest<Result<IEnumerable<UserListDto>>>;
}
