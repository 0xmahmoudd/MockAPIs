using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MockAPIs.BLL.Interfaces;

namespace MockAPIs.API.Workers
{
    public class EmailWorker : BackgroundService
    {
        private readonly IEmailTaskQueue _queue;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<EmailWorker> _logger;

        public EmailWorker(
            IEmailTaskQueue queue,
            IEmailSender emailSender,
            ILogger<EmailWorker> logger)
        {
            _queue = queue;
            _emailSender = emailSender;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🚀 EmailWorker started and listening to queue...");

            await foreach (var payload in _queue.ReadAllAsync(stoppingToken))
            {
                try
                {
                    await _emailSender.SendAsync(payload, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    // مهم جداً: لو إيميل واحد فشل، الـ Loop متقفش وإلا باقي الإيميلات هتتعطل
                    _logger.LogError(ex, "❌ Failed to send email to {To}", payload.To);
                }
            }
        }
    }
}