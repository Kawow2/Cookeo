using Isopoh.Cryptography.Argon2;

namespace Infrastructure.Helper.PasswordManager
{
    /// <summary>
    /// Utilisation de https://github.com/neoKushan/BCrypt.Net-Core?tab=readme-ov-file#bcryptnet-core
    /// </summary>
    public class PasswordService : IPasswordService
    {
        public string HashPassword(string password) => Argon2.Hash(password);

        public bool IsPasswordValid(string password, string hashedPassword)
        {
            return Argon2.Verify(password, hashedPassword);
        }
    }

}
