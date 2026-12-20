namespace ServiceManagementAPI.Models
{
    public class PasswordResetOtp
    {  
            public int Id { get; set; }

            public int UserId { get; set; }

            // Store a hash of the OTP, not the actual OTP
            public string OtpHash { get; set; } = string.Empty;

            public DateTime ExpiresAt { get; set; }

            public int FailedAttempts { get; set; } = 0;

            public bool IsUsed { get; set; } = false;

            public DateTime CreatedAt { get; set; } = DateTime.Now;

            // Navigation property
            public User User { get; set; } = null!;
        public bool IsVerified { get; set; } = false;

        public string? ResetTokenHash { get; set; }

        public DateTime? ResetTokenExpiresAt { get; set; }

    }
}
