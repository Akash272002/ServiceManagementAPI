using System.Security.Cryptography;
using System.Text;

namespace ServiceManagementAPI.Helpers
{
    public class OtpHelper
    {
        private readonly IConfiguration _configuration;

        public OtpHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateOtp()
        {
            int number = RandomNumberGenerator.GetInt32(0, 1_000_000);
            return number.ToString("D6");
        }

        public string HashOtp(string otp)
        {
            string secretKey = _configuration["OtpSettings:HashKey"]
                ?? throw new InvalidOperationException("OTP hash key is missing.");

            byte[] keyBytes = Convert.FromBase64String(secretKey);
            byte[] otpBytes = Encoding.UTF8.GetBytes(otp);

            using var hmac = new HMACSHA256(keyBytes);
            byte[] hashBytes = hmac.ComputeHash(otpBytes);

            return Convert.ToBase64String(hashBytes);
        }

        public bool VerifyOtp(string otp, string storedHash)
        {
            string calculatedHash = HashOtp(otp);

            byte[] calculatedBytes = Convert.FromBase64String(calculatedHash);
            byte[] storedBytes = Convert.FromBase64String(storedHash);

            return CryptographicOperations.FixedTimeEquals(
                calculatedBytes,
                storedBytes);
        }
        public string GenerateResetToken()
        {
            byte[] tokenBytes = RandomNumberGenerator.GetBytes(32);

            return Convert.ToBase64String(tokenBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');
        }
    }
}
