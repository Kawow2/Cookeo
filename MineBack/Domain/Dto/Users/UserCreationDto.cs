namespace Domain.Dto.Users
{
    public record UserCreationDto(string Mail, string Password, string Username, int IdGroup) : UserMinDto(Mail, 0);
}
