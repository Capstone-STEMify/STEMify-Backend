using Grpc.Core;
using Identity.Application.Users.Commands.CreateUser;
using Identity.Application.Users.Commands.DeleteUser;
using Identity.Application.Users.Commands.UpdateUser;
using Identity.Application.Users.Queries.GetAllUsers;
using Identity.Application.Users.Queries.GetUserInfo;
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
                User = new GrpcUserModel
                {
                    UserId = result.Sub,
                    Name = result.Name,
                    Email = result.Email,
                    ImageUrl = result.Picture,
                    Role = result.UserType,
                },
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
                Users =
                {
                    result.Data.Select(user => new GrpcUserModel
                    {
                        UserId = user.Sub,
                        Name = user.Name,
                        Email = user.Email,
                        ImageUrl = user.Picture,
                        Role = user.UserType,
                    }),
                },
            };

            return response;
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
            var response = new Shared.Protos.User.CreateUserResponse { UserId = result.ToString() };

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
    }
}
