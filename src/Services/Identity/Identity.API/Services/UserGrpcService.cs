using System.Linq;
using Grpc.Core;
using Identity.Application.Users.Commands.CheckUserExists;
using Identity.Application.Users.Commands.CreateUser;
using Identity.Application.Users.Commands.DeleteUser;
using Identity.Application.Users.Commands.UpdateUser;
using Identity.Application.Users.Queries.GetAllUsers;
using Identity.Application.Users.Queries.GetUserInfo;
using Identity.Application.Users.Queries.SearchUsers;
using Identity.Application.Users.Commands.EnsureUsersExist;
using Identity.Application.Users.Queries.GetOrganizationAdmins;
using Identity.Application.Users.Queries.GetOrganizationUserById;
using Identity.Application.Users.Queries.GetOrganizationUsersByOrganizationId;
using MediatR;
using Shared.Protos.User;
using ServiceStack;

namespace Identity.API.Services
{
    public class UserGrpcService : GrpcUser.GrpcUserBase
    {
        private readonly IMediator _mediator;

        public UserGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GrpcUserResponse> GetUserById(
            GetUserRequest request,
            ServerCallContext context
        )
        {
            var userId = Guid.Parse(request.Id);
            var query = new GetUserInfoQuery(userId);
            var result = await _mediator.Send(query);

            // Map result domain → gRPC
            var response = new GrpcUserResponse
            {
                UserId = result.Sub,
                Email = result.Email,
                ImageUrl = result.Picture,
                FirstName = result.GivenName,
                LastName = result.FamilyName,
                UserRole = result.UserType,
                Status = result.Status.ToString(),
                UserName = result.UserName
            };

            if (result.OrganizationId.HasValue)
            {
                response.OrganizationId = result.OrganizationId.Value;
            }

            return response;
        }

        public override async Task<OrganizationUserGroupedResponse> GetOrganizationUserById(
            GetOrganizationUserByIdRequest request,
            ServerCallContext context)
        {
            if (string.IsNullOrWhiteSpace(request.OrganizationUserId))
            {
                throw new RpcException(new Status(StatusCode.InvalidArgument, "OrganizationUserId must be provided."));
            }

            if (!Guid.TryParse(request.OrganizationUserId, out var organizationUserId))
            {
                throw new RpcException(new Status(StatusCode.InvalidArgument, "OrganizationUserId must be a valid GUID."));
            }

            var query = new GetOrganizationUserByIdQuery(organizationUserId);
            var result = await _mediator.Send(query, context.CancellationToken);

            if (result == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Organization user not found."));
            }

            var response = new OrganizationUserGroupedResponse
            {
                UserId = result.UserId.ToString(),
                Email = result.Email,
                UserName = result.UserName,
                FullName = result.FullName,
                FirstName = result.FirstName,
                LastName = result.LastName
            };

            response.Subscriptions.AddRange(
                result.Subscriptions.Select(sub => new Shared.Protos.User.SubscriptionInfo
                {
                    OrganizationUserId = sub.OrganizationUserId.ToString(),
                    OrganizationId = sub.OrganizationId,
                    OrganizationRole = sub.OrganizationRole,
                    LicenseType = sub.LicenseType,
                    LicenseAssignmentId = sub.LicenseAssignmentId ?? string.Empty,
                    SubscriptionOrderId = sub.SubscriptionOrderId ?? 0,
                    IsActive = sub.IsActive,
                    JoinedAt = sub.JoinedAt.ToString("O"),
                    ClassId = sub.ClassId,
                    Bio = sub.Bio,
                    StudentDateOfBirth = sub.StudentDateOfBirth.HasValue
                        ? sub.StudentDateOfBirth.Value.ToString("O")
                        : string.Empty,
                    StudentMajor = string.IsNullOrEmpty(sub.StudentMajor)
                        ? string.Empty
                        : sub.StudentMajor,
                    TeacherSpecialization = string.IsNullOrEmpty(sub.TeacherSpecialization)
                        ? string.Empty
                        : sub.TeacherSpecialization
                }));

            return response;
        }

    public override async Task<GetOrganizationAdminsResponse> GetOrganizationAdmins(
        GetOrganizationAdminsRequest request,
        ServerCallContext context)
    {
        if (request.OrganizationId <= 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "OrganizationId must be greater than zero."));
        }

        var query = new GetOrganizationAdminsQuery(request.OrganizationId);
        var admins = await _mediator.Send(query, context.CancellationToken);

        var response = new GetOrganizationAdminsResponse();
        response.Admins.AddRange(
            admins.Select(admin => new OrganizationAdminSummary
            {
                UserId = admin.UserId,
                Email = admin.Email,
                FullName = admin.FullName
            }));

        return response;
    }

    public override async Task<PagedOrganizationUserList> GetOrganizationUsers(
        GetOrganizationUsersRequest request,
        ServerCallContext context)
    {
        if (request.OrganizationId <= 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "OrganizationId must be greater than zero."));
        }

        var query = new GetOrganizationUsersByOrganizationIdQuery
        {
            OrganizationId = request.OrganizationId,
            ActiveOnly = request.ActiveOnly,
            PageNumber = request.PageNumber > 0 ? request.PageNumber : 1,
            PageSize = request.PageSize > 0 ? request.PageSize : 100
        };

        var result = await _mediator.Send(query, context.CancellationToken);

        var response = new PagedOrganizationUserList
        {
            PageNumber = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            TotalPages = result.TotalPages,
            Items =
            {
                result.Items.Select(user => new OrganizationUserGroupedResponse
                {
                    UserId = user.UserId.ToString(),
                    Email = user.Email,
                    UserName = user.UserName,
                    FullName = user.FullName,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    // LastLoginAt = user.LastLoginAt.HasValue
                    //     ? new Google.Protobuf.WellKnownTypes.StringValue { Value = user.LastLoginAt.Value.ToString("O") }
                    //     : null,
                    Subscriptions =
                    {
                        user.Subscriptions.Select(sub => new Shared.Protos.User.SubscriptionInfo
                        {
                            OrganizationUserId = sub.OrganizationUserId.ToString(),
                            OrganizationId = sub.OrganizationId,
                            OrganizationRole = sub.OrganizationRole,
                            LicenseType = sub.LicenseType,
                            LicenseAssignmentId = sub.LicenseAssignmentId ?? string.Empty,
                            SubscriptionOrderId = sub.SubscriptionOrderId ?? 0,
                            IsActive = sub.IsActive,
                            JoinedAt = sub.JoinedAt.ToString("O"),
                            ClassId = sub.ClassId,
                            Bio = sub.Bio,
                            StudentDateOfBirth = sub.StudentDateOfBirth.HasValue
                                ? sub.StudentDateOfBirth.Value.ToString("O")
                                : string.Empty,
                            StudentMajor = string.IsNullOrEmpty(sub.StudentMajor)
                                ? string.Empty
                                : sub.StudentMajor,
                            TeacherSpecialization = string.IsNullOrEmpty(sub.TeacherSpecialization)
                                ? string.Empty
                                : sub.TeacherSpecialization
                        })
                    }
                })
            }
        };

        return response;
    }

        public override async Task<PagedUserList> QueryUsers(
            QueryUsersRequest request,
            ServerCallContext context
        )
        {
            var query = new GetAllUsersQuery()
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
            };
            var result = await _mediator.Send(query);

            var response = new PagedUserList
            {
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                Items =
                {
                    result.Data.Select(user => new GrpcUserResponse
                    {
                        UserId = user.Sub,
                        FirstName = user.GivenName ?? "",
                        LastName = user.FamilyName ?? "",
                        UserName = user.UserName ?? "",
                        Email = user.Email,
                        ImageUrl = user.Picture,
                        UserRole = user.UserType,
                        Status = user.Status.ToString()
                            }),
                },
            };

            return response;
        }


        public override async Task<PagedUserList> SearchUsers(
            SearchUsersRequest request,
            ServerCallContext context)
        {
            var unifiedQuery = new SearchUsersQuery
            {
                OrganizationId = 0,
                SubscriptionOrderId = request.SubscriptionOrderId > 0 ? request.SubscriptionOrderId : null,
                LicenseType = string.IsNullOrWhiteSpace(request.LicenseType) ? null : request.LicenseType,
                Search = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search,
                OrderBy = string.IsNullOrWhiteSpace(request.OrderBy) ? null : request.OrderBy,
                Status = string.IsNullOrWhiteSpace(request.Status) ? null : request.Status,
                Role = string.IsNullOrWhiteSpace(request.Role) ? null : request.Role,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };

            var result = await _mediator.Send(unifiedQuery, context.CancellationToken);

            var response = new PagedUserList
            {
                PageNumber = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                Items =
                {
                    result.Items.Select(user => new GrpcUserResponse
                    {
                        UserId = user.Id.ToString(),
                        FirstName = user.FirstName ?? string.Empty,
                        LastName = user.LastName ?? string.Empty,
                        UserName = user.UserName ?? string.Empty,
                        Email = user.Email,
                        UserRole = user.UserType,
                        Status = user.Status.ToString()
                    })
                }
            };

            return response;
        }

        private static UserStatus MapStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return UserStatus.Pending;
            switch (status.Trim().ToUpperInvariant())
            {
                case "PENDING": return UserStatus.Pending;
                case "ACTIVE": return UserStatus.Active;
                case "DISABLED": return UserStatus.Disabled;
                case "DELETED": return UserStatus.Deleted;
                case "LOCKED": return UserStatus.Locked;
                default: return UserStatus.Pending;
            }
        }

        public override async Task<Shared.Protos.User.CreateUserResponse> CreateUser(
            CreateUserRequest request,
            ServerCallContext context
        )
        {
            var command = new CreateUserCommand()
            {
                Email = request.Email,
                UserName = request.UserName,
                Password = request.Password,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Role = request.UserRole.ToEnumOrDefault(Domain.Enums.UserRole.Member),
            };
            var result = await _mediator.Send(command);

            // Map result domain → gRPC
            var response = new Shared.Protos.User.CreateUserResponse { UserId = result.Id.ToString() };

            return response;
        }

        public override async Task<UpdateUserResponse> UpdateUser(
            UpdateUserRequest request,
            ServerCallContext context
        )
        {
            var command = new UpdateUserCommand()
            {
                UserId = Guid.Parse(request.Id),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Status = string.IsNullOrEmpty(request.Status) ? null : request.Status.ToEnumOrDefault(Domain.Enums.UserStatus.Active),
                Password = request.Password,
                UserRole = string.IsNullOrEmpty(request.UserRole) ? null : request.UserRole.ToEnumOrDefault(Domain.Enums.UserRole.Member)
            };
            var result = await _mediator.Send(command);

            // Map result domain → gRPC
            var response = new UpdateUserResponse { IsSuccess = result };

            return response;
        }

        public override async Task<DeleteUserResponse> DeleteUser(
            DeleteUserRequest request,
            ServerCallContext context
        )
        {
            var command = new DeleteUserCommand(Guid.Parse(request.Id));
            var result = await _mediator.Send(command);

            // Map result domain → gRPC
            var response = new DeleteUserResponse { IsSuccess = result };

            return response;
        }

        public override async Task<CheckUserExistsResponse> CheckUserExists(
            CheckUserExistsRequest request,
            ServerCallContext context
        )
        {
            var command = new CheckUserExistsCommand()
            {
                Email = request.Emails.ToList()
            };
            var result = await _mediator.Send(command);

            return result;
        }

        public override async Task<CheckUserExistsResponse> EnsureUsersExist(
            EnsureUsersRequest request,
            ServerCallContext context
        )
        {
            var command = new EnsureUsersExistCommand
            {
                Emails = request.Emails.ToList()
            };
            var result = await _mediator.Send(command, context.CancellationToken);
            return result;
        }
    }
}
