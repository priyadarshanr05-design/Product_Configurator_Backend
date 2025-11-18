using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Product_Configurator_Backend.Models;
using System.Threading.Tasks;

namespace Product_Configurator_Backend.Services
{
   
    public class ExternalLoginService : IExternalLoginService
    {
        private readonly SignInManager<ApplicationUser> _signInManager;

        public ExternalLoginService(SignInManager<ApplicationUser> signInManager)
        {
            _signInManager = signInManager;
        }

        public Task<ExternalLoginInfo> GetExternalLoginInfoAsync() =>
            _signInManager.GetExternalLoginInfoAsync();

        public AuthenticationProperties ConfigureExternalAuthenticationProperties(string provider, string redirectUrl) =>
            _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
    }
}
