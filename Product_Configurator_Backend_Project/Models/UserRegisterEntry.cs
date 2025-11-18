
namespace Product_Configurator_Backend.Models
{

    public class UserRegisterEntry
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool Enable2FA { get; set; } = false;
    }

}