using System.ComponentModel.DataAnnotations;

namespace Product_Configurator_Backend.Models.SuperAdmin
{
    public class SystemSettings
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string JwtSecret { get; set; }

        public int JwtExpiryHours { get; set; }

        public bool EnableGoogleLogin { get; set; }

        public bool RequireTwoFactorAuth { get; set; }

        public int PasswordMinLength { get; set; }

        public bool RequireSpecialCharacter { get; set; }
    }
}
