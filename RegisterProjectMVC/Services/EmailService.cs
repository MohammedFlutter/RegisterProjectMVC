using MailKit.Net.Smtp;
using MimeKit;

namespace RegisterProjectMVC.Services
{
    public static class EmailService
    {
        public static async Task SendOtpEmailAsync(string toEmail, string otp)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("MyApp Support", "mahmmed.abdelfttah0@gmail.com"));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = "Your OTP Code";

            message.Body = new TextPart("plain")
            {
                Text = $"Your OTP code is: {otp}\nThis code will expire in 5 minutes."
            };

            using (var client = new SmtpClient())
            {
                // Gmail SMTP example — replace with your provider
                await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync("yourEmail@gmail.com", "your-app-password");

                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }
    }
}
