using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.Extensions.Logging;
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

        [AutomaticRetry(Attempts = 5)]
        public async Task SendAsync(EmailTaskPayload payload, CancellationToken cancellation = default)
        {
            logger.LogInformation("⏳ Sending email to {To}...", payload.To);

            await Task.Delay(TimeSpan.FromSeconds(3), cancellation);

            logger.LogInformation(
                "✅ Email sent! To: {To} | Subject: {Subject}",
                payload.To,
                payload.Subject);
        }
    }
}