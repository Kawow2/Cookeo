using Application.Command.Users;
using Application.Result;
using Domain.Dto.Users;
using Domain.Models;
using Infrastructure.Base;
using Infrastructure.Helper.PasswordManager;
using MediatR;

namespace Application.Handler.Users
{
    public class CreateUserHandler(IDbService dbService, IPasswordService passwordService) : IRequestHandler<CreateUserCommand, Result<UserMinDto>>
    {
        public async Task<Result<UserMinDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await dbService.AddAsync(new User
            {
                Email = request.Dto.Mail,
                Password = passwordService.HashPassword(request.Dto.Password),
                UserName = request.Dto.Username,
                IdGroup = request.Dto.IdGroup
            });

            return Result<UserMinDto>.Success(new UserMinDto(user.Email, user.Id));
        }
    }
}
