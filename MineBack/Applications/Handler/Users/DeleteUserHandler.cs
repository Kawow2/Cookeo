using Application.Command.Users;
using Application.Result;
using Domain.Models;
using Infrastructure.Base;
using MediatR;

namespace Application.Handler.Users
{
    public class DeleteUserHandler(IDbService dbService) : IRequestHandler<DeleteUserCommand, Result<int>>
    {
        public async Task<Result<int>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            await dbService.RemoveAsync<User>(request.UserId);
            return Result<int>.Success(request.UserId);
        }
    }
}
