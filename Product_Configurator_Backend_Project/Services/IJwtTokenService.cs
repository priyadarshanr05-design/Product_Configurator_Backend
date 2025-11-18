using Product_Configurator_Backend.Models;

namespace Product_Configurator_Backend.Services
{
    public interface IJwtTokenService
    {
        string GenerateToken(ApplicationUser user);
    }
}
