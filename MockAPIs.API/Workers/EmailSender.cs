using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using MockAPIs.BLL.Interfaces;


namespace MockAPIs.API.Workers
{
    public class EmailSender : IEmailSender
    {
        private readonly ILogger<EmailSender> logger;

        public EmailSender(ILogger<EmailSender> _logger)
        {
            logger = _logger;
        }

        public async Task SendAsync(EmailTaskPayload payload, CancellationToken cancellation = default)
        {
            logger.LogInformation("⏳ Sending email to {To}...", payload.To);

            // محاكاة إن سيرفر الإيميلات بياخد 3 ثواني عشان يرد
            await Task.Delay(TimeSpan.FromSeconds(3), cancellation);

            logger.LogInformation(
                "✅ Email sent! To: {To} | Subject: {Subject}",
                payload.To,
                payload.Subject);
        }
    }
}