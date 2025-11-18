namespace Product_Configurator_Backend.Models
{
    public class UserLogin2FA
    {
        public string Email { get; set; }
        public string TwoFACode { get; set; }
    }

    public class ForgotPasswordRequest
    {
        public string Email { get; set; }
    }

    public class ResetPasswordRequest
    {
        public string Email { get; set; }
        public string OTP { get; set; }
        public string NewPassword { get; set; }
    }
}
