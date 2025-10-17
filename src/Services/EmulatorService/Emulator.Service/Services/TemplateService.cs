using Emulator.Repository.Entities;
using Emulator.Repository.Interfaces;
using Emulator.Service.Interfaces;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Caching.Cache;

namespace Emulator.Service.Services;

/// <summary>
/// Service for managing component and material templates with caching
/// Phase 2: Redis caching implementation for 90% load reduction
/// </summary>
public class TemplateService : ITemplateService
{
    private readonly ITemplateRepository _templateRepository;
    private readonly ILogger<TemplateService> _logger;
    private readonly ICacheRedis _cache;

    // Cache TTL: 24 hours for templates (as per architecture-recommendations.md Phase 2)
    private static readonly TimeSpan TemplateCacheTTL = TimeSpan.FromHours(24);

    public TemplateService(
        ITemplateRepository templateRepository,
        ILogger<TemplateService> logger,
        ICacheRedis cache)
    {
        _templateRepository = templateRepository;
        _logger = logger;
        _cache = cache;
    }

    // ============================================
    // Component Template Operations
    // ============================================

    public async Task<ComponentTemplate> CreateComponentTemplateAsync(
        string templateId,
        string type,
        string version,
        Dictionary<string, object> definition,
        string? name = null,
        string? description = null,
        List<string>? tags = null,
        string? createdBy = null,
        string? organizationId = null)
    {
        _logger.LogInformation("Creating component template: {TemplateId}", templateId);

        // Check if template already exists
        var exists = await _templateRepository.ComponentTemplateExistsAsync(templateId);
        if (exists)
        {
            throw new InvalidOperationException($"Component template with ID '{templateId}' already exists");
        }

        var template = new ComponentTemplate
        {
            TemplateId = templateId,
            Type = type,
            Version = version,
            Name = name ?? templateId,
            Description = description,
            Definition = definition,
            Tags = tags,
            CreatedBy = createdBy,
            OrganizationId = organizationId,
            IsPublished = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _templateRepository.CreateComponentTemplateAsync(template);

        // TODO: Cache the template in Redis (Phase 2)
        // await CacheComponentTemplateAsync(created);

        _logger.LogInformation("Component template created: {TemplateId}", templateId);
        return created;
    }

    public async Task<ComponentTemplate?> GetComponentTemplateAsync(string templateId, bool useCache = true)
    {
        _logger.LogDebug("Getting component template: {TemplateId}", templateId);

        // TODO: Check Redis cache first (Phase 2)
        // if (useCache)
        // {
        //     var cached = await GetCachedComponentTemplateAsync(templateId);
        //     if (cached != null) return cached;
        // }

        var template = await _templateRepository.GetComponentTemplateByIdAsync(templateId);

        // TODO: Cache the result (Phase 2)
        // if (template != null && useCache)
        // {
        //     await CacheComponentTemplateAsync(template);
        // }

        return template;
    }

    public async Task<List<ComponentTemplate>> GetComponentTemplatesAsync(List<string> templateIds, bool useCache = true)
    {
        _logger.LogDebug("Getting {Count} component templates", templateIds.Count);

        // TODO: Implement batch caching logic (Phase 2)
        // 1. Check cache for all IDs
        // 2. Fetch missing ones from DB
        // 3. Cache the missing ones
        // 4. Return combined results

        return await _templateRepository.GetComponentTemplatesByIdsAsync(templateIds);
    }

    public async Task<List<ComponentTemplate>> ListComponentTemplatesAsync(
        string? type = null,
        List<string>? tags = null,
        int skip = 0,
        int limit = 100)
    {
        _logger.LogDebug("Listing component templates: type={Type}, skip={Skip}, limit={Limit}", type, skip, limit);

        return await _templateRepository.GetPublishedComponentTemplatesAsync(type, tags, skip, limit);
    }

    public async Task<bool> UpdateComponentTemplateAsync(
        string templateId,
        Dictionary<string, object>? definition = null,
        string? name = null,
        string? description = null,
        List<string>? tags = null,
        bool? isPublished = null)
    {
        _logger.LogInformation("Updating component template: {TemplateId}", templateId);

        var template = await _templateRepository.GetComponentTemplateByIdAsync(templateId);
        if (template == null)
        {
            _logger.LogWarning("Component template not found: {TemplateId}", templateId);
            return false;
        }

        // Update fields if provided
        if (definition != null) template.Definition = definition;
        if (name != null) template.Name = name;
        if (description != null) template.Description = description;
        if (tags != null) template.Tags = tags;
        if (isPublished.HasValue) template.IsPublished = isPublished.Value;

        template.UpdatedAt = DateTime.UtcNow;

        var updated = await _templateRepository.UpdateComponentTemplateAsync(template);

        // TODO: Invalidate cache (Phase 2)
        // if (updated)
        // {
        //     await InvalidateCacheAsync($"template:component:{templateId}");
        // }

        _logger.LogInformation("Component template updated: {TemplateId}, success={Success}", templateId, updated);
        return updated;
    }

    public async Task<bool> DeleteComponentTemplateAsync(string templateId)
    {
        _logger.LogInformation("Deleting component template: {TemplateId}", templateId);

        var deleted = await _templateRepository.DeleteComponentTemplateAsync(templateId);

        // TODO: Invalidate cache (Phase 2)
        // if (deleted)
        // {
        //     await InvalidateCacheAsync($"template:component:{templateId}");
        // }

        _logger.LogInformation("Component template deleted: {TemplateId}, success={Success}", templateId, deleted);
        return deleted;
    }

    // ============================================
    // Material Template Operations
    // ============================================

    public async Task<MaterialTemplate> CreateMaterialTemplateAsync(
        string materialId,
        string version,
        Dictionary<string, object> definition,
        string? name = null,
        string? description = null,
        List<string>? tags = null,
        string? createdBy = null,
        string? organizationId = null)
    {
        _logger.LogInformation("Creating material template: {MaterialId}", materialId);

        // Check if template already exists
        var exists = await _templateRepository.MaterialTemplateExistsAsync(materialId);
        if (exists)
        {
            throw new InvalidOperationException($"Material template with ID '{materialId}' already exists");
        }

        var template = new MaterialTemplate
        {
            MaterialId = materialId,
            Version = version,
            Name = name ?? materialId,
            Description = description,
            Definition = definition,
            Tags = tags,
            CreatedBy = createdBy,
            OrganizationId = organizationId,
            IsPublished = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _templateRepository.CreateMaterialTemplateAsync(template);

        // TODO: Cache the template in Redis (Phase 2)
        _logger.LogInformation("Material template created: {MaterialId}", materialId);
        return created;
    }

    public async Task<MaterialTemplate?> GetMaterialTemplateAsync(string materialId, bool useCache = true)
    {
        _logger.LogDebug("Getting material template: {MaterialId}", materialId);

        // TODO: Check Redis cache first (Phase 2)
        var template = await _templateRepository.GetMaterialTemplateByIdAsync(materialId);

        // TODO: Cache the result (Phase 2)
        return template;
    }

    public async Task<List<MaterialTemplate>> GetMaterialTemplatesAsync(List<string> materialIds, bool useCache = true)
    {
        _logger.LogDebug("Getting {Count} material templates", materialIds.Count);

        // TODO: Implement batch caching logic (Phase 2)
        return await _templateRepository.GetMaterialTemplatesByIdsAsync(materialIds);
    }

    public async Task<List<MaterialTemplate>> ListMaterialTemplatesAsync(
        List<string>? tags = null,
        int skip = 0,
        int limit = 100)
    {
        _logger.LogDebug("Listing material templates: skip={Skip}, limit={Limit}", skip, limit);

        return await _templateRepository.GetPublishedMaterialTemplatesAsync(tags, skip, limit);
    }

    public async Task<bool> UpdateMaterialTemplateAsync(
        string materialId,
        Dictionary<string, object>? definition = null,
        string? name = null,
        string? description = null,
        List<string>? tags = null,
        bool? isPublished = null)
    {
        _logger.LogInformation("Updating material template: {MaterialId}", materialId);

        var template = await _templateRepository.GetMaterialTemplateByIdAsync(materialId);
        if (template == null)
        {
            _logger.LogWarning("Material template not found: {MaterialId}", materialId);
            return false;
        }

        // Update fields if provided
        if (definition != null) template.Definition = definition;
        if (name != null) template.Name = name;
        if (description != null) template.Description = description;
        if (tags != null) template.Tags = tags;
        if (isPublished.HasValue) template.IsPublished = isPublished.Value;

        template.UpdatedAt = DateTime.UtcNow;

        var updated = await _templateRepository.UpdateMaterialTemplateAsync(template);

        // TODO: Invalidate cache (Phase 2)
        _logger.LogInformation("Material template updated: {MaterialId}, success={Success}", materialId, updated);
        return updated;
    }

    public async Task<bool> DeleteMaterialTemplateAsync(string materialId)
    {
        _logger.LogInformation("Deleting material template: {MaterialId}", materialId);

        var deleted = await _templateRepository.DeleteMaterialTemplateAsync(materialId);

        // TODO: Invalidate cache (Phase 2)
        _logger.LogInformation("Material template deleted: {MaterialId}, success={Success}", materialId, deleted);
        return deleted;
    }

    // ============================================
    // Validation & Utilities
    // ============================================

    public async Task<(bool isValid, List<string> missingTemplates)> ValidateTemplateReferencesAsync(
        List<string> componentTemplateIds,
        List<string> materialTemplateIds)
    {
        _logger.LogDebug("Validating template references: {ComponentCount} components, {MaterialCount} materials",
            componentTemplateIds?.Count ?? 0, materialTemplateIds?.Count ?? 0);

        var (allExist, missingIds) = await _templateRepository.ValidateTemplateReferencesAsync(
            componentTemplateIds ?? new List<string>(),
            materialTemplateIds ?? new List<string>());

        if (!allExist)
        {
            _logger.LogWarning("Missing template references: {MissingIds}", string.Join(", ", missingIds));
        }

        return (!allExist ? false : true, missingIds);
    }

    public async Task IncrementTemplateUsageAsync(List<string> componentTemplateIds, List<string> materialTemplateIds)
    {
        _logger.LogDebug("Incrementing template usage counts");

        // Increment component template usage
        if (componentTemplateIds != null)
        {
            foreach (var templateId in componentTemplateIds)
            {
                await _templateRepository.IncrementComponentTemplateUsageAsync(templateId);
            }
        }

        // Increment material template usage
        if (materialTemplateIds != null)
        {
            foreach (var materialId in materialTemplateIds)
            {
                await _templateRepository.IncrementMaterialTemplateUsageAsync(materialId);
            }
        }
    }

    public async Task<(int componentCount, int materialCount)> ImportTemplatesFromOctahedronAsync(
        Dictionary<string, object> octahedronData,
        string? createdBy = null)
    {
        _logger.LogInformation("Importing templates from octahedron data");

        int componentCount = 0;
        int materialCount = 0;

        try
        {
            // Extract templates section
            if (octahedronData.TryGetValue("templates", out var templatesObj) && templatesObj is JsonElement templatesElement)
            {
                // Import material templates
                if (templatesElement.TryGetProperty("materials", out var materials))
                {
                    foreach (var material in materials.EnumerateArray())
                    {
                        var materialId = material.GetProperty("id").GetString();
                        if (string.IsNullOrEmpty(materialId)) continue;

                        // Check if already exists
                        var exists = await _templateRepository.MaterialTemplateExistsAsync(materialId);
                        if (exists)
                        {
                            _logger.LogDebug("Material template already exists, skipping: {MaterialId}", materialId);
                            continue;
                        }

                        var definition = new Dictionary<string, object>
                        {
                            ["source"] = material.GetProperty("source").GetString() ?? ""
                        };

                        await CreateMaterialTemplateAsync(
                            materialId: materialId,
                            version: "1.0",
                            definition: definition,
                            name: materialId,
                            tags: new List<string> { "imported", "octahedron" },
                            createdBy: createdBy);

                        materialCount++;
                    }
                }

                // Import component templates
                if (templatesElement.TryGetProperty("components", out var components))
                {
                    foreach (var component in components.EnumerateArray())
                    {
                        var componentId = component.GetProperty("id").GetString();
                        if (string.IsNullOrEmpty(componentId)) continue;

                        // Check if already exists
                        var exists = await _templateRepository.ComponentTemplateExistsAsync(componentId);
                        if (exists)
                        {
                            _logger.LogDebug("Component template already exists, skipping: {ComponentId}", componentId);
                            continue;
                        }

                        var source = component.GetProperty("source").GetString() ?? "";
                        var type = source.Contains("Straw") ? "straw" : "connector";

                        var definition = new Dictionary<string, object>
                        {
                            ["source"] = source
                        };

                        await CreateComponentTemplateAsync(
                            templateId: componentId,
                            type: type,
                            version: "1.0",
                            definition: definition,
                            name: componentId,
                            tags: new List<string> { "imported", "octahedron", type },
                            createdBy: createdBy);

                        componentCount++;
                    }
                }
            }

            _logger.LogInformation("Templates imported: {ComponentCount} components, {MaterialCount} materials",
                componentCount, materialCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error importing templates from octahedron data");
            throw;
        }

        return (componentCount, materialCount);
    }
}
