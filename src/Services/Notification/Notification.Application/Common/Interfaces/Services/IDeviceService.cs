using Notification.Domain.Entities;

namespace Notification.Application.Common.Interfaces.Services
{
    public interface IDeviceService
    {
        Task<bool> AddDeviceAsync(UserDevice device);
        Task<List<string>> GetDeviceTokensForUser(int userId);
        Task<List<string>> GetDeviceTokensForSelectedUsers(List<int> userIds);
        Task<List<string>> GetAllDeviceTokens();
    }
}
