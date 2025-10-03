using Emulator.Core.DTOs;

namespace Emulator.Core.Interfaces;

/// <summary>
/// Service interface for Emulation business logic
/// </summary>
public interface IEmulationService
{
    Task<EmulationDto> CreateEmulationAsync(CreateEmulationRequest request, string userId);
    Task<EmulationDetailDto?> GetEmulationByIdAsync(string emulationId, bool includeTemplates = false, bool includeStatistics = false, string? version = null);
    Task<PagedResult<EmulationListDto>> ListEmulationsAsync(EmulationFilterParams filters);
    Task<EmulationDto> UpdateEmulationAsync(string emulationId, UpdateEmulationRequest request);
    Task DeleteEmulationAsync(string emulationId, bool permanent = false);
    Task<object> PublishEmulationAsync(string emulationId);
    Task<ValidationResult> ValidateEmulationAsync(string emulationId);
    Task<List<Entities.VersionHistory>> GetVersionHistoryAsync(string emulationId);
    Task<EmulationDto> DuplicateEmulationAsync(string emulationId, string userId);
}
