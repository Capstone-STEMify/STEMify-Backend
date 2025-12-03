using Identity.Application.Common.Interfaces.Services;
using Identity.Application.ReadModels;
using Identity.Domain.Entities;
using Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Services;

public class OrganizationUserLicenseProjectionService : IOrganizationUserLicenseProjectionService
{
    private readonly ApplicationDbContext _dbContext;

    public OrganizationUserLicenseProjectionService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task ApplyLicenseCreatedOrUpdatedAsync(
        OrganizationUser organizationUser,
        string licenseType,
        int subscriptionOrderId,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var projection = await _dbContext.OrganizationUserLicenseReadModels
            .SingleOrDefaultAsync(x => x.Id == organizationUser.Id, cancellationToken);

        if (projection == null)
        {
            projection = new OrganizationUserLicenseReadModel
            {
                Id = organizationUser.Id,
                OrganizationId = organizationUser.OrganizationId,
                UserId = organizationUser.UserId,
                HasActiveStudentLicense = false,
                HasActiveTeacherLicense = false,
                HasActiveAdminLicense = false,
                LastUpdatedAt = DateTime.UtcNow
            };

            await _dbContext.OrganizationUserLicenseReadModels.AddAsync(projection, cancellationToken);
        }

        UpdateFlags(projection, licenseType, subscriptionOrderId, isActive);
        projection.LastUpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task ApplyLicenseRevokedAsync(
        OrganizationUser organizationUser,
        string licenseType,
        int subscriptionOrderId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var projection = await _dbContext.OrganizationUserLicenseReadModels
            .SingleOrDefaultAsync(x => x.Id == organizationUser.Id, cancellationToken);

        if (projection == null)
        {
            return;
        }

        UpdateFlags(projection, licenseType, subscriptionOrderId, isActive: false);
        projection.LastUpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static void UpdateFlags(
        OrganizationUserLicenseReadModel projection,
        string licenseType,
        int subscriptionOrderId,
        bool isActive)
    {
        switch (licenseType)
        {
            case "Student":
                projection.HasActiveStudentLicense = isActive;
                projection.ActiveStudentSubscriptionOrderId = isActive
                    ? subscriptionOrderId
                    : null;
                break;
            case "Teacher":
                projection.HasActiveTeacherLicense = isActive;
                projection.ActiveTeacherSubscriptionOrderId = isActive
                    ? subscriptionOrderId
                    : null;
                break;
            case "OrganizationAdmin":
                projection.HasActiveAdminLicense = isActive;
                projection.ActiveAdminSubscriptionOrderId = isActive
                    ? subscriptionOrderId
                    : null;
                break;
            default:
                break;
        }
    }
}


