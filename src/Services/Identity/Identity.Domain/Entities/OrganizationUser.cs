using Identity.Domain.Common;
using Identity.Domain.Enums;
using Identity.Domain.Events;

namespace Identity.Domain.Entities;

/// <summary>
/// Junction entity representing the relationship between a User and an Organization
/// </summary>
public class OrganizationUser : BaseEntity<Guid>
{
    // Organization reference (from Order Service)
    public int OrganizationId { get; private set; } // No FK constraint - references Order.Organization

    // User reference (local to Identity Service)
    public Guid UserId { get; private set; } // FK to ApplicationUser

    public ApplicationUser User { get; private set; } = null!;

    // Role within organization (different from platform UserRole)
    public OrganizationRole OrganizationRole { get; private set; }

    // License assignment reference (from Order Service)
    public string? LicenseAssignmentId { get; private set; } // References Order.LicenseAssignment.Id

    // License information (denormalized)
    public string LicenseType { get; private set; } = string.Empty; // "Student", "Teacher", "OrganizationAdmin"
    public int? SubscriptionOrderId { get; private set; } // References Order.OrganizationSubscriptionOrder.Id

    // Optional class/group assignment
    public string? ClassId { get; private set; }

    // Metadata
    public DateTime JoinedAt { get; private set; }
    public DateTime? LeftAt { get; private set; }
    public bool IsActive { get; private set; }

    private OrganizationUser() { }

    /// <summary>
    /// Called when user accepts invitation or is manually added
    /// </summary>
    public static OrganizationUser Create(
        int organizationId,
        Guid userId,
        OrganizationRole organizationRole,
        string licenseType,
        string? licenseAssignmentId = null,
        int? subscriptionOrderId = null,
        string? classId = null)
    {
        var orgUser = new OrganizationUser
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            UserId = userId,
            OrganizationRole = organizationRole,
            LicenseType = licenseType,
            LicenseAssignmentId = licenseAssignmentId,
            SubscriptionOrderId = subscriptionOrderId,
            ClassId = classId,
            JoinedAt = DateTime.UtcNow,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        orgUser.AddDomainEvent(new UserJoinedOrganizationEvent(
            userId: userId,
            organizationId: organizationId,
            organizationRole: organizationRole,
            licenseType: licenseType,
            licenseAssignmentId: licenseAssignmentId,
            joinedAt: orgUser.JoinedAt
        ));

        return orgUser;
    }

    public static OrganizationUser CreatePending(
        int organizationId,
        Guid userId,
        OrganizationRole organizationRole,
        string licenseType,
        string? licenseAssignmentId = null,
        int? subscriptionOrderId = null,
        string? classId = null)
    {
        var orgUser = new OrganizationUser
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            UserId = userId,
            OrganizationRole = organizationRole,
            LicenseType = licenseType,
            LicenseAssignmentId = licenseAssignmentId,
            SubscriptionOrderId = subscriptionOrderId,
            ClassId = classId,
            JoinedAt = DateTime.UtcNow,
            IsActive = false, 
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        return orgUser;
    }

    /// <summary>
    /// Activate pending organization user 
    /// </summary>
    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new UserJoinedOrganizationEvent(
            userId: UserId,
            organizationId: OrganizationId,
            organizationRole: OrganizationRole,
            licenseType: LicenseType,
            licenseAssignmentId: LicenseAssignmentId,
            joinedAt: JoinedAt
        ));
    }

    /// <summary>
    /// Update license assignment information
    /// Called when license is assigned from Order Service
    /// </summary>
    public void UpdateLicenseAssignment(string licenseAssignmentId, int subscriptionOrderId)
    {
        if (string.IsNullOrWhiteSpace(licenseAssignmentId))
            throw new ArgumentException("License assignment ID cannot be empty", nameof(licenseAssignmentId));

        LicenseAssignmentId = licenseAssignmentId;
        SubscriptionOrderId = subscriptionOrderId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sync license information from LicenseAssignment event (from Order Service)
    /// Called when LicenseAssignment is created/activated/revoked
    /// </summary>
    public void SyncLicenseFromAssignment(
        string licenseAssignmentId,
        int subscriptionOrderId,
        string licenseType,
        bool isActive)
    {
        if (string.IsNullOrWhiteSpace(licenseAssignmentId))
            throw new ArgumentException("License assignment ID cannot be empty", nameof(licenseAssignmentId));

        LicenseAssignmentId = licenseAssignmentId;
        SubscriptionOrderId = subscriptionOrderId;
        LicenseType = licenseType; // Sync denormalized data
        UpdatedAt = DateTime.UtcNow;

        // Sync IsActive status with LicenseAssignment status
        if (isActive && !IsActive)
        {
            // License is active, activate OrganizationUser if not already active
            IsActive = true;
            if (LeftAt.HasValue)
            {
                LeftAt = null; // Clear left date if reactivating
            }
        }
        else if (!isActive && IsActive)
        {
            // License is revoked, deactivate OrganizationUser
            IsActive = false;
            if (!LeftAt.HasValue)
            {
                LeftAt = DateTime.UtcNow; // Set left date if not already set
            }
        }
    }

    /// <summary>
    /// Sync when license is activated (from LicenseAssignmentActivatedEvent)
    /// </summary>
    public void SyncLicenseActivated(
        string licenseAssignmentId,
        int subscriptionOrderId,
        string licenseType)
    {
        SyncLicenseFromAssignment(licenseAssignmentId, subscriptionOrderId, licenseType, isActive: true);
    }

    /// <summary>
    /// Sync when license is revoked (from LicenseAssignmentRevokedEvent)
    /// </summary>
    public void SyncLicenseRevoked(
        string licenseAssignmentId,
        int subscriptionOrderId,
        string licenseType)
    {
        SyncLicenseFromAssignment(licenseAssignmentId, subscriptionOrderId, licenseType, isActive: false);
    }

    /// <summary>
    /// Update class assignment
    /// </summary>
    public void UpdateClassAssignment(string? classId)
    {
        ClassId = classId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Promote user to organization admin
    /// Business rule: Only Members can be promoted
    /// </summary>
    public void PromoteToAdmin()
    {
        if (OrganizationRole == OrganizationRole.Owner)
            throw new InvalidOperationException("Owner cannot be changed");

        OrganizationRole = OrganizationRole.Admin;
        UpdatedAt = DateTime.UtcNow;

        // Domain event
        // AddDomainEvent(new UserPromotedToOrgAdminEvent(UserId, OrganizationId));
    }

    /// <summary>
    /// Demote admin to regular member
    /// Business rule: Only Admins can be demoted
    /// </summary>
    public void DemoteToMember()
    {
        if (OrganizationRole != OrganizationRole.Admin)
            throw new InvalidOperationException("Only admins can be demoted to member");

        OrganizationRole = OrganizationRole.Member;
        UpdatedAt = DateTime.UtcNow;

        // Domain event
        // AddDomainEvent(new UserDemotedToMemberEvent(UserId, OrganizationId));
    }

    /// <summary>
    /// Remove user from organization
    /// Business rule: Cannot remove owner
    /// </summary>
    public void RemoveFromOrganization()
    {
        if (OrganizationRole == OrganizationRole.Owner)
            throw new InvalidOperationException("Cannot remove organization owner");

        IsActive = false;
        LeftAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        // Domain event
        // AddDomainEvent(new UserLeftOrganizationEvent(UserId, OrganizationId));
    }

    /// <summary>
    /// Reactivate user in organization
    /// </summary>
    public void Reactivate()
    {
        if (IsActive)
            throw new InvalidOperationException("User is already active in organization");

        IsActive = true;
        LeftAt = null;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Check if user has admin privileges in organization
    /// </summary>
    public bool IsOrgAdmin()
    {
        return OrganizationRole == OrganizationRole.Admin || OrganizationRole == OrganizationRole.Owner;
    }

    /// <summary>
    /// Check if user is organization owner
    /// </summary>
    public bool IsOwner()
    {
        return OrganizationRole == OrganizationRole.Owner;
    }

    /// <summary>
    /// Get membership duration
    /// </summary>
    public TimeSpan GetMembershipDuration()
    {
        var endDate = LeftAt ?? DateTime.UtcNow;
        return endDate - JoinedAt;
    }
}
