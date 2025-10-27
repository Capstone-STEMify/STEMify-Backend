using Grpc.Core;
using Emulator.API.Protos;
using Emulator.Service.Interfaces;
using Emulator.Repository.Models;
using Shared.SeedWork;
using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using Emulator.API.Utilities;

namespace Emulator.API.Services
{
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
                var userId = "64fa3b9c8e4a2f6c1d0b9e37"; // context.GetHttpContext().User.FindFirst("sub")?.Value

                // Handle empty or null definition_json
                if (string.IsNullOrEmpty(request.DefinitionJson))
                {
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "definition_json is required"));
                }

                // Use shared JsonSerializerOptions from JsonElementConverter utility
                var definition = JsonSerializer.Deserialize<Emulator.Repository.Entities.EmulationDefinition>(
                    request.DefinitionJson,
                    JsonElementConverter.DefaultOptions);

                if (definition == null)
                {
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid definition_json format"));
                }

                var createRequest = new Emulator.Repository.Models.CreateEmulationRequest
                {
                    Name = request.Name,
                    Description = request.Description,
                    Visibility = request.Visibility,
                    Definition = definition
                };

                var result = await _emulationService.CreateEmulationAsync(createRequest, userId);

                if (!result.IsSucceeded)
                {
                    throw new RpcException(new Status(StatusCode.Internal, result.Message ?? "Failed to create emulation"));
                }

                return new EmulationResponse
                {
                    Success = true,
                    EmulationId = result.Data!.EmulationId,
                    Name = result.Data.Name,
                    Slug = result.Data.Slug,
                    Version = result.Data.Version,
                    Status = result.Data.Status,
                    Message = result.Message ?? "Emulation created successfully"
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
                // Phase 4 CQRS: Query with template resolution support
                var result = await _emulationService.GetEmulationByIdAsync(
                    request.EmulationId,
                    request.IncludeTemplates,
                    request.IncludeStatistics,
                    request.Version
                );

                if (!result.IsSucceeded || result.Data == null)
                {
                    throw new RpcException(new Status(StatusCode.NotFound, result.Message ?? "Emulation not found"));
                }

                // Phase 4: Serialize definition to JSON with BsonDocument support
                // Use MongoDB's ToJson() for proper BsonDocument serialization
                string definitionObject;
                if (result.Data.Definition != null)
                {
                    var bsonDoc = result.Data.Definition.ToBsonDocument();
                    definitionObject = bsonDoc.ToJson(new JsonWriterSettings
                    {
                        OutputMode = JsonOutputMode.RelaxedExtendedJson
                    });
                }
                else
                {
                    definitionObject = "{}";
                }

                return new EmulationDetailResponse
                {
                    Success = true,
                    EmulationId = result.Data.EmulationId,
                    Name = result.Data.Name,
                    Slug = result.Data.Slug,
                    Version = result.Data.Version,
                    Status = result.Data.Status,
                    DefinitionJson = definitionObject,
                    CreatedAt = result.Data.CreatedAt.ToString("O"),
                    UpdatedAt = result.Data.UpdatedAt.ToString("O")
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
                    PageNumber = request.Page > 0 ? request.Page : 1,
                    PageSize = request.Limit > 0 ? request.Limit : 20,
                    Search = request.Search,
                    Difficulty = request.Difficulty,
                    Status = request.Status,
                    Visibility = request.Visibility,
                    OrderBy = request.SortBy ?? "createdAt",
                    SortDirection = request.SortOrder?.ToLower() == "asc" ? Shared.Enums.SortDirection.Asc : Shared.Enums.SortDirection.Desc,
                    Tags = request.Tags.ToList()
                };

                var result = await _emulationService.ListEmulationsAsync(filters);

                if (!result.IsSucceeded)
                {
                    throw new RpcException(new Status(StatusCode.Internal, result.Message ?? "Failed to list emulations"));
                }

                var response = new PagedEmulationsResponse
                {
                    Success = true,
                    Pagination = new Protos.PaginationInfo
                    {
                        Page = result.Data.PageNumber,
                        Limit = result.Data.PageSize,
                        Total = result.Data.TotalCount,
                        Pages = result.Data.TotalPages
                    }
                };

                foreach (var item in result.Data.Items)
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
            catch (RpcException)
            {
                throw;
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
                Emulator.Repository.Entities.EmulationDefinition? definition = null;
                if (!string.IsNullOrEmpty(request.DefinitionJson))
                {
                    definition = JsonSerializer.Deserialize<Emulator.Repository.Entities.EmulationDefinition>(request.DefinitionJson);
                }

                var updateRequest = new Emulator.Repository.Models.UpdateEmulationRequest
                {
                    Name = request.Name,
                    Description = request.Description,
                    Definition = definition,
                    Status = request.Status
                };

                var result = await _emulationService.UpdateEmulationAsync(request.EmulationId, updateRequest);

                if (!result.IsSucceeded)
                {
                    throw new RpcException(new Status(StatusCode.NotFound, result.Message ?? "Emulation not found"));
                }

                return new EmulationResponse
                {
                    Success = true,
                    EmulationId = result.Data!.EmulationId,
                    Name = result.Data.Name,
                    Slug = result.Data.Slug,
                    Version = result.Data.Version,
                    Status = result.Data.Status,
                    Message = result.Message ?? "Emulation updated successfully"
                };
            }
            catch (RpcException)
            {
                throw;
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
                var result = await _emulationService.DeleteEmulationAsync(request.EmulationId, request.Permanent);

                if (!result.IsSucceeded)
                {
                    throw new RpcException(new Status(StatusCode.NotFound, result.Message ?? "Emulation not found"));
                }

                return new DeleteResponse
                {
                    Success = true,
                    Message = result.Message ?? (request.Permanent ? "Emulation permanently deleted" : "Emulation soft deleted")
                };
            }
            catch (RpcException)
            {
                throw;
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

                if (!result.IsSucceeded)
                {
                    throw new RpcException(new Status(StatusCode.FailedPrecondition, result.Message ?? "Failed to publish emulation"));
                }

                return new PublishResponse
                {
                    Success = true,
                    EmulationId = request.EmulationId,
                    Status = "published",
                    PublishedAt = DateTime.UtcNow.ToString("O")
                };
            }
            catch (RpcException)
            {
                throw;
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

                if (!result.IsSucceeded)
                {
                    throw new RpcException(new Status(StatusCode.NotFound, result.Message ?? "Emulation not found"));
                }

                var response = new ValidationResultResponse
                {
                    Success = true,
                    Valid = result.Data!.Valid
                };

                foreach (var error in result.Data.Errors)
                {
                    response.Errors.Add(new Protos.ValidationError
                    {
                        Type = error.Type,
                        Message = error.Message,
                        Location = error.Location ?? "",
                        ComponentId = error.ComponentId ?? ""
                    });
                }

                foreach (var warning in result.Data.Warnings)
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
            catch (RpcException)
            {
                throw;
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

                if (!result.IsSucceeded)
                {
                    throw new RpcException(new Status(StatusCode.NotFound, result.Message ?? "Emulation not found"));
                }

                return new EmulationResponse
                {
                    Success = true,
                    EmulationId = result.Data!.EmulationId,
                    Name = result.Data.Name,
                    Slug = result.Data.Slug,
                    Version = result.Data.Version,
                    Status = result.Data.Status,
                    Message = result.Message ?? "Emulation duplicated successfully"
                };
            }
            catch (RpcException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error duplicating emulation {EmulationId}", request.EmulationId);
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }
    }
}
