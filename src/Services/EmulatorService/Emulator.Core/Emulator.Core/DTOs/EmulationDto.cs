using Emulator.Core.Entities;

namespace Emulator.Core.DTOs;

/// <summary>
/// Request DTO for creating emulation
/// </summary>
public class CreateEmulationRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Visibility { get; set; } = "private";
    public EmulationDefinition Definition { get; set; } = new();
}

/// <summary>
/// Request DTO for updating emulation
/// </summary>
public class UpdateEmulationRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public EmulationDefinition? Definition { get; set; }
    public string? Status { get; set; }
}

/// <summary>
/// Filter parameters for listing emulations
/// </summary>
public class EmulationFilterParams
{
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 20;
    public string? Search { get; set; }
    public string? Difficulty { get; set; }
    public string? Status { get; set; }
    public string? Visibility { get; set; }
    public string SortBy { get; set; } = "createdAt";
    public string SortOrder { get; set; } = "desc";
    public List<string>? Tags { get; set; }
}

/// <summary>
/// Basic emulation DTO
/// </summary>
public class EmulationDto
{
    public string EmulationId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public EmulationStatistics Statistics { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// Emulation list item DTO
/// </summary>
public class EmulationListDto
{
    public string EmulationId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Difficulty { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public EmulationStatistics Statistics { get; set; } = new();
    public UserInfo CreatedBy { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
}

/// <summary>
/// Detailed emulation DTO with full definition
/// </summary>
public class EmulationDetailDto : EmulationDto
{
    public EmulationDefinition Definition { get; set; } = new();
    public UserInfo CreatedBy { get; set; } = new();
}

/// <summary>
/// User info DTO
/// </summary>
public class UserInfo
{
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Avatar { get; set; }
}
