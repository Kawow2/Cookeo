namespace Domain.Dto.Users
{
    public record UserAuthenticationDto(string Mail, int IdUser, string Password, int IdGroup) : UserMinDto(Mail, IdUser);
}
