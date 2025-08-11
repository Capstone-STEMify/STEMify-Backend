using Business.Models.User;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Resource;
using Shared.Protos.User;

namespace Business.Extensions.Mapping
{
    public static class UserMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static Models.User.UserResponse ToUserResponse(
            this Shared.Protos.User.GrpcUserResponse grpcUserModel
        )
        {
            if (grpcUserModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcUserModel),
                    "GRPC User model cannot be null"
                );
            }
            return new Models.User.UserResponse
            {
                UserId = grpcUserModel.User.UserId,
                Name = grpcUserModel.User.Name,
                Email = grpcUserModel.User.Email,
                ImageUrl = grpcUserModel.User.ImageUrl,
            };
        }

        public static Models.User.UserResponse ToUserResponse(
            this Shared.Protos.User.GrpcUserModel grpcUserModel
        )
        {
            if (grpcUserModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcUserModel),
                    "GRPC User model cannot be null"
                );
            }
            return new Models.User.UserResponse
            {
                UserId = grpcUserModel.UserId,
                Name = grpcUserModel.Name,
                Email = grpcUserModel.Email,
                ImageUrl = grpcUserModel.ImageUrl,
            };
        }

        public static async Task<CreateUserRequest> ToCreateUserRequest(
            this UserCreateRequest userCreate
        )
        {
            if (userCreate == null)
                throw new ArgumentNullException(
                    nameof(userCreate),
                    "User create request cannot be null"
                );

            // Map all properties to the gRPC CreateUserRequest
            return new CreateUserRequest
            {
                Email = userCreate.Email,
                UserName = userCreate.UserName,
                Password = userCreate.Password,
                Role = (UserRole)userCreate.Role,
                FirstName = userCreate.FirstName ?? string.Empty,
                LastName = userCreate.LastName ?? string.Empty,
            };
        }

        public static PageList<Models.User.UserResponse> ToPagedUserResponse(
            this PagedUserList grpcPagedUsersResponse
        )
        {
            if (grpcPagedUsersResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedUsersResponse),
                    "GRPC Paged Users response cannot be null"
                );
            }
            var items = grpcPagedUsersResponse.Users.Select(c => c.ToUserResponse()).ToList();
            return new PageList<Models.User.UserResponse>(
                items,
                grpcPagedUsersResponse.PageNumber,
                grpcPagedUsersResponse.PageSize,
                grpcPagedUsersResponse.TotalCount
            );
        }

        public static QueryUsersRequest ToGetUsersRequest(this UserParams userParams)
        {
            if (userParams == null)
            {
                throw new ArgumentNullException(
                    nameof(userParams),
                    "User parameters cannot be null"
                );
            }
            return new QueryUsersRequest
            {
                PageNumber = userParams.PageNumber,
                PageSize = userParams.PageSize,
                //Search = userParams.Search ?? string.Empty,
                //OrderBy = userParams.OrderBy?.ToLower() ?? string.Empty,
                //SortDirection = userParams.SortDirection.ToString(),
            };
        }

        public static async Task<UpdateUserRequest> ToUpdateUserRequest(
            this UserUpdateRequest userUpdate
        )
        {
            if (userUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(userUpdate),
                    "User update request cannot be null"
                );
            }

            return new UpdateUserRequest
            {
                Email = userUpdate.Email ?? string.Empty,
                UserName = userUpdate.UserName ?? string.Empty,
                FullName = userUpdate.FullName ?? string.Empty,
            };
        }
    }
}
