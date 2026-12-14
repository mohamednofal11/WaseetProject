namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IEmailSender
    {
        Task SendAsync(string to, string subject, string body, CancellationToken ct = default);
    }
}