using WaseetProject.BLL.Services.Interfaces;

namespace WaseetProject.Otp
{
    public class LogOtpSender : IOtpSender
    {
        private readonly ILogger<LogOtpSender> logger;

        public LogOtpSender(ILogger<LogOtpSender> _logger)
        {
            logger = _logger;
        }

        public Task SendAsync(string phone, string code, CancellationToken ct = default)
        {
            logger.LogWarning(" كود تأكيد الموبايل )\nإلى: {Phone}\nالكود: {Code}", phone, code);
            return Task.CompletedTask;
        }
    }
}