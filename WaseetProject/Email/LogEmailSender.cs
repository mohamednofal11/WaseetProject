using WaseetProject.BLL.Services.Interfaces;

namespace WaseetProject.Email
{
    public class LogEmailSender : IEmailSender
    {
        private readonly ILogger<LogEmailSender> logger;

        public LogEmailSender(ILogger<LogEmailSender> _logger)
        {
            logger = _logger;
        }

        public Task SendAsync(string to, string subject, string body, CancellationToken ct = default)
        {
            logger.LogWarning("ايميل)\nإلى: {To}\nالموضوع: {Subject}\n{Body}", to, subject, body);
            return Task.CompletedTask;
        }
    }
}