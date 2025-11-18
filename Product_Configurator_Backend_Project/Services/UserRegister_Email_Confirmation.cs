using Microsoft.Extensions.Configuration;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Product_Configurator_Backend.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
    }

    public class UserRegister_Email_Confirmation : IEmailService
    {
        private readonly IConfiguration _config;
        public UserRegister_Email_Confirmation(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            using var client = new SmtpClient(_config["Email:SmtpServer"], int.Parse(_config["Email:Port"]))
            {
                Credentials = new System.Net.NetworkCredential(_config["Email:Username"], _config["Email:Password"]),
                EnableSsl = true
            };

            var mail = new MailMessage(_config["Email:From"], to, subject, body);
            mail.IsBodyHtml = true; // allows HTML content
            await client.SendMailAsync(mail);
        }
    }
}
