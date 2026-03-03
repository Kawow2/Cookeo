using Application.Query.Users;
using Application.Result;
using Application.Services.Authentication;
using Domain.Dto.Users;
using MediatR;

namespace Application.Handler.Users
{
    public class UserConnectionHandler(IAuthenticationService authenticationService) : IRequestHandler<GetUserConnectionQuery, Result<ConnectedUserDto>>
    {
        public async Task<Result<ConnectedUserDto>> Handle(GetUserConnectionQuery request, CancellationToken cancellationToken)
        {
            var isUserAuthResult = await authenticationService.AuthenticateUser(request.Mail, request.Password);
            if (!isUserAuthResult.IsSuccess)
            {
                return Result<ConnectedUserDto>.Failure(isUserAuthResult.ErrorMessage, isUserAuthResult.ErrorCode);
            }

            return Result<ConnectedUserDto>.Success(new ConnectedUserDto(request.Mail, isUserAuthResult.Value.IdUser, authenticationService.GenerateJwtToken(isUserAuthResult.Value), isUserAuthResult.Value.IdGroup));


        }
    }
}
