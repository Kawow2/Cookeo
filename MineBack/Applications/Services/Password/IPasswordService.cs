namespace Infrastructure.Helper.PasswordManager
{
    public interface IPasswordService
    {
        public string HashPassword(string password);

        public bool IsPasswordValid(string password, string hashedPassword);
    }
}