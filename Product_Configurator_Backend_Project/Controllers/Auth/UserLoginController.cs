using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Product_Configurator_Backend.Data;
using Product_Configurator_Backend.Models;
using Product_Configurator_Backend.Services;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Product_Configurator_Backend.Controllers.Auth
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserLoginController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtSettings _jwtSettings;
        private readonly GoogleRecaptchaSettings _recaptchaSettings;
        private readonly HttpClient _httpClient;
        private readonly ILoginAuditService _auditService;
        private readonly IJwtTokenService _jwtService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;

        public UserLoginController(
            UserManager<ApplicationUser> userManager,
            IOptions<JwtSettings> jwtOptions,
            IOptions<GoogleRecaptchaSettings> recaptchaOptions,
            IHttpClientFactory httpClientFactory,
            ILoginAuditService auditService,
            IJwtTokenService jwtService,
            IEmailService emailService,
            IConfiguration configuration,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _jwtSettings = jwtOptions.Value;
            _recaptchaSettings = recaptchaOptions.Value;
            _httpClient = httpClientFactory.CreateClient();
            _auditService = auditService;
            _jwtService = jwtService;
            _emailService = emailService;
            _configuration = configuration;
            _context = context;
        }

        // ---------------- LOGIN ----------------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginEntry model)
        {
            // Step 1: Verify reCAPTCHA
            var isCaptchaValid = await VerifyRecaptcha(model.GoogleRecaptchaToken);
            if (!isCaptchaValid)
                return BadRequest(new { message = "Captcha verification failed" });

            // Step 2: Check user existence
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                await _auditService.LogLoginAsync(null, false, "User not found");
                return Unauthorized(new { message = "Invalid credentials" });
            }

            // Step 3: Validate password
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!isPasswordValid)
            {
                await _auditService.LogLoginAsync(user, false, "Invalid password");
                return Unauthorized(new { message = "Invalid credentials" });
            }

            // Step 4: Handle 2FA
            if (user.TwoFactorEnabled)
            {
                return Ok(new { requires2FA = true, message = "Enter 2FA code" });
            }

            // Step 5: Successful login
            await _auditService.LogLoginAsync(user, true, "User login successful");

            var domain = user.Email.Split('@').Last().ToLower();
            bool isInternal = await _context.InternalDomains.AnyAsync(d => domain.Contains(d.DomainName.ToLower()));

            var token = GenerateJwtToken(user, isInternal);
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "User";

            return Ok(new
            {
                token,
                message = "Login successful!",
                email = user.Email,
                role
            });
        }

        // ---------------- 2FA LOGIN VERIFY ----------------
        [HttpPost("login-2fa")]
        public async Task<IActionResult> Verify2FA([FromBody] UserLogin2FA model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                await _auditService.LogLoginAsync(null, false, "User not found during 2FA verification");
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var isValid = await _userManager.VerifyTwoFactorTokenAsync(
                user,
                _userManager.Options.Tokens.AuthenticatorTokenProvider,
                model.TwoFACode
            );

            if (!isValid)
            {
                await _auditService.LogLoginAsync(user, false, "2FA verification failed");
                return Unauthorized(new { message = "Invalid 2FA code" });
            }

            await _auditService.LogLoginAsync(user, true, "2FA verification successful");

            var domain = user.Email.Split('@').Last().ToLower();
            bool isInternal = await _context.InternalDomains.AnyAsync(d => domain.Contains(d.DomainName.ToLower()));

            var token = GenerateJwtToken(user, isInternal);
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "User";

            return Ok(new
            {
                token,
                message = "Login successful!",
                email = user.Email,
                role
            });
        }

        // ---------------- FORGOT PASSWORD ----------------
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return BadRequest(new { message = "User not found" });

            // Generate OTP
            var otp = new Random().Next(100000, 999999).ToString();
            user.OTP = otp;
            user.OTPExpiry = DateTime.UtcNow.AddMinutes(10);
            await _userManager.UpdateAsync(user);

            // Send email
            var subject = "Reset your password - OTP Code";
            var body = $"Your OTP for password reset is: <b>{otp}</b><br/>It expires in 10 minutes.";
            await _emailService.SendEmailAsync(user.Email, subject, body);

            return Ok(new { message = "OTP sent to your email address." });
        }

        // ---------------- RESET PASSWORD ----------------
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return BadRequest(new { message = "User not found" });

            if (user.OTPExpiry < DateTime.UtcNow)
                return BadRequest(new { message = "OTP expired" });

            if (user.OTP != model.OTP)
                return BadRequest(new { message = "Invalid OTP" });

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

            if (!result.Succeeded)
                return BadRequest(new { message = "Error resetting password", errors = result.Errors });

            user.OTP = null;
            user.OTPExpiry = null;
            await _userManager.UpdateAsync(user);

            await _auditService.LogLoginAsync(user, true, "Password reset successful");

            var domain = user.Email.Split('@').Last().ToLower();
            bool isInternal = await _context.InternalDomains.AnyAsync(d => domain.Contains(d.DomainName.ToLower()));

            var jwtToken = GenerateJwtToken(user, isInternal);
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "User";

            return Ok(new
            {
                message = "Password reset successful!",
                token = jwtToken,
                email = user.Email,
                role
            });
        }

        // ---------------- HELPER: JWT GENERATION ----------------
        private string GenerateJwtToken(ApplicationUser user, bool isInternal)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim("isInternal", isInternal.ToString().ToLower())
            };

            var roles = _userManager.GetRolesAsync(user).Result;
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // ---------------- HELPER: reCAPTCHA ----------------
        private async Task<bool> VerifyRecaptcha(string token)
        {
            if (!_recaptchaSettings.Enabled)
                return true;

            var response = await _httpClient.PostAsync(
                $"https://www.google.com/recaptcha/api/siteverify?secret={_recaptchaSettings.SecretKey}&response={token}",
                null
            );

            var jsonString = await response.Content.ReadAsStringAsync();

            try
            {
                var data = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonString);
                bool success = data.ContainsKey("success") && Convert.ToBoolean(data["success"]);
                double score = data.ContainsKey("score") ? Convert.ToDouble(data["score"]) : 0;
                return success && score > 0.5;
            }
            catch
            {
                return false;
            }
        }
    }
}
