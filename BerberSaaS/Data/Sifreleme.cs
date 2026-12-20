using Microsoft.AspNetCore.Identity;

namespace BerberSaaS.Data
{
    /// <summary>ASP.NET Core'un PBKDF2 tabanlı PasswordHasher sınıfını kullanır.</summary>
    public static class Sifreleme
    {
        private static readonly PasswordHasher<object> Hasher = new();

        public static string Hashle(string sifre) => Hasher.HashPassword(null, sifre);

        public static bool Dogrula(string hash, string sifre) =>
            !string.IsNullOrEmpty(hash) && !string.IsNullOrEmpty(sifre) &&
            Hasher.VerifyHashedPassword(null, hash, sifre) != PasswordVerificationResult.Failed;
    }
}
