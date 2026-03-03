using Application.Query.Users;
using Application.Result;
using Domain.Dto.Users;
using Domain.Models;
using Infrastructure.Base;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Handler.Users
{
    public class GetAllUsersOfGroupHandler(IDbService dbService) : IRequestHandler<GetAllUsersOfGroupQuery, Result<IEnumerable<UserListDto>>>
    {
        public async Task<Result<IEnumerable<UserListDto>>> Handle(GetAllUsersOfGroupQuery request, CancellationToken cancellationToken)
        {
            var users = await dbService.Query<User>()
                .Where(x => x.Group.Id == request.IdGroup)
                .Select(x => new UserListDto(
                    x.Email,
                    x.Id,
                    x.UserName
                )).ToListAsync();

            return Result<IEnumerable<UserListDto>>.Success(users);
        }
    }
}
