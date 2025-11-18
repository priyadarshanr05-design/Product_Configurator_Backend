using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Product_Configurator_Backend.Services;
using Product_Configurator_Backend.Models;
using System;
using System.Security.Claims;


namespace Product_Configurator_Backend.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserLoginViaGoogleController : ControllerBase
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenService _jwtService;
        private readonly ILoginAuditService _auditService;
        private readonly string _frontendBaseUrl;
        private readonly IExternalLoginService _externalLoginService;
        

        public UserLoginViaGoogleController(
            UserManager<ApplicationUser> userManager,
            IExternalLoginService externalLoginService,
            IJwtTokenService jwtService,
            ILoginAuditService auditService,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _externalLoginService = externalLoginService;
            _jwtService = jwtService;
            _auditService = auditService;
            _frontendBaseUrl = configuration["Frontend:BaseUrl"];
        }


        [HttpGet("GoogleLogin")]
        public IActionResult GoogleLogin(string returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(GoogleResponse), "UserLoginViaGoogle", new { ReturnUrl = returnUrl });
            var properties = _externalLoginService.ConfigureExternalAuthenticationProperties(GoogleDefaults.AuthenticationScheme, redirectUrl);

            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet("GoogleResponse")]
        public async Task<IActionResult> GoogleResponse()
        {
            var info = await _externalLoginService.GetExternalLoginInfoAsync();
            if (info == null)
            {
                // ❌ Log failed Google login attempt
                await _auditService.LogLoginAsync(null, false, "Google login failed: external login info not found");
                return Redirect($"{_frontendBaseUrl}/login");
            }

            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            var name = info.Principal.FindFirstValue(ClaimTypes.Name);

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                // Create new user
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = name
                };
                await _userManager.CreateAsync(user);
                await _userManager.AddLoginAsync(user, info);
            }

            // ✅ Log successful Google login
            await _auditService.LogLoginAsync(user, true, "Google login successful");

            // Generate JWT
            var token = _jwtService.GenerateToken(user);
            var frontendUrl = $"{_frontendBaseUrl}/google-callback?token={token}&email={user.Email}";
            return Redirect(frontendUrl);
        }
    }
}