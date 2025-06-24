using Grpc.Core;
using Identity.Application.Users.Queries.GetStudentProfile;
using Identity.Application.Users.Queries.GetTeacherProfile;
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
            var response = new GrpcUserResponse { User = new GrpcUserModel {
                UserId = result.Sub,
                Name = result.Name,
                Email = result.Email,
                ImageUrl = result.Picture
            } };

            return response;
        }
    }
}
