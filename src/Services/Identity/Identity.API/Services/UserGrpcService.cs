using Grpc.Core;
using Identity.Application.Users.Commands.CheckUserExists;
using Identity.Application.Users.Commands.CreateUser;
using Identity.Application.Users.Commands.DeleteUser;
using Identity.Application.Users.Commands.UpdateUser;
using Identity.Application.Users.Queries.GetAllUsers;
using Identity.Application.Users.Queries.GetUserInfo;
using Identity.Application.Users.Queries.SearchUsersByLicenseType;
using Identity.Application.Users.Queries.SearchUsersBySubscriptionOrderId;
using MediatR;
using Shared.Protos.User;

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
                Status = (UserStatus) result.Status,
                UserName = result.UserName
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

            // Map result domain → gRPC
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
                        Status = (UserStatus) user.Status
                            }),
                },
            };

            return response;
        }

        public override async Task<PagedUserList> SearchUsersBySubscriptionOrderId(
            SearchBySubscriptionOrderIdRequest request,
            ServerCallContext context)
        {
            var query = new SearchUsersBySubscriptionOrderIdQuery
            {
                SubscriptionOrderId = request.SubscriptionOrderId,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };

            var result = await _mediator.Send(query);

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
                        Status = MapStatus(user.Status)
                    })
                }
            };

            return response;
        }

        public override async Task<PagedUserList> SearchUsersByLicenseType(
            SearchByLicenseTypeRequest request,
            ServerCallContext context)
        {
            var query = new SearchUsersByLicenseTypeQuery
            {
                LicenseType = request.LicenseType,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };

            var result = await _mediator.Send(query);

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
                        Status = MapStatus(user.Status)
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
            var query = new CreateUserCommand()
            {
                Email = request.Email,
                UserName = request.UserName,
                Password = request.Password,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Role = (Domain.Enums.UserRole)request.Role,
            };
            var result = await _mediator.Send(query);

            // Map result domain → gRPC
            var response = new Shared.Protos.User.CreateUserResponse { UserId = result.Id.ToString() };

            return response;
        }

        public override async Task<UpdateUserResponse> UpdateUser(
            UpdateUserRequest request,
            ServerCallContext context
        )
        {
            var query = new UpdateUserCommand()
            {
                UserId = Guid.Parse(request.Id),
                Email = request.Email,
                UserName = request.UserName,
                FullName = request.FullName,
            };
            var result = await _mediator.Send(query);

            // Map result domain → gRPC
            var response = new UpdateUserResponse { IsSuccess = result };

            return response;
        }

        public override async Task<DeleteUserResponse> DeleteUser(
            DeleteUserRequest request,
            ServerCallContext context
        )
        {
            var query = new DeleteUserCommand(Guid.Parse(request.Id));
            var result = await _mediator.Send(query);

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
    }
}
