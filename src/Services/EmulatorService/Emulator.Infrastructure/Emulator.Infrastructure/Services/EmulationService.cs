using Emulator.Core.DTOs;
using Emulator.Core.Entities;
using Emulator.Core.Interfaces;

namespace Emulator.Infrastructure.Services;

/// <summary>
/// Service implementation for Emulation business logic
/// </summary>
public class EmulationService : IEmulationService
{
    private readonly IEmulationRepository _repository;
    private readonly IValidationService _validationService;

    public EmulationService(
        IEmulationRepository repository,
        IValidationService validationService)
    {
        _repository = repository;
        _validationService = validationService;
    }

    public async Task<EmulationDto> CreateEmulationAsync(CreateEmulationRequest request, string userId)
    {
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

        return MapToDto(emulation);
    }

    public async Task<EmulationDetailDto?> GetEmulationByIdAsync(
        string emulationId,
        bool includeTemplates = false,
        bool includeStatistics = false,
        string? version = null)
    {
        var emulation = await _repository.GetByIdAsync(emulationId);
        if (emulation == null) return null;

        return new EmulationDetailDto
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
    }

    public async Task<PagedResult<EmulationListDto>> ListEmulationsAsync(EmulationFilterParams filters)
    {
        var result = await _repository.GetPagedAsync(filters);

        return new PagedResult<EmulationListDto>
        {
            Items = result.Items.Select(e => new EmulationListDto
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
            Pagination = result.Pagination
        };
    }

    public async Task<EmulationDto> UpdateEmulationAsync(string emulationId, UpdateEmulationRequest request)
    {
        var emulation = await _repository.GetByIdAsync(emulationId);
        if (emulation == null)
            throw new KeyNotFoundException($"Emulation {emulationId} not found");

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

        return MapToDto(emulation);
    }

    public async Task DeleteEmulationAsync(string emulationId, bool permanent = false)
    {
        var exists = await _repository.ExistsAsync(emulationId);
        if (!exists)
            throw new KeyNotFoundException($"Emulation {emulationId} not found");

        await _repository.DeleteAsync(emulationId, permanent);
    }

    public async Task<object> PublishEmulationAsync(string emulationId)
    {
        var emulation = await _repository.GetByIdAsync(emulationId);
        if (emulation == null)
            throw new KeyNotFoundException($"Emulation {emulationId} not found");

        // Validate before publishing
        var validationResult = await _validationService.ValidateEmulationIntegrityAsync(emulation.Definition);
        if (!validationResult.Valid)
        {
            throw new InvalidOperationException($"Cannot publish emulation with validation errors: {string.Join(", ", validationResult.Errors.Select(e => e.Message))}");
        }

        emulation.Status = "published";
        emulation.PublishedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(emulation);

        return new
        {
            emulation.EmulationId,
            emulation.Status,
            emulation.PublishedAt
        };
    }

    public async Task<ValidationResult> ValidateEmulationAsync(string emulationId)
    {
        var emulation = await _repository.GetByIdAsync(emulationId);
        if (emulation == null)
            throw new KeyNotFoundException($"Emulation {emulationId} not found");

        return await _validationService.ValidateEmulationIntegrityAsync(emulation.Definition);
    }

    public async Task<List<VersionHistory>> GetVersionHistoryAsync(string emulationId)
    {
        var emulation = await _repository.GetByIdAsync(emulationId);
        if (emulation == null)
            throw new KeyNotFoundException($"Emulation {emulationId} not found");

        return emulation.VersionHistory;
    }

    public async Task<EmulationDto> DuplicateEmulationAsync(string emulationId, string userId)
    {
        var original = await _repository.GetByIdAsync(emulationId);
        if (original == null)
            throw new KeyNotFoundException($"Emulation {emulationId} not found");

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

        return MapToDto(duplicate);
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
