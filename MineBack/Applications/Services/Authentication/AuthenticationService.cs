using Application.Query.Users;
using Application.Result;
using Domain.Dto.Users;
using Domain.Errors;
using Infrastructure.Helper.PasswordManager;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Application.Services.Authentication
{
    public class AuthenticationService(IPasswordService passwordService, IMediator mediator, IConfiguration configuration) : IAuthenticationService
    {
        public string GenerateJwtToken(UserAuthenticationDto user, int expireMinutes = 30)
        {
            var key = Encoding.UTF8.GetBytes(
                configuration["Jwt:SecretKey"]
                ?? throw new InvalidOperationException("JWT secret not configured")
            );

            var tokenHandler = new JwtSecurityTokenHandler();
            var now = DateTime.UtcNow;
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                    [
                        new Claim(ClaimTypes.Email, user.Mail),
                        new Claim("UserId", user.IdUser.ToString()),
                    ]),
                Expires = now.AddMinutes(expireMinutes),
                Issuer = configuration["Jwt:Issuer"],
                Audience = configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                ),


            };

            return tokenHandler.WriteToken(
                tokenHandler.CreateToken(tokenDescriptor)
            );
        }


        public async Task<Result<UserAuthenticationDto>> AuthenticateUser(string email, string password)
        {
            var userResult = await mediator.Send(new GetUserByMailQuery(email));
            if (!userResult.IsSuccess)
                return userResult;

            if (passwordService.IsPasswordValid(password, userResult.Value.Password))
                return Result<UserAuthenticationDto>.Failure("Invalid credentials", EErrorCodes.BadRequest);

            return userResult;
        }

    }
}
