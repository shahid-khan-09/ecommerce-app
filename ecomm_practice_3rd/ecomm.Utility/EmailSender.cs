using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace ecomm.Utility
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
        private readonly EmailSettings _emailSettings;

        public EmailSender(IConfiguration configuration, IOptions<EmailSettings> emailSettings)
        {
            _configuration = configuration;
            _emailSettings = emailSettings.Value;
        }

        // 1. Aapka purana Execute method (ab ye modern 'await' use karega)
        public async Task Execute(string email, string subject, string htmlMessage)
        {
            try
            {
                string toEmail = string.IsNullOrEmpty(email) ? _emailSettings.ToEmail : email;

                MailMessage mailMessage = new MailMessage()
                {
                    From = new MailAddress(_emailSettings.UsernameEmail, "Book Shopping App"),
                    Subject = "Shopping App ; " + subject,
                    Body = htmlMessage,
                    IsBodyHtml = true,  // Ye table dikhane ke liye zaroori hai
                    Priority = MailPriority.High
                };

                mailMessage.To.Add(toEmail);

                if (!string.IsNullOrEmpty(_emailSettings.CcEmail))
                {
                    mailMessage.CC.Add(_emailSettings.CcEmail);
                }

                using (SmtpClient smtpClient = new SmtpClient(_emailSettings.PrimaryDomain, _emailSettings.PrimaryPort))
                {
                    smtpClient.Credentials = new NetworkCredential(_emailSettings.UsernameEmail, _emailSettings.UsernamePassword);
                    smtpClient.EnableSsl = true;

                    // Old code mein .Send() tha, ab .SendMailAsync() use karenge modern approach ke liye
                    await smtpClient.SendMailAsync(mailMessage);
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
            }
        }

        // 2. Aapka standard Interface method
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Ab hum .Wait() use nahi karenge, seedha Task return karenge
            return Execute(email, subject, htmlMessage);
        }
    }
}