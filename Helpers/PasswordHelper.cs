using System.Security.Cryptography;

namespace TaskManagementSystem.Helpers
{
    public static class PasswordHelper
    {
        // Creates password hash and salt during registration
        public static void CreatePasswordHash(
            string password,
            out byte[] passwordHash,
            out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;

                passwordHash = hmac.ComputeHash(
                    System.Text.Encoding.UTF8.GetBytes(password)
                );
            }
        }


        // Verifies password during login
        public static bool VerifyPasswordHash(
            string password,
            byte[] storedPasswordHash,
            byte[] storedPasswordSalt)
        {
            using (var hmac = new HMACSHA512(storedPasswordSalt))
            {
                byte[] computedHash = hmac.ComputeHash(
                    System.Text.Encoding.UTF8.GetBytes(password)
                );

                return computedHash.SequenceEqual(storedPasswordHash);
            }
        }
    }
}