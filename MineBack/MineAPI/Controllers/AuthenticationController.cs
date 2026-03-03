using Application.Query.Users;
using Application.Result;
using Domain.Dto.Users;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MineAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController(IMediator mediator) : ControllerBase
    {
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<Result<ConnectedUserDto>> Login([FromBody] UserAuthenticationDto userAuthenticationDto)
        {
            var connectedUserResult = await mediator.Send(new GetUserConnectionQuery(userAuthenticationDto.Mail, userAuthenticationDto.Password));

            return connectedUserResult.IsSuccess
                ? connectedUserResult
                : Result<ConnectedUserDto>.Failure(connectedUserResult.ErrorMessage, connectedUserResult.ErrorCode);

        }


    }
}
