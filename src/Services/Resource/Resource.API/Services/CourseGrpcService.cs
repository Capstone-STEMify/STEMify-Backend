using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Resource.Application.Commands.Course;
using Resource.Application.Queries.Course;
using Shared.Protos.Resource;

namespace Resource.API.Services
{
    public class CourseGrpcService : CourseService.CourseServiceBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CourseGrpcService> _logger;

        public CourseGrpcService(IMediator mediator, ILogger<CourseGrpcService> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public override async Task<CourseResponse> CreateCourse(
            CreateCourseRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new CreateCourseCommand
                {
                    Title = request.Title,
                    ImageBytes = request.Image?.ToByteArray(),
                    Slug = request.Slug,
                    Description = request.Description,
                    NumberOfSection = request.NumberOfSection,
                    Duration = request.Duration,
                    Status = request.Status,
                    IsPublic = request.IsPublic,
                    CreatedByUserId = request.CreatedByUserId,
                    AgeRangeId = request.AgeRangeId,
                    SkillIds = request.SkillIds.ToList(),
                    CategoryIds = request.CategoryIds.ToList(),
                    StandardIds = request.StandardIds.ToList(),
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateCourse failed");
                throw new RpcException(
                    new Status(StatusCode.Internal, $"CreateCourse failed: {ex.Message}")
                );
            }
        }

        public override async Task<CourseResponse> GetCourse(
            GetCourseRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var query = new GetCourseByIdQuery(request.Id);
                var result = await _mediator.Send(query);

                if (result == null)
                    throw new RpcException(
                        new Status(StatusCode.NotFound, $"Course with ID {request.Id} not found.")
                    );

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetCourse failed for ID {CourseId}", request.Id);
                throw new RpcException(
                    new Status(StatusCode.Internal, $"GetCourse failed: {ex.Message}")
                );
            }
        }

        public override async Task<CourseResponse> UpdateCourse(
            UpdateCourseRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new UpdateCourseCommand
                {
                    Id = request.Id,
                    Title = request.Title,
                    ImageBytes = request.Image?.ToByteArray(),
                    Slug = request.Slug,
                    Description = request.Description,
                    NumberOfSection = request.NumberOfSection,
                    Duration = request.Duration,
                    Status = request.Status,
                    IsPublic = request.IsPublic,
                    SkillIds = request.SkillIds.ToList(),
                    CategoryIds = request.CategoryIds.ToList(),
                    StandardIds = request.StandardIds.ToList(),
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateCourse failed for ID {CourseId}", request.Id);
                throw new RpcException(
                    new Status(StatusCode.Internal, $"UpdateCourse failed: {ex.Message}")
                );
            }
        }

        public override async Task<Empty> DeleteCourse(
            DeleteCourseRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new DeleteCourseCommand { Id = request.Id };
                await _mediator.Send(command);

                return new Empty();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteCourse failed for ID {CourseId}", request.Id);
                throw new RpcException(
                    new Status(StatusCode.Internal, $"DeleteCourse failed: {ex.Message}")
                );
            }
        }

        public override async Task<CourseList> ListCourses(Empty request, ServerCallContext context)
        {
            try
            {
                var result = await _mediator.Send(new GetCourseListQuery());

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ListCourses failed");
                throw new RpcException(
                    new Status(StatusCode.Internal, $"ListCourses failed: {ex.Message}")
                );
            }
        }

        public override async Task<PagedCourseList> QueryCourses(
            QueryCoursesRequest request,
            ServerCallContext context
        )
        {
            try
            {

                Domain.Enums.CourseStatus? status = null;
                if (!string.IsNullOrWhiteSpace(request.Status))
                {
                    if (
                        System.Enum.TryParse<Domain.Enums.CourseStatus>(
                            request.Status,
                            true,
                            out var parsedStatus
                        )
                    )
                    {
                        status = parsedStatus;
                    }
                }

                Shared.Enums.SortDirection? sortDirection = null;
                if (!string.IsNullOrWhiteSpace(request.SortDirection))
                {
                    if (
                        System.Enum.TryParse<Shared.Enums.SortDirection>(
                            request.SortDirection,
                            true,
                            out var parsedSortDirection
                        )
                    )
                    {
                        sortDirection = parsedSortDirection;
                    }
                }
                var query = new QueryCoursesQuery
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    OrderBy = request.OrderBy,
                    CreatedByUserId = request.CreatedByUserId,
                    Status = status,
                    IsPublic = request.IsPublic,
                    AgeRangeId = request.AgeRangeId,
                    Duration = request.Duration,
                    CategoryId = request.CategoryId,
                    SkillId = request.SkillId,
                    StandardId = request.StandardId,
                    SortDirection = sortDirection,
                };
                var result = await _mediator.Send(query);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ListCourses failed");
                throw new RpcException(
                    new Status(StatusCode.Internal, $"ListCourses failed: {ex.Message}")
                );
            }
        }

        //    public override async Task<PagedCourseList> QueryCourses(
        //        QueryCoursesRequest request,
        //        ServerCallContext context
        //    )
        //    {
        //        try
        //        {
        //            _logger.LogInformation(
        //                "🔍 QueryCourses called with Search='{Search}', PageNumber={PageNumber}, PageSize={PageSize}",
        //                request.Search,
        //                request.PageNumber,
        //                request.PageSize
        //            );

        //            // 🔧 Enhanced logging for protocol debugging
        //            _logger.LogInformation(
        //                "📡 gRPC Request Details - Protocol: {Protocol}, ContentType: {ContentType}, UserAgent: {UserAgent}",
        //                context.RequestHeaders.FirstOrDefault(h => h.Key == ":scheme")?.Value
        //                    ?? "unknown",
        //                context.RequestHeaders.FirstOrDefault(h => h.Key == "content-type")?.Value
        //                    ?? "unknown",
        //                context.RequestHeaders.FirstOrDefault(h => h.Key == "user-agent")?.Value
        //                    ?? "unknown"
        //            );

        //            // 🔧 Validate and sanitize request parameters
        //            var validatedRequest = ValidateAndSanitizeRequest(request);
        //            _logger.LogInformation("✅ Request validation completed");

        //            // 🔧 Parse status enum with better error handling
        //            Domain.Enums.CourseStatus? status = null;
        //            if (!string.IsNullOrWhiteSpace(validatedRequest.Status))
        //            {
        //                if (
        //                    System.Enum.TryParse<Domain.Enums.CourseStatus>(
        //                        validatedRequest.Status,
        //                        true,
        //                        out var parsedStatus
        //                    )
        //                )
        //                {
        //                    status = parsedStatus;
        //                    _logger.LogInformation("✅ Status parsed successfully: {Status}", status);
        //                }
        //                else
        //                {
        //                    _logger.LogWarning(
        //                        "⚠️ Invalid status value: {Status}, ignoring",
        //                        validatedRequest.Status
        //                    );
        //                }
        //            }

        //            // 🔧 Parse sort direction enum with better error handling
        //            Shared.Enums.SortDirection? sortDirection = null;
        //            if (!string.IsNullOrWhiteSpace(validatedRequest.SortDirection))
        //            {
        //                if (
        //                    System.Enum.TryParse<Shared.Enums.SortDirection>(
        //                        validatedRequest.SortDirection,
        //                        true,
        //                        out var parsedSortDirection
        //                    )
        //                )
        //                {
        //                    sortDirection = parsedSortDirection;
        //                    _logger.LogInformation(
        //                        "✅ SortDirection parsed successfully: {SortDirection}",
        //                        sortDirection
        //                    );
        //                }
        //                else
        //                {
        //                    _logger.LogWarning(
        //                        "⚠️ Invalid sort direction value: {SortDirection}, using default",
        //                        validatedRequest.SortDirection
        //                    );
        //                    sortDirection = Shared.Enums.SortDirection.Asc;
        //                }
        //            }

        //            var query = new QueryCoursesQuery
        //            {
        //                Search = validatedRequest.Search ?? string.Empty,
        //                PageNumber = validatedRequest.PageNumber,
        //                PageSize = validatedRequest.PageSize,
        //                OrderBy = validatedRequest.OrderBy ?? string.Empty,
        //                CreatedByUserId = validatedRequest.CreatedByUserId ?? string.Empty,
        //                Status = status,
        //                IsPublic = validatedRequest.IsPublic,
        //                AgeRangeId = validatedRequest.AgeRangeId,
        //                Duration = validatedRequest.Duration,
        //                CategoryId = validatedRequest.CategoryId,
        //                SkillId = validatedRequest.SkillId,
        //                StandardId = validatedRequest.StandardId,
        //                SortDirection = sortDirection,
        //            };

        //            _logger.LogInformation(
        //                "📤 Sending query to mediator with parameters: {@Query}",
        //                query
        //            );

        //            var result = await _mediator.Send(query);

        //            _logger.LogInformation(
        //                "✅ QueryCourses completed successfully. TotalCount={TotalCount}, PageNumber={PageNumber}, Items={ItemCount}",
        //                result.TotalCount,
        //                result.PageNumber,
        //                result.Courses.Count
        //            );

        //            return result;
        //        }
        //        catch (RpcException ex)
        //        {
        //            _logger.LogError(
        //                ex,
        //                "❌ RpcException in QueryCourses - Status: {StatusCode}, Detail: {Detail}",
        //                ex.Status.StatusCode,
        //                ex.Status.Detail
        //            );
        //            throw;
        //        }
        //        catch (ArgumentException ex)
        //        {
        //            _logger.LogError(
        //                ex,
        //                "❌ ArgumentException in QueryCourses - Invalid request parameters"
        //            );
        //            throw new RpcException(
        //                new Status(
        //                    StatusCode.InvalidArgument,
        //                    $"Invalid request parameters: {ex.Message}"
        //                )
        //            );
        //        }
        //        catch (TimeoutException ex)
        //        {
        //            _logger.LogError(ex, "❌ TimeoutException in QueryCourses - Operation timed out");
        //            throw new RpcException(
        //                new Status(StatusCode.DeadlineExceeded, "The operation timed out")
        //            );
        //        }
        //        catch (InvalidOperationException ex)
        //        {
        //            _logger.LogError(
        //                ex,
        //                "❌ InvalidOperationException in QueryCourses - {Message}",
        //                ex.Message
        //            );
        //            throw new RpcException(
        //                new Status(StatusCode.Internal, $"Invalid operation: {ex.Message}")
        //            );
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogError(
        //                ex,
        //                "❌ Unexpected error in QueryCourses for request: {@Request}",
        //                request
        //            );
        //            throw new RpcException(
        //                new Status(StatusCode.Internal, $"QueryCourses failed: {ex.Message}")
        //            );
        //        }
        //    }

        //    /// <summary>
        //    /// Validates and sanitizes the QueryCoursesRequest to prevent issues
        //    /// </summary>
        //    private QueryCoursesRequest ValidateAndSanitizeRequest(QueryCoursesRequest request)
        //    {
        //        if (request == null)
        //            throw new ArgumentNullException(
        //                nameof(request),
        //                "QueryCoursesRequest cannot be null"
        //            );

        //        var validatedRequest = new QueryCoursesRequest
        //        {
        //            Search = SanitizeString(request.Search, 1000, "Search"),
        //            PageNumber = ValidatePageNumber(request.PageNumber),
        //            PageSize = ValidatePageSize(request.PageSize),
        //            OrderBy = SanitizeString(request.OrderBy, 100, "OrderBy"),
        //            CreatedByUserId = SanitizeString(request.CreatedByUserId, 100, "CreatedByUserId"),
        //            Status = SanitizeString(request.Status, 50, "Status"),
        //            IsPublic = request.IsPublic,
        //            AgeRangeId = ValidateNullableInt(request.AgeRangeId, "AgeRangeId"),
        //            Duration = ValidateNullableInt(request.Duration, "Duration"),
        //            CategoryId = ValidateNullableInt(request.CategoryId, "CategoryId"),
        //            SkillId = ValidateNullableInt(request.SkillId, "SkillId"),
        //            StandardId = ValidateNullableInt(request.StandardId, "StandardId"),
        //            SortDirection = SanitizeString(request.SortDirection, 10, "SortDirection"),
        //        };

        //        _logger.LogInformation(
        //            "🔧 Request validation completed - PageNumber: {PageNumber}, PageSize: {PageSize}",
        //            validatedRequest.PageNumber,
        //            validatedRequest.PageSize
        //        );

        //        return validatedRequest;
        //    }

        //    /// <summary>
        //    /// Sanitizes a string field with length validation
        //    /// </summary>
        //    private string? SanitizeString(string? value, int maxLength, string fieldName)
        //    {
        //        if (string.IsNullOrWhiteSpace(value))
        //            return null;

        //        if (value.Length > maxLength)
        //        {
        //            _logger.LogWarning(
        //                "⚠️ {FieldName} string too long: {Length} characters, truncating to {MaxLength}",
        //                fieldName,
        //                value.Length,
        //                maxLength
        //            );
        //            return value.Substring(0, maxLength);
        //        }

        //        return value.Trim();
        //    }

        //    /// <summary>
        //    /// Validates page number
        //    /// </summary>
        //    private int ValidatePageNumber(int pageNumber)
        //    {
        //        if (pageNumber < 1)
        //        {
        //            _logger.LogWarning("⚠️ Invalid PageNumber: {PageNumber}, setting to 1", pageNumber);
        //            return 1;
        //        }
        //        return pageNumber;
        //    }

        //    /// <summary>
        //    /// Validates page size
        //    /// </summary>
        //    private int ValidatePageSize(int pageSize)
        //    {
        //        if (pageSize < 1)
        //        {
        //            _logger.LogWarning("⚠️ Invalid PageSize: {PageSize}, setting to 10", pageSize);
        //            return 10;
        //        }
        //        if (pageSize > 100)
        //        {
        //            _logger.LogWarning("⚠️ PageSize too large: {PageSize}, setting to 100", pageSize);
        //            return 100;
        //        }
        //        return pageSize;
        //    }

        //    /// <summary>
        //    /// Validates nullable integer fields
        //    /// </summary>
        //    private int? ValidateNullableInt(int? value, string fieldName)
        //    {
        //        if (value.HasValue && value.Value < 0)
        //        {
        //            _logger.LogWarning(
        //                "⚠️ Invalid {FieldName}: {Value}, setting to null",
        //                fieldName,
        //                value.Value
        //            );
        //            return null;
        //        }
        //        return value;
        //    }
    }
}
