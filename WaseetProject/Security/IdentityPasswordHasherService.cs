using Microsoft.AspNetCore.Identity;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.DAL.Entities;

namespace WaseetProject.Security
{
    // تنفيذ IPasswordHasherService بـ PasswordHasher بتاع ASP.NET Core Identity
    public class IdentityPasswordHasherService : IPasswordHasherService
    {
        private static readonly User Anonymous = new();
        private readonly PasswordHasher<User> hasher = new();

        public string Hash(string password) => hasher.HashPassword(Anonymous, password);

        public bool Verify(string passwordHash, string password)
        {
            if (string.IsNullOrEmpty(passwordHash)) return false;
            var result = hasher.VerifyHashedPassword(Anonymous, passwordHash, password);
            return result != PasswordVerificationResult.Failed;
        }
    }
}
