
namespace Product_Configurator_Backend.Models
{
    public class UserLoginEntry
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string GoogleRecaptchaToken { get; set; }
    }
}