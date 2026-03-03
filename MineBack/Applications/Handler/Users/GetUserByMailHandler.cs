using Application.Query.Users;
using Application.Result;
using Domain.Dto.Users;
using Domain.Models;
using Infrastructure.Base;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Handler.Users
{
    public class GetUserByMailHandler(IDbService dbService) : IRequestHandler<GetUserByMailQuery, Result<UserAuthenticationDto>>
    {
        public async Task<Result<UserAuthenticationDto>> Handle(GetUserByMailQuery request, CancellationToken cancellationToken)
        {
            var user = await dbService.Query<User>().
                 Where(x => x.Email == request.Mail)
                 .FirstOrDefaultAsync();

            if (user == null)
            {
                return Result<UserAuthenticationDto>.Failure("User not found", Domain.Errors.EErrorCodes.DataNotFound);
            }

            return Result<UserAuthenticationDto>.Success(new UserAuthenticationDto(
                user.Email,
                user.Id,
                user.Password,
                user.IdGroup
                )
            );
        }
    }
}
