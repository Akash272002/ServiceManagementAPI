using System.Security.Cryptography;

namespace ServiceManagementAPI.Helpers
{
    public class RefreshTokenHelper
    {
        public string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];

            using var  randomNumberGenerator = RandomNumberGenerator.Create();

            randomNumberGenerator.GetBytes(randomBytes);

            return Convert.ToBase64String(randomBytes);
        }
    }
}
