using System.Text.Json;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.ReadModels;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Services;

/// <summary>
/// Builds organization claims for JWT tokens
/// Creates the "organizations" claim with all user's organizations and subscriptions
/// </summary>
public class JwtOrganizationClaimsBuilder
{
    private readonly IOrganizationUserRepository _organizationUserRepository;
    private readonly IOrganizationUserLicenseReadRepository _licenseReadRepository;
    private readonly ILogger<JwtOrganizationClaimsBuilder> _logger;

    public JwtOrganizationClaimsBuilder(
        IOrganizationUserRepository organizationUserRepository,
        IOrganizationUserLicenseReadRepository licenseReadRepository,
        ILogger<JwtOrganizationClaimsBuilder> logger)
    {
        _organizationUserRepository = organizationUserRepository;
        _licenseReadRepository = licenseReadRepository;
        _logger = logger;
    }

    /// <summary>
    /// Build organizations claim for JWT token
    /// Returns a JSON string containing all organizations with their subscriptions
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>JSON string for organizations claim</returns>
    public async Task<string> BuildOrganizationsClaimAsync(Guid userId)
    {
        try
        {
            // Fetch all active organization memberships for the user
            var organizationUsers = await _organizationUserRepository.GetByUserIdAsync(
                userId,
                activeOnly: true
            );

            if (!organizationUsers.Any())
            {
                _logger.LogInformation(
                    "User {UserId} has no active organization memberships",
                    userId
                );
                return "[]";
            }

            // Group by organization ID to handle multi-subscription scenario
            var organizationGroups = new List<object>();

            foreach (var group in organizationUsers.GroupBy(ou => ou.OrganizationId))
            {
                var licenseProjections = await _licenseReadRepository.GetByOrganizationIdAsync(
                    group.Key,
                    CancellationToken.None);

                var licenseByOrgUserId = licenseProjections
                    .GroupBy(p => p.Id)
                    .ToDictionary(g => g.Key, g => g.First());

                var orgClaim = BuildOrganizationClaim(group.Key, group.ToList(), licenseByOrgUserId);
                organizationGroups.Add(orgClaim);
            }

            var json = JsonSerializer.Serialize(organizationGroups, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            _logger.LogDebug(
                "Built organizations claim for user {UserId} with {OrgCount} organizations",
                userId,
                organizationGroups.Count
            );

            return json;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error building organizations claim for user {UserId}",
                userId
            );
            return "[]";
        }
    }

    /// <summary>
    /// Build a single organization claim object    
    /// </summary>
    private object BuildOrganizationClaim(
        int organizationId,
        List<OrganizationUser> subscriptions,
        IReadOnlyDictionary<Guid, OrganizationUserLicenseReadModel> licenseByOrgUserId)
    {
        return new
        {
            id = organizationId,
            subscriptions = subscriptions
                .Select(ou =>
                {
                    licenseByOrgUserId.TryGetValue(ou.Id, out var projection);
                    return BuildSubscriptionClaim(ou, projection);
                })
                .ToList()
        };
    }

    /// <summary>
    /// Build a subscription claim object with role-specific properties
    /// </summary>
    private static object BuildSubscriptionClaim(
        OrganizationUser orgUser,
        OrganizationUserLicenseReadModel? projection)
    {
        // Get role-specific properties
        var roleProperties = orgUser.GetRoleProperties();

        var subscriptionId = ResolveSubscriptionId(orgUser.OrganizationRole, projection);

        return new
        {
            id = subscriptionId,
            role = orgUser.OrganizationRole.ToString(),
            properties = roleProperties,
            isActive = orgUser.IsActive
        };
    }

    /// <summary>
    /// Build simplified claim for scenarios where full data isn't needed
    /// Only includes org IDs and subscription IDs
    /// </summary>
    public async Task<List<(int OrganizationId, int SubscriptionId)>> GetUserOrganizationSubscriptionsAsync(Guid userId)
    {
        var organizationUsers = await _organizationUserRepository.GetByUserIdAsync(
            userId,
            activeOnly: true
        );

        var results = new List<(int OrganizationId, int SubscriptionId)>();

        foreach (var orgUser in organizationUsers)
        {
            var projection = await _licenseReadRepository.GetByOrganizationUserIdAsync(
                orgUser.Id,
                CancellationToken.None);

            var subscriptionId = ResolveSubscriptionId(orgUser.OrganizationRole, projection);
            if (subscriptionId.HasValue)
            {
                results.Add((orgUser.OrganizationId, subscriptionId.Value));
            }
        }

        return results;
    }

    private static int? ResolveSubscriptionId(
        OrganizationRole role,
        OrganizationUserLicenseReadModel? projection)
    {
        if (projection is null)
        {
            return null;
        }

        return role switch
        {
            OrganizationRole.Student => projection.ActiveStudentSubscriptionOrderId,
            OrganizationRole.Teacher => projection.ActiveTeacherSubscriptionOrderId,
            OrganizationRole.OrganizationAdmin => projection.ActiveAdminSubscriptionOrderId,
            _ => null
        };
    }
}
