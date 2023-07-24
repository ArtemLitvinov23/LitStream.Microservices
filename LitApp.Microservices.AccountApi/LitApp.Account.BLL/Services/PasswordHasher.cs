using System.Security.Cryptography;

namespace LitApp.Account.BLL.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 10000;

        public string HashPassword(string password)
        {
            // Use using to create and dispose the Rfc2898DeriveBytes object
            using var algorithm = new Rfc2898DeriveBytes(password, SaltSize, Iterations, HashAlgorithmName.SHA512);
            var key = Convert.ToBase64String(algorithm.GetBytes(KeySize));
            var salt = Convert.ToBase64String(algorithm.Salt);

            // Use string interpolation to create the formatted string
            return $"{Iterations}.{salt}.{key}";
        }

        public bool Verify(string password, string hashedPassword)
        {
            var parts = hashedPassword.Split('.', 3);

            // Use constant pattern matching to compare the parts length with 3
            if (parts.Length is not 3)
                // Use nameof to avoid hard-coding the parameter names
                throw new FormatException($"Unexpected hash format. " +
                                          $"Should be formatted as `{{nameof(Iterations)}}.{{nameof(salt)}}.{{nameof(key)}}`");

            var iterations = Convert.ToInt32(parts[0]);
            var salt = Convert.FromBase64String(parts[1]);
            var key = Convert.FromBase64String(parts[2]);

            // Use using to create and dispose the Rfc2898DeriveBytes object
            using var algorithm = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA512);
            var keyToCheck = algorithm.GetBytes(KeySize);

            return keyToCheck.SequenceEqual(key);
        }
    }
}
