using Contracts.Abstractions.Services;
using Infrastructure.Common;
using Notification.Domain.Constants;

namespace Notification.Infrastructure.Persistence
{
    public class NotificationDbContextSeed
    {
        private readonly NotificationDbContext _dbContext;
        private readonly IFileReader _fileReader;

        public NotificationDbContextSeed(NotificationDbContext dbContext, IFileReader fileReader)
        {
            _dbContext = dbContext;
            _fileReader = fileReader;
        }

        public async Task SeedAsync()
        {
            var rootPath = AppCts.AbsoluteProjectPath;

            await new JsonDataSeeder<Domain.Entities.Notification, NotificationDbContext>(
                _fileReader,
                _dbContext
            )
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.NotificationPath)
                .SeedAsync();
        }
    }
}
