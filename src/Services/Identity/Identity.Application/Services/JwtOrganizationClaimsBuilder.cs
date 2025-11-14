using System.Text.Json;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Services;

/// <summary>
/// Builds organization claims for JWT tokens
/// Creates the "organizations" claim with all user's organizations and subscriptions
/// </summary>
public class JwtOrganizationClaimsBuilder
{
    private readonly IOrganizationUserRepository _organizationUserRepository;
    private readonly ILogger<JwtOrganizationClaimsBuilder> _logger;

    public JwtOrganizationClaimsBuilder(
        IOrganizationUserRepository organizationUserRepository,
        ILogger<JwtOrganizationClaimsBuilder> logger)
    {
        _organizationUserRepository = organizationUserRepository;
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
            var organizationGroups = organizationUsers
                .GroupBy(ou => ou.OrganizationId)
                .Select(g => BuildOrganizationClaim(g.Key, g.ToList()))
                .ToList();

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
    private object BuildOrganizationClaim(int organizationId, List<OrganizationUser> subscriptions)
    {
        return new
        {
            OrganizationId = organizationId,
            Subscriptions = subscriptions.Select(BuildSubscriptionClaim).ToList()
        };
    }

    /// <summary>
    /// Build a subscription claim object with role-specific properties
    /// </summary>
    private object BuildSubscriptionClaim(OrganizationUser orgUser)
    {
        // Base subscription object
        var subscription = new Dictionary<string, object>
        {
            { "SubscriptionId", orgUser.SubscriptionOrderId },
            { "Role", orgUser.OrganizationRole },
            { "ClassId", orgUser.ClassId ?? string.Empty },
            { "IsActive", orgUser.IsActive }
        };

        // Add role-specific properties based on OrganizationRole
        var roleProperties = orgUser.GetRoleProperties();
        foreach (var prop in roleProperties)
        {
            subscription[prop.Key] = prop.Value;
        }

        return subscription;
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

        return organizationUsers
            .Select(ou => (ou.OrganizationId, ou.SubscriptionOrderId))
            .ToList();
    }
}
