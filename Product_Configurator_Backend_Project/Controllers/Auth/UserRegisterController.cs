using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Product_Configurator_Backend.Data;
using Product_Configurator_Backend.Models;
using Product_Configurator_Backend.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Product_Configurator_Backend.Controllers.Auth
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserRegisterController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly ApplicationDbContext _context;
        private readonly ILoginAuditService _auditService;

        public UserRegisterController(
            UserManager<ApplicationUser> userManager,
            IEmailService emailService,
            ApplicationDbContext context,
            ILoginAuditService auditService)
        {
            _userManager = userManager;
            _emailService = emailService;
            _context = context;
            _auditService = auditService;
        }

        // ---------------- REGISTER ----------------
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterEntry model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
            {
                if (!userExists.EmailConfirmed)
                {
                    // Resend OTP
                    var otp = new Random().Next(100000, 999999).ToString();
                    userExists.OTP = otp;
                    userExists.OTPExpiry = DateTime.UtcNow.AddMinutes(10);
                    await _userManager.UpdateAsync(userExists);

                    await _emailService.SendEmailAsync(
                        userExists.Email,
                        "Your Email Verification OTP",
                        $"Hello {userExists.FullName},\n\nYour verification code is: {otp}\nIt expires in 10 minutes.\n\nThank you."
                    );

                    return Ok(new
                    {
                        message = "User already registered but email not verified. OTP resent.",
                        email = userExists.Email
                    });
                }
                else
                {
                    return BadRequest(new { message = "User already exists!" });
                }
            }

            // Extract domain from email
            var domain = model.Email.Split('@').Last().ToLower();

            // Check if domain exists in InternalDomains table
            bool isInternal = await _context.InternalDomains
                .AnyAsync(d => domain.EndsWith(d.DomainName.ToLower()));

            // Generate OTP
            var newOtp = new Random().Next(100000, 999999).ToString();

            // Create new user
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                IsEmailConfirmed = false,
                OTP = newOtp,
                OTPExpiry = DateTime.UtcNow.AddMinutes(10),
                UserType = isInternal ? "Internal" : "External"
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return BadRequest(new { message = string.Join(", ", result.Errors.Select(e => e.Description)) });

            // Send OTP via email
            await _emailService.SendEmailAsync(
                user.Email,
                "Your Email Verification OTP",
                $"Hello {user.FullName},\n\nYour verification code is: {newOtp}\nIt expires in 10 minutes.\n\nThank you."
            );

            return Ok(new
            {
                message = $"User registered successfully as {(isInternal ? "Internal" : "External")} user. Please verify your email with the OTP sent.",
                requires2FASetup = model.Enable2FA,
                email = user.Email
            });
        }

        // ---------------- VERIFY OTP ----------------
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] OtpVerifyEntry model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return BadRequest(new { message = "User not found" });

            if (user.OTPExpiry < DateTime.UtcNow)
                return BadRequest(new { message = "OTP expired" });

            if (user.OTP != model.OTP)
                return BadRequest(new { message = "Invalid OTP" });

            user.EmailConfirmed = true;
            user.OTP = null;
            user.OTPExpiry = null;
            await _userManager.UpdateAsync(user);

            return Ok(new { message = "Email verified successfully!" });
        }

        // ---------------- RESEND OTP ----------------
        [HttpPost("resend-otp")]
        public async Task<IActionResult> ResendOtp([FromBody] OtpVerifyEntry model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return BadRequest(new { message = "User not found" });

            if (user.EmailConfirmed)
                return BadRequest(new { message = "Email already verified" });

            var otp = new Random().Next(100000, 999999).ToString();
            user.OTP = otp;
            user.OTPExpiry = DateTime.UtcNow.AddMinutes(10);
            await _userManager.UpdateAsync(user);

            await _emailService.SendEmailAsync(
                user.Email,
                "Your Email Verification OTP",
                $"Hello {user.FullName},\n\nYour verification code is: {otp}\nIt expires in 10 minutes.\n\nThank you."
            );

            return Ok(new { message = "OTP resent successfully" });
        }

        // ---------------- 2FA SETUP ----------------
        [HttpGet("2fa/setup")]
        public async Task<IActionResult> Setup2FA(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return NotFound();

            var tokenKey = await _userManager.GetAuthenticatorKeyAsync(user);
            if (string.IsNullOrEmpty(tokenKey))
            {
                await _userManager.ResetAuthenticatorKeyAsync(user);
                tokenKey = await _userManager.GetAuthenticatorKeyAsync(user);
            }

            var qrCodeUri = $"otpauth://totp/ProductConfigurator:{user.Email}?secret={tokenKey}&issuer=ProductConfigurator&digits=6";
            return Ok(new { key = tokenKey, qrCodeUri });
        }

        // ---------------- ENABLE 2FA ----------------
        [HttpPost("2fa/enable")]
        public async Task<IActionResult> Enable2FA([FromBody] UserLogin2FA model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return NotFound(new { message = "User not found" });

            var isValid = await _userManager.VerifyTwoFactorTokenAsync(
                user,
                _userManager.Options.Tokens.AuthenticatorTokenProvider,
                model.TwoFACode
            );

            if (!isValid)
                return BadRequest(new { message = "Invalid 2FA code" });

            await _userManager.SetTwoFactorEnabledAsync(user, true);

            return Ok(new { message = "2FA enabled successfully!" });
        }
    }
}
