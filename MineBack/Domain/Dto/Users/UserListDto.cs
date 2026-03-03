namespace Domain.Dto.Users
{
    public record UserListDto(string Mail, int IdUser, string Username) : UserMinDto(Mail, IdUser);

}
