using Application.Result;
using Domain.Dto.Users;
using MediatR;

namespace Application.Query.Users
{
    public record GetUserByMailQuery(string Mail) : IRequest<Result<UserAuthenticationDto>>;
}
