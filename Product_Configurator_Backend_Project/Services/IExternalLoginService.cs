using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

namespace Product_Configurator_Backend.Services
{
    public interface IExternalLoginService
    {
        Task<ExternalLoginInfo> GetExternalLoginInfoAsync();
        AuthenticationProperties ConfigureExternalAuthenticationProperties(string provider, string redirectUrl);
    }
}
