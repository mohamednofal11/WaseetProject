namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IOtpSender
    {
        Task SendAsync(string phone, string code, CancellationToken ct = default);
    }
}