using Application.Command.Users;
using Application.Query.Users;
using Application.Result;
using Domain.Dto.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace MineAPI.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IMediator mediator) : ControllerBase
    {

        [HttpGet]
        [Route("all/{idGroup}")]
        public async Task<Result<IEnumerable<UserListDto>>> GetAllUsersAsync(int idGroup)
        {
            return await mediator.Send(new GetAllUsersOfGroupQuery(idGroup));
        }


        [HttpPost]
        public async Task<Result<UserMinDto>> CreateUser(UserCreationDto user)
        {
            return await mediator.Send(new CreateUserCommand(user));
        }

        [HttpPut]
        public async Task<Result<UserMinDto>> UpdateUser(UserCreationDto user)
        {
            return await mediator.Send(new UpdateUserCommand(user));
        }

        [HttpDelete]
        public async Task<Result<int>> DeleteUser(int userId)
        {
            return await mediator.Send(new DeleteUserCommand(userId));
        }




    }
}
