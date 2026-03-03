using Application.Result;
using Domain.Dto.Users;

namespace Application.Services.Authentication
{
    public interface IAuthenticationService
    {
        string GenerateJwtToken(UserAuthenticationDto user, int expireMinutes = 30);
        Task<Result<UserAuthenticationDto>> AuthenticateUser(string email, string password);

    }
}
