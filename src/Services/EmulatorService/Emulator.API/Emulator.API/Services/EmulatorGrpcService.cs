using Grpc.Core;
using Emulator.API.Protos;
using Emulator.Core.Interfaces;
using Emulator.Core.DTOs;
using System.Text.Json;

namespace Emulator.API.Services;

/// <summary>
/// gRPC service implementation for EmulatorService
/// </summary>
public class EmulatorGrpcService : Protos.EmulatorService.EmulatorServiceBase
{
    private readonly IEmulationService _emulationService;
    private readonly ILogger<EmulatorGrpcService> _logger;

    public EmulatorGrpcService(
        IEmulationService emulationService,
        ILogger<EmulatorGrpcService> logger)
    {
        _emulationService = emulationService;
        _logger = logger;
    }

    public override async Task<EmulationResponse> CreateEmulation(
        Protos.CreateEmulationRequest request,
        ServerCallContext context)
    {
        try
        {
            // TODO: Extract userId from JWT token in context
            var userId = "temp_user_id"; // context.GetHttpContext().User.FindFirst("sub")?.Value

            var definition = JsonSerializer.Deserialize<Core.Entities.EmulationDefinition>(request.DefinitionJson);

            var createRequest = new Core.DTOs.CreateEmulationRequest
            {
                Name = request.Name,
                Description = request.Description,
                Visibility = request.Visibility,
                Definition = definition!
            };

            var result = await _emulationService.CreateEmulationAsync(createRequest, userId);

            return new EmulationResponse
            {
                Success = true,
                EmulationId = result.EmulationId,
                Name = result.Name,
                Slug = result.Slug,
                Version = result.Version,
                Status = result.Status,
                Message = "Emulation created successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating emulation");
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }

    public override async Task<EmulationDetailResponse> GetEmulation(
        GetEmulationRequest request,
        ServerCallContext context)
    {
        try
        {
            var result = await _emulationService.GetEmulationByIdAsync(
                request.EmulationId,
                request.IncludeTemplates,
                request.IncludeStatistics,
                request.Version
            );

            if (result == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Emulation not found"));
            }

            return new EmulationDetailResponse
            {
                Success = true,
                EmulationId = result.EmulationId,
                Name = result.Name,
                Slug = result.Slug,
                Version = result.Version,
                Status = result.Status,
                DefinitionJson = JsonSerializer.Serialize(result.Definition),
                CreatedAt = result.CreatedAt.ToString("O"),
                UpdatedAt = result.UpdatedAt.ToString("O")
            };
        }
        catch (RpcException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting emulation {EmulationId}", request.EmulationId);
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }

    public override async Task<PagedEmulationsResponse> ListEmulations(
        ListEmulationsRequest request,
        ServerCallContext context)
    {
        try
        {
            var filters = new EmulationFilterParams
            {
                Page = request.Page > 0 ? request.Page : 1,
                Limit = request.Limit > 0 ? request.Limit : 20,
                Search = request.Search,
                Difficulty = request.Difficulty,
                Status = request.Status,
                Visibility = request.Visibility,
                SortBy = request.SortBy ?? "createdAt",
                SortOrder = request.SortOrder ?? "desc",
                Tags = request.Tags.ToList()
            };

            var result = await _emulationService.ListEmulationsAsync(filters);

            var response = new PagedEmulationsResponse
            {
                Success = true,
                Pagination = new Protos.PaginationInfo
                {
                    Page = result.Pagination.Page,
                    Limit = result.Pagination.Limit,
                    Total = result.Pagination.Total,
                    Pages = result.Pagination.Pages
                }
            };

            foreach (var item in result.Items)
            {
                response.Items.Add(new EmulationListItem
                {
                    EmulationId = item.EmulationId,
                    Name = item.Name,
                    Slug = item.Slug,
                    Description = item.Description ?? "",
                    Difficulty = item.Difficulty,
                    Status = item.Status,
                    CreatedAt = item.CreatedAt.ToString("O")
                });
            }

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing emulations");
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }

    public override async Task<EmulationResponse> UpdateEmulation(
        Protos.UpdateEmulationRequest request,
        ServerCallContext context)
    {
        try
        {
            Core.Entities.EmulationDefinition? definition = null;
            if (!string.IsNullOrEmpty(request.DefinitionJson))
            {
                definition = JsonSerializer.Deserialize<Core.Entities.EmulationDefinition>(request.DefinitionJson);
            }

            var updateRequest = new Core.DTOs.UpdateEmulationRequest
            {
                Name = request.Name,
                Description = request.Description,
                Definition = definition,
                Status = request.Status
            };

            var result = await _emulationService.UpdateEmulationAsync(request.EmulationId, updateRequest);

            return new EmulationResponse
            {
                Success = true,
                EmulationId = result.EmulationId,
                Name = result.Name,
                Slug = result.Slug,
                Version = result.Version,
                Status = result.Status,
                Message = "Emulation updated successfully"
            };
        }
        catch (KeyNotFoundException)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Emulation not found"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating emulation {EmulationId}", request.EmulationId);
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }

    public override async Task<DeleteResponse> DeleteEmulation(
        DeleteEmulationRequest request,
        ServerCallContext context)
    {
        try
        {
            await _emulationService.DeleteEmulationAsync(request.EmulationId, request.Permanent);

            return new DeleteResponse
            {
                Success = true,
                Message = request.Permanent ? "Emulation permanently deleted" : "Emulation soft deleted"
            };
        }
        catch (KeyNotFoundException)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Emulation not found"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting emulation {EmulationId}", request.EmulationId);
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }

    public override async Task<PublishResponse> PublishEmulation(
        PublishEmulationRequest request,
        ServerCallContext context)
    {
        try
        {
            var result = await _emulationService.PublishEmulationAsync(request.EmulationId);

            return new PublishResponse
            {
                Success = true,
                EmulationId = request.EmulationId,
                Status = "published",
                PublishedAt = DateTime.UtcNow.ToString("O")
            };
        }
        catch (InvalidOperationException ex)
        {
            throw new RpcException(new Status(StatusCode.FailedPrecondition, ex.Message));
        }
        catch (KeyNotFoundException)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Emulation not found"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing emulation {EmulationId}", request.EmulationId);
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }

    public override async Task<ValidationResultResponse> ValidateEmulation(
        ValidateEmulationRequest request,
        ServerCallContext context)
    {
        try
        {
            var result = await _emulationService.ValidateEmulationAsync(request.EmulationId);

            var response = new ValidationResultResponse
            {
                Success = true,
                Valid = result.Valid
            };

            foreach (var error in result.Errors)
            {
                response.Errors.Add(new Protos.ValidationError
                {
                    Type = error.Type,
                    Message = error.Message,
                    Location = error.Location ?? "",
                    ComponentId = error.ComponentId ?? ""
                });
            }

            foreach (var warning in result.Warnings)
            {
                response.Warnings.Add(new Protos.ValidationError
                {
                    Type = warning.Type,
                    Message = warning.Message,
                    Location = warning.Location ?? "",
                    ComponentId = warning.ComponentId ?? ""
                });
            }

            return response;
        }
        catch (KeyNotFoundException)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Emulation not found"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating emulation {EmulationId}", request.EmulationId);
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }

    public override async Task<EmulationResponse> DuplicateEmulation(
        DuplicateEmulationRequest request,
        ServerCallContext context)
    {
        try
        {
            // TODO: Extract userId from JWT token
            var userId = "temp_user_id";

            var result = await _emulationService.DuplicateEmulationAsync(request.EmulationId, userId);

            return new EmulationResponse
            {
                Success = true,
                EmulationId = result.EmulationId,
                Name = result.Name,
                Slug = result.Slug,
                Version = result.Version,
                Status = result.Status,
                Message = "Emulation duplicated successfully"
            };
        }
        catch (KeyNotFoundException)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Emulation not found"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error duplicating emulation {EmulationId}", request.EmulationId);
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }
}
