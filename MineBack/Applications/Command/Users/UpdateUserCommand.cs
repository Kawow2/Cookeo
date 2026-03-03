using Application.Result;
using Domain.Dto.Users;
using MediatR;

namespace Application.Command.Users
{
    public record UpdateUserCommand(UserCreationDto Dto) : IRequest<Result<UserMinDto>>;
}
