namespace Contracts.Abstractions.Services
{
    public interface IPdfService
    {
        Task<byte[]> GeneratePdfAsync(string htmlContent);
    }
}
