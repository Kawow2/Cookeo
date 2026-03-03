using Application.Result;
using MediatR;

namespace Application.Command.Users
{
    public record DeleteUserCommand(int UserId) : IRequest<Result<int>>;
}
