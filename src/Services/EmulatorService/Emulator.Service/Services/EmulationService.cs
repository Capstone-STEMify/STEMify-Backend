using Emulator.Repository.Models;
using Emulator.Service.Interfaces;
using Emulator.Repository.Entities;
using Shared.SeedWork;
using Emulator.Repository.Interfaces;
using Caching.Cache;
using Microsoft.Extensions.Logging;

namespace Emulator.Service.Services;

/// <summary>
/// Service implementation for Emulation business logic
/// </summary>
public class EmulationService : IEmulationService
{
    private readonly IEmulationRepository _repository;
    private readonly IValidationService _validationService;
    private readonly ICacheRedis _cache;
    private readonly ILogger<EmulationService> _logger;

    // - Published emulations: 1 hour
    // - Draft emulations: 15 minutes
    private static readonly TimeSpan PublishedEmulationCacheTTL = TimeSpan.FromHours(1);
    private static readonly TimeSpan DraftEmulationCacheTTL = TimeSpan.FromMinutes(15);

    public EmulationService(
        IEmulationRepository repository,
        IValidationService validationService,
        ICacheRedis cache,
        ILogger<EmulationService> logger)
    {
        _repository = repository;
        _validationService = validationService;
        _cache = cache;
        _logger = logger;
    }

    public async Task<ApiResult<EmulationDto>> CreateEmulationAsync(CreateEmulationRequest request, string userId)
    {
        try
        {
            _logger.LogInformation("Creating emulation: {Name} for user: {UserId}", request.Name, userId);

            // Generate unique IDs
            var emulationId = $"emu_{Guid.NewGuid().ToString("N")[..12]}";
            var slug = GenerateSlug(request.Name);

            // Calculate statistics
            var statistics = CalculateStatistics(request.Definition);

            var emulation = new Emulation
            {
                EmulationId = emulationId,
                Name = request.Name,
                Slug = slug,
                Description = request.Description,
                CreatedBy = userId,
                Visibility = request.Visibility,
                Definition = request.Definition,
                Statistics = statistics,
                Status = "draft",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _repository.CreateAsync(emulation);

            var cacheKey = $"{CacheKeys.Key_Emulation_By_Id}:{emulationId}";
            await _cache.SetAsync(cacheKey, emulation, DraftEmulationCacheTTL);
            _logger.LogDebug("Cached emulation: {CacheKey} with TTL: {TTL}min", cacheKey, DraftEmulationCacheTTL.TotalMinutes);

            _logger.LogInformation("Emulation created: {EmulationId}", emulationId);
            return ApiResult<EmulationDto>.Succeeded(MapToDto(emulation), "Emulation created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create emulation: {Name}", request.Name);
            return ApiResult<EmulationDto>.Failed($"Failed to create emulation: {ex.Message}");
        }
    }

    public async Task<ApiResult<EmulationDetailDto?>> GetEmulationByIdAsync(
        string emulationId,
        bool includeTemplates = false,
        bool includeStatistics = false,
        string? version = null)
    {
        try
        {
            _logger.LogDebug("Getting emulation: {EmulationId}", emulationId);

            var cacheKey = $"{CacheKeys.Key_Emulation_By_Id}:{emulationId}";
            var cachedEmulation = await _cache.GetAsync<Emulation>(cacheKey);

            Emulation? emulation;
            if (cachedEmulation != null)
            {
                _logger.LogDebug("Cache hit for emulation: {EmulationId}", emulationId);
                emulation = cachedEmulation;
            }
            else
            {
                _logger.LogDebug("Cache miss for emulation: {EmulationId}", emulationId);

                // Fetch from database
                emulation = await _repository.GetByIdAsync(emulationId);

                if (emulation == null)
                    return ApiResult<EmulationDetailDto?>.Failed("Emulation not found", 404);

                // Cache the result with appropriate TTL based on status
                var cacheTTL = emulation.Status == "published"
                    ? PublishedEmulationCacheTTL
                    : DraftEmulationCacheTTL;

                await _cache.SetAsync(cacheKey, emulation, cacheTTL);
                _logger.LogDebug("Cached emulation from DB: {EmulationId} with TTL: {TTL}min",
                    emulationId, cacheTTL.TotalMinutes);
            }

            var result = new EmulationDetailDto
            {
                EmulationId = emulation.EmulationId,
                Name = emulation.Name,
                Slug = emulation.Slug,
                Version = emulation.Version,
                Status = emulation.Status,
                Statistics = emulation.Statistics,
                CreatedAt = emulation.CreatedAt,
                UpdatedAt = emulation.UpdatedAt,
                Definition = emulation.Definition,
                CreatedBy = new UserInfo
                {
                    UserId = emulation.CreatedBy,
                    Name = "Unknown User" // TODO: Fetch from Identity service
                }
            };

            return ApiResult<EmulationDetailDto?>.Succeeded(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get emulation: {EmulationId}", emulationId);
            return ApiResult<EmulationDetailDto?>.Failed($"Failed to get emulation: {ex.Message}");
        }
    }

    public async Task<ApiResult<PagedResult<EmulationListDto>>> ListEmulationsAsync(EmulationFilterParams filters)
    {
        try
        {
            var result = await _repository.GetPagedAsync(filters);

            var pagedResult = new PagedResult<EmulationListDto>(
                result.Items.Select(e => new EmulationListDto
                {
                    EmulationId = e.EmulationId,
                    Name = e.Name,
                    Slug = e.Slug,
                    Description = e.Description,
                    Difficulty = e.Definition.Metadata.Difficulty,
                    Statistics = e.Statistics,
                    CreatedAt = e.CreatedAt,
                    Status = e.Status,
                    CreatedBy = new UserInfo
                    {
                        UserId = e.CreatedBy,
                        Name = "Unknown User" // TODO: Fetch from Identity service
                    }
                }).ToList(),
                result.TotalCount,
                result.PageNumber,
                result.PageSize
            );

            return ApiResult<PagedResult<EmulationListDto>>.Succeeded(pagedResult);
        }
        catch (Exception ex)
        {
            return ApiResult<PagedResult<EmulationListDto>>.Failed($"Failed to list emulations: {ex.Message}");
        }
    }

    public async Task<ApiResult<EmulationDto>> UpdateEmulationAsync(string emulationId, UpdateEmulationRequest request)
    {
        try
        {
            _logger.LogInformation("Updating emulation: {EmulationId}", emulationId);

            var emulation = await _repository.GetByIdAsync(emulationId);
            if (emulation == null)
                return ApiResult<EmulationDto>.Failed("Emulation not found", 404);

            // Update fields
            if (!string.IsNullOrEmpty(request.Name))
                emulation.Name = request.Name;

            if (request.Description != null)
                emulation.Description = request.Description;

            if (request.Definition != null)
            {
                emulation.Definition = request.Definition;
                emulation.Statistics = CalculateStatistics(request.Definition);
            }

            if (!string.IsNullOrEmpty(request.Status))
                emulation.Status = request.Status;

            emulation.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(emulation);

            var cacheKey = $"{CacheKeys.Key_Emulation_By_Id}:{emulationId}";
            await _cache.ClearAsync(cacheKey);
            _logger.LogDebug("Invalidated cache for emulation: {EmulationId}", emulationId);

            _logger.LogInformation("Emulation updated: {EmulationId}", emulationId);
            return ApiResult<EmulationDto>.Succeeded(MapToDto(emulation), "Emulation updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update emulation: {EmulationId}", emulationId);
            return ApiResult<EmulationDto>.Failed($"Failed to update emulation: {ex.Message}");
        }
    }

    public async Task<ApiResult> DeleteEmulationAsync(string emulationId, bool permanent = false)
    {
        try
        {
            _logger.LogInformation("Deleting emulation: {EmulationId} (permanent: {Permanent})", emulationId, permanent);

            var exists = await _repository.ExistsAsync(emulationId);
            if (!exists)
                return ApiResult.Failed("Emulation not found", 404);

            await _repository.DeleteAsync(emulationId, permanent);

            var cacheKey = $"{CacheKeys.Key_Emulation_By_Id}:{emulationId}";
            await _cache.ClearAsync(cacheKey);
            _logger.LogDebug("Invalidated cache for deleted emulation: {EmulationId}", emulationId);

            _logger.LogInformation("Emulation deleted: {EmulationId}", emulationId);
            return ApiResult.Success(permanent ? "Emulation permanently deleted" : "Emulation soft deleted");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete emulation: {EmulationId}", emulationId);
            return ApiResult.Failed($"Failed to delete emulation: {ex.Message}");
        }
    }

    public async Task<ApiResult<object>> PublishEmulationAsync(string emulationId)
    {
        try
        {
            _logger.LogInformation("Publishing emulation: {EmulationId}", emulationId);

            var emulation = await _repository.GetByIdAsync(emulationId);
            if (emulation == null)
                return ApiResult<object>.Failed("Emulation not found", 404);

            // Validate before publishing
            var validationResult = await _validationService.ValidateEmulationIntegrityAsync(emulation.Definition);
            if (!validationResult.Valid)
            {
                return ApiResult<object>.Failed($"Cannot publish emulation with validation errors: {string.Join(", ", validationResult.Errors.Select(e => e.Message))}");
            }

            emulation.Status = "published";
            emulation.PublishedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(emulation);

            var cacheKey = $"{CacheKeys.Key_Emulation_By_Id}:{emulationId}";
            await _cache.ClearAsync(cacheKey);
            await _cache.SetAsync(cacheKey, emulation, PublishedEmulationCacheTTL);
            _logger.LogDebug("Re-cached published emulation: {EmulationId} with TTL: {TTL}min",
                emulationId, PublishedEmulationCacheTTL.TotalMinutes);

            var result = new
            {
                emulation.EmulationId,
                emulation.Status,
                emulation.PublishedAt
            };

            _logger.LogInformation("Emulation published: {EmulationId}", emulationId);
            return ApiResult<object>.Succeeded(result, "Emulation published successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish emulation: {EmulationId}", emulationId);
            return ApiResult<object>.Failed($"Failed to publish emulation: {ex.Message}");
        }
    }

    public async Task<ApiResult<ValidationResult>> ValidateEmulationAsync(string emulationId)
    {
        try
        {
            var emulation = await _repository.GetByIdAsync(emulationId);
            if (emulation == null)
                return ApiResult<ValidationResult>.Failed("Emulation not found", 404);

            var result = await _validationService.ValidateEmulationIntegrityAsync(emulation.Definition);
            return ApiResult<ValidationResult>.Succeeded(result);
        }
        catch (Exception ex)
        {
            return ApiResult<ValidationResult>.Failed($"Failed to validate emulation: {ex.Message}");
        }
    }

    public async Task<ApiResult<List<VersionHistory>>> GetVersionHistoryAsync(string emulationId)
    {
        try
        {
            var emulation = await _repository.GetByIdAsync(emulationId);
            if (emulation == null)
                return ApiResult<List<VersionHistory>>.Failed("Emulation not found", 404);

            return ApiResult<List<VersionHistory>>.Succeeded(emulation.VersionHistory);
        }
        catch (Exception ex)
        {
            return ApiResult<List<VersionHistory>>.Failed($"Failed to get version history: {ex.Message}");
        }
    }

    public async Task<ApiResult<EmulationDto>> DuplicateEmulationAsync(string emulationId, string userId)
    {
        try
        {
            var original = await _repository.GetByIdAsync(emulationId);
            if (original == null)
                return ApiResult<EmulationDto>.Failed("Emulation not found", 404);

            var duplicateId = $"emu_{Guid.NewGuid().ToString("N")[..12]}";
            var duplicateName = $"{original.Name} (Copy)";
            var slug = GenerateSlug(duplicateName);

            var duplicate = new Emulation
            {
                EmulationId = duplicateId,
                Name = duplicateName,
                Slug = slug,
                Description = original.Description,
                CreatedBy = userId,
                Visibility = "private",
                Definition = original.Definition,
                Statistics = original.Statistics,
                Status = "draft",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _repository.CreateAsync(duplicate);

            return ApiResult<EmulationDto>.Succeeded(MapToDto(duplicate), "Emulation duplicated successfully");
        }
        catch (Exception ex)
        {
            return ApiResult<EmulationDto>.Failed($"Failed to duplicate emulation: {ex.Message}");
        }
    }

    // Helper methods
    private EmulationDto MapToDto(Emulation emulation)
    {
        return new EmulationDto
        {
            EmulationId = emulation.EmulationId,
            Name = emulation.Name,
            Slug = emulation.Slug,
            Version = emulation.Version,
            Status = emulation.Status,
            Statistics = emulation.Statistics,
            CreatedAt = emulation.CreatedAt,
            UpdatedAt = emulation.UpdatedAt
        };
    }

    private string GenerateSlug(string name)
    {
        return name.ToLower()
            .Replace(" ", "-")
            .Replace("_", "-")
            + "-" + Guid.NewGuid().ToString("N")[..6];
    }

    private EmulationStatistics CalculateStatistics(EmulationDefinition definition)
    {
        var strawCount = definition.Instances.Straws.Sum(g => g.Instances.Count);
        var connectorCount = definition.Instances.Connectors.Sum(g => g.Instances.Count);
        var connectionCount = definition.Connections.Values.Sum(c => c.Count);

        return new EmulationStatistics
        {
            InstanceCount = new InstanceCount
            {
                Straws = strawCount,
                Connectors = connectorCount,
                Total = strawCount + connectorCount
            },
            ConnectionCount = connectionCount,
            ActionCount = definition.Actions.Count,
            ActivityCount = definition.Activities.Count,
            EstimatedComplexity = CalculateComplexity(strawCount + connectorCount, connectionCount)
        };
    }

    private string CalculateComplexity(int instanceCount, int connectionCount)
    {
        var totalComplexity = instanceCount + (connectionCount * 2);
        return totalComplexity switch
        {
            < 50 => "low",
            < 150 => "medium",
            _ => "high"
        };
    }
}