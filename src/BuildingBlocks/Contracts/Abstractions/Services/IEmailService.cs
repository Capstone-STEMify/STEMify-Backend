namespace Contracts.Abstractions.Services
{
    public interface IEmailService
    {
        void SendEmailAsync(string to, string subject, string body);
    }
}
