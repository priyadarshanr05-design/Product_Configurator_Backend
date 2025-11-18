using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Product_Configurator_Backend.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public bool TwoFactorEnabledCustom { get; set; } // optional 2FA
        public string? GoogleRecaptchaToken { get; set; } // for recaptcha if needed
        public bool IsGoogleLogin { get; set; } = false;

        public string? OTP { get; set; }
        public DateTime? OTPExpiry { get; set; }
        public bool IsEmailConfirmed { get; set; } = false; // optional, for clarity

        // 🔹 Add this new property
        [Required]
        [MaxLength(50)]
        public string UserType { get; set; } = "External";
    }

    public class OtpVerifyEntry
    {
        public string Email { get; set; }
        public string OTP { get; set; }
    }
}
