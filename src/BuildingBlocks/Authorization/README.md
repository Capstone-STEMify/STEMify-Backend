# BuildingBlocks.Authorization

Organization-level permission system for STEMify multi-tenant architecture.

## Overview

This library provides a permission-based authorization system for organization-level access control in the STEMify platform. It supports:

- **Role-based permissions**: Student, Teacher, OrganizationAdmin
- **Fine-grained permissions**: Over 40 different permissions across categories
- **Multi-subscription support**: Users can have multiple roles in the same organization
- **Performance caching**: In-memory caching with 15-minute expiration
- **Permission inheritance**: Higher roles inherit permissions from lower roles

## Installation

Add the package reference to your project:

```xml
<ProjectReference Include="..\BuildingBlocks\Authorization\Authorization.csproj" />
```

## Quick Start

### 1. Register Services

In your `Program.cs` or `Startup.cs`:

```csharp
using BuildingBlocks.Authorization.Extensions;

// Add permission services and authorization handlers
builder.Services.AddOrganizationPermissions();

// Add authorization policies
builder.Services.AddOrganizationAuthorization(options =>
{
    // Optionally add specific permission policies
    options.AddPermissionPolicy("courses:create");
    options.AddPermissionPolicy("assignments:grade");

    // Or add all permission policies automatically
    options.AddAllOrganizationPermissionPolicies();
});

// Configure authentication with JWT Bearer
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // JWT configuration...
    });
```

### 2. Use in Controllers

#### Option A: Using RequirePermission Attribute (Recommended)

```csharp
using BuildingBlocks.Authorization.Attributes;
using BuildingBlocks.Authorization.Permissions;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    [HttpPost]
    [RequirePermission(OrganizationPermissions.CreateCourses)]
    public async Task<IActionResult> CreateCourse(CreateCourseRequest request)
    {
        // Only users with courses:create permission can access this
        // Authorization is handled automatically
        return Ok();
    }

    [HttpDelete("{id}")]
    [RequirePermission(OrganizationPermissions.DeleteCourses)]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        // Only users with courses:delete permission can access this
        return NoContent();
    }
}
```

#### Option B: Using Authorize Policy

```csharp
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
public class AssignmentsController : ControllerBase
{
    [HttpPost("{id}/grade")]
    [Authorize(Policy = "RequirePermission:assignments:grade")]
    public async Task<IActionResult> GradeAssignment(int id, GradeRequest request)
    {
        // Only users with assignments:grade permission can access this
        return Ok();
    }
}
```

#### Option C: Platform-Level Authorization

```csharp
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/admin/[controller]")]
[Authorize(Policy = "AdminOnly")] // Platform admin only
public class SystemConfigController : ControllerBase
{
    // All endpoints require platform admin role
}
```

### 3. Use Organization Context Helper

```csharp
using BuildingBlocks.Authorization.Helpers;

public class MyService
{
    private readonly OrganizationContext _orgContext;

    public MyService(OrganizationContext orgContext)
    {
        _orgContext = orgContext;
    }

    public async Task<IActionResult> DoSomething()
    {
        // Get current user's ID
        var userId = _orgContext.GetCurrentUserId();

        // Get active organization from request headers
        var organizationId = _orgContext.GetCurrentOrganizationId();

        // Get active subscription from request headers
        var subscriptionId = _orgContext.GetCurrentSubscriptionId();

        // Get user's role in current context
        var role = _orgContext.GetCurrentOrganizationRole();

        // Check if platform admin
        if (_orgContext.IsPlatformAdmin())
        {
            // Bypass organization-level checks
        }

        // Get all organizations user belongs to
        var organizations = _orgContext.GetUserOrganizations();

        return Ok();
    }
}
```

### 4. Use Permission Service Directly

```csharp
using BuildingBlocks.Authorization.Services;

public class MyService
{
    private readonly IPermissionService _permissionService;

    public MyService(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    public async Task<bool> CanUserDeleteCourse(Guid userId, int orgId, int subId)
    {
        return await _permissionService.HasPermissionAsync(
            userId,
            orgId,
            subId,
            OrganizationPermissions.DeleteCourses
        );
    }
}
```

## Request Headers

The authorization system requires client applications to send context headers with each request:

- **X-Active-Organization**: The organization ID the user is currently working in
- **X-Active-Subscription**: The subscription ID (and role) the user is currently using

### Example Request

```http
GET /api/courses HTTP/1.1
Host: api.stemify.com
Authorization: Bearer eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9...
X-Active-Organization: 123
X-Active-Subscription: 456
```

### JWT Token Structure

The JWT token contains an `organizations` claim with all user memberships:

```json
{
  "sub": "user-id-guid",
  "email": "user@example.com",
  "platform_role": "Member",
  "organizations": [
    {
      "organizationId": 123,
      "organizationName": "Example School",
      "subscriptions": [
        {
          "subscriptionId": 456,
          "role": "Teacher",
          "classId": "CS101",
          "isActive": true,
          "teacherSpecialization": "Computer Science"
        },
        {
          "subscriptionId": 789,
          "role": "Student",
          "classId": "MATH201",
          "isActive": true,
          "studentMajor": "Mathematics",
          "studentDateOfBirth": "2000-01-15"
        }
      ]
    }
  ]
}
```

## Permission Categories

### Organization Management
- `organization:view`
- `organization:update`
- `organization:delete`
- `organization:manage_settings`
- `organization:manage_billing`

### Member Management
- `members:view`
- `members:invite`
- `members:remove`
- `members:update_roles`
- `members:view_details`

### Course Management
- `courses:view`
- `courses:create`
- `courses:update`
- `courses:delete`
- `courses:publish`
- `courses:manage_content`

### Assignment Management
- `assignments:view`
- `assignments:create`
- `assignments:update`
- `assignments:delete`
- `assignments:grade`
- `assignments:view_submissions`

### Class Management
- `classes:view`
- `classes:create`
- `classes:update`
- `classes:delete`
- `classes:manage_enrollment`

### Student Permissions
- `student:view_own_profile`
- `student:update_own_profile`
- `student:enroll_classes`
- `student:submit_assignments`
- `student:view_own_grades`
- `student:view_course_materials`

### Teacher Permissions
- `teacher:view_dashboard`
- `teacher:manage_own_classes`
- `teacher:view_student_progress`
- `teacher:export_grades`

### Analytics & Reporting
- `analytics:view`
- `reports:view`
- `reports:export`
- `audit:view_logs`

## Role Permissions

### Student
- Can view courses and course materials
- Can submit assignments and view own grades
- Can manage own profile
- Limited organization visibility

### Teacher
- All Student permissions
- Can create and manage courses, assignments, classes
- Can grade assignments
- Can view student progress and analytics
- Can send notifications

### OrganizationAdmin
- All Teacher permissions
- Full organization management
- Member and subscription management
- Billing and settings access
- Audit log viewing

## Multi-Subscription Support

Users can have multiple subscriptions with different roles in the same organization:

```csharp
// Check permission in specific subscription
await _permissionService.HasPermissionAsync(userId, orgId, subscriptionId, permission);

// Check if user has permission in ANY subscription
await _permissionService.HasPermissionInOrganizationAsync(userId, orgId, permission);

// Get all permissions across all subscriptions
var allPermissions = await _permissionService.GetUserPermissionsInOrganizationAsync(userId, orgId);
```

## Caching

Permissions are cached for 15 minutes to improve performance:

```csharp
// Invalidate cache when user roles change
_permissionService.InvalidateUserCache(userId, organizationId);

// Clear all cache (use sparingly)
_permissionService.ClearCache();
```

## Advanced Usage

### Get all permissions for a role

```csharp
using BuildingBlocks.Authorization.Permissions;

var teacherPermissions = RolePermissionsMapping.GetPermissionsForRole("Teacher");
```

### Check which roles have a permission

```csharp
var rolesWithDeleteCourse = RolePermissionsMapping.GetRolesWithPermission(
    OrganizationPermissions.DeleteCourses
);
// Returns: ["Teacher", "OrganizationAdmin"]
```

### Get permissions grouped by category

```csharp
var permissionsByCategory = OrganizationPermissions.GetPermissionsByCategory();
// Returns: Dictionary<string, List<string>>
// {
//   "organization": ["organization:view", "organization:update", ...],
//   "courses": ["courses:view", "courses:create", ...],
//   ...
// }
```

## Authorization Handler Flow

The permission-based authorization follows this flow:

1. **Request arrives** with JWT token and context headers (X-Active-Organization, X-Active-Subscription)
2. **Controller attribute** triggers authorization (e.g., `[RequirePermission("courses:create")]`)
3. **OrganizationPermissionHandler** is invoked:
   - Validates user is authenticated
   - Checks if user is platform admin (bypass if true)
   - Extracts organization and subscription context from headers or route values
   - Parses `organizations` claim from JWT token
   - Validates user belongs to the organization and subscription
   - Validates subscription is active
4. **PermissionService** checks if user's role has the required permission (with 15-min cache)
5. **Result** is returned: Success or Fail

### Authorization Handler Customization

You can create custom requirements and handlers:

```csharp
using BuildingBlocks.Authorization.Requirements;
using Microsoft.AspNetCore.Authorization;

// Custom requirement
public class MinimumRoleRequirement : IAuthorizationRequirement
{
    public string MinimumRole { get; }

    public MinimumRoleRequirement(string minimumRole)
    {
        MinimumRole = minimumRole;
    }
}

// Custom handler
public class MinimumRoleHandler : AuthorizationHandler<MinimumRoleRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        MinimumRoleRequirement requirement)
    {
        // Your custom logic here
        return Task.CompletedTask;
    }
}

// Register in DI
builder.Services.AddScoped<IAuthorizationHandler, MinimumRoleHandler>();
```

## TODO: Integration with OrganizationUserRepository

The `PermissionService` currently has placeholder implementations for `ComputePermissionsAsync` and `ComputeOrganizationPermissionsAsync`.

To complete the implementation:

1. Create `IOrganizationUserRepository` interface
2. Inject repository into `PermissionService`
3. Implement actual database queries to fetch user roles

Example:

```csharp
public class PermissionService : IPermissionService
{
    private readonly IOrganizationUserRepository _orgUserRepository;

    public PermissionService(
        IMemoryCache cache,
        ILogger<PermissionService> logger,
        IOrganizationUserRepository orgUserRepository)
    {
        _cache = cache;
        _logger = logger;
        _orgUserRepository = orgUserRepository;
    }

    private async Task<HashSet<string>> ComputePermissionsAsync(...)
    {
        var orgUser = await _orgUserRepository.GetByUserAndSubscriptionAsync(
            userId, organizationId, subscriptionId);

        if (orgUser == null || !orgUser.IsActive)
            return new HashSet<string>();

        return RolePermissionsMapping.GetPermissionsForRole(orgUser.OrganizationRole);
    }
}
```

## License

Internal use only - STEMify Platform
