namespace Domain.Dto.Users
{
    public record ConnectedUserDto(string Mail, int IdUser, string Token, int idGroup) : UserMinDto(Mail, IdUser);
}

