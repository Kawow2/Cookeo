using Application.Command.Users;
using Application.Result;
using Domain.Dto.Users;
using Domain.Models;
using Domain.Models.Groups;
using Infrastructure.Base;
using MediatR;

namespace Application.Handler.Users
{
    public class UpdateUserHandler(IDbService dbService) : IRequestHandler<UpdateUserCommand, Result<UserMinDto>>
    {
        public async Task<Result<UserMinDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                Email = request.Dto.Mail,
                Password = request.Dto.Password,
                Id = request.Dto.IdUser,
                UserName = request.Dto.Username,
                Group = new Group
                {
                    Id = request.Dto.IdGroup
                }
            };
            await dbService.UpdateAsync(user);

            return Result<UserMinDto>.Success(new UserMinDto(user.Email, user.Id));
        }
    }
}
