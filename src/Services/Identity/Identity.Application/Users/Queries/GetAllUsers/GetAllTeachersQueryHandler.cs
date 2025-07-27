//using Identity.Application.Common.Interfaces;
//using Identity.Application.Common.Models.Auth;
//using MediatR;

//namespace Identity.Application.Users.Queries.GetAllUsers;

///// <summary>
///// Handler for GetAllUsersQuery
///// </summary>
//public class GetAllUsersQueryHandler
//    : IRequestHandler<GetAllUsersQuery, GetAllUsersResponse>
//{
//    private readonly IIdentityUnitOfWork _unitOfWork;

//    public GetAllUsersQueryHandler(IIdentityUnitOfWork unitOfWork)
//    {
//        _unitOfWork = unitOfWork;
//    }

//    public async Task<GetAllUsersResponse> Handle(
//        GetAllUsersQuery request,
//        CancellationToken cancellationToken
//    )
//    {
//        //var spec = new UsersWithProfilesSpecification(
//        //    request.IsProfileComplete,
//        //    request.HasSpecialization
//        //);

//        //var totalCount = await _unitOfWork.Users.CountAsync(spec, cancellationToken);
//        //var allUsers = await _unitOfWork.Users.GetAllAsync(spec, cancellationToken);

//        var totalCount = await _unitOfWork.Users.CountAsync(cancellationToken);
//        var allUsers = await _unitOfWork.Users.GetAllAsync(cancellationToken);

//        // Manual pagination
//        var pagedUsers = allUsers
//            .Skip((request.PageNumber - 1) * request.PageSize)
//            .Take(request.PageSize);

//        var userDtos = pagedUsers.Select(user =>
//        {
//            var userInfo = new UserInfoDto
//            {
//                Sub = user.Id.ToString(),
//                Email = user.Email.Value,
//                EmailVerified = user.IsEmailConfirmed(),
//            };

//            // Always include profile info for this query
//            if (user.TeacherProfile != null)
//            {
//                userInfo.Name = user.TeacherProfile.FullName;
//                userInfo.GivenName = user.TeacherProfile.FirstName;
//                userInfo.FamilyName = user.TeacherProfile.LastName;
//            }
//            else if (user.StudentProfile != null)
//            {
//                userInfo.Name = user.StudentProfile.FullName;
//                userInfo.GivenName = user.StudentProfile.FirstName;
//                userInfo.FamilyName = user.StudentProfile.LastName;
//            }
//            else
//            {
//                userInfo.Name = user.UserName.Value;
//            }

//            return userInfo;
//        }).ToList();

//        return new GetAllUsersResponse(
//            userDtos,
//            request.PageNumber,
//            request.PageSize,
//            totalCount
//        );
//    }
//}