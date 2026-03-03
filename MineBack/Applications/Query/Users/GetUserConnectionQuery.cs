using Application.Result;
using Domain.Dto.Users;
using Domain.Models;
using MediatR;

namespace Application.Query.Users
{
    public record GetUserConnectionQuery(string Mail, string Password) : IRequest<Result<ConnectedUserDto>>;
}
