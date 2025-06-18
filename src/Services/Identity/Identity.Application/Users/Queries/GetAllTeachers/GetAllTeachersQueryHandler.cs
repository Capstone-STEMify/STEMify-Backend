using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using MediatR;

namespace Identity.Application.Users.Queries.GetAllTeachers;

/// <summary>
/// Handler for GetAllTeachersQuery
/// </summary>
public class GetAllTeachersQueryHandler
    : IRequestHandler<GetAllTeachersQuery, GetAllTeachersResponse>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public GetAllTeachersQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GetAllTeachersResponse> Handle(
        GetAllTeachersQuery request,
        CancellationToken cancellationToken
    )
    {
        var spec = new TeachersWithProfilesSpecification(
            request.IsProfileComplete,
            request.HasSpecialization
        );

        var totalCount = await _unitOfWork.Users.CountAsync(spec, cancellationToken);
        var allTeachers = await _unitOfWork.Users.GetAllAsync(spec, cancellationToken);

        // Manual pagination
        var pagedTeachers = allTeachers
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize);

        var teacherDtos = pagedTeachers.Select(teacher => new TeacherSummaryDto
        {
            UserId = teacher.Id,
            Email = teacher.Email.Value,
            UserName = teacher.UserName.Value,
            FullName = teacher.TeacherProfile?.FullName ?? string.Empty,
            Specialization = teacher.TeacherProfile?.Specialization,
            IsProfileComplete = teacher.TeacherProfile?.IsProfileComplete() ?? false,
            HasSpecialization = teacher.TeacherProfile?.HasSpecialization() ?? false,
            CreatedAt = teacher.CreatedAt,
            LastLoginAt = teacher.LastLoginAt,
        });

        return new GetAllTeachersResponse(
            teacherDtos,
            request.PageNumber,
            request.PageSize,
            totalCount
        );
    }
}

/// <summary>
/// Handler for SearchTeachersQuery
/// </summary>
public class SearchTeachersQueryHandler
    : IRequestHandler<SearchTeachersQuery, GetAllTeachersResponse>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public SearchTeachersQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GetAllTeachersResponse> Handle(
        SearchTeachersQuery request,
        CancellationToken cancellationToken
    )
    {
        var spec = new SearchTeachersSpecification(request.Specialization, request.SearchTerm);

        var totalCount = await _unitOfWork.Users.CountAsync(spec, cancellationToken);
        var allTeachers = await _unitOfWork.Users.GetAllAsync(spec, cancellationToken);

        // Manual pagination
        var pagedTeachers = allTeachers
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize);

        var teacherDtos = pagedTeachers.Select(teacher => new TeacherSummaryDto
        {
            UserId = teacher.Id,
            Email = teacher.Email.Value,
            UserName = teacher.UserName.Value,
            FullName = teacher.TeacherProfile?.FullName ?? string.Empty,
            Specialization = teacher.TeacherProfile?.Specialization,
            IsProfileComplete = teacher.TeacherProfile?.IsProfileComplete() ?? false,
            HasSpecialization = teacher.TeacherProfile?.HasSpecialization() ?? false,
            CreatedAt = teacher.CreatedAt,
            LastLoginAt = teacher.LastLoginAt,
        });

        return new GetAllTeachersResponse(
            teacherDtos,
            request.PageNumber,
            request.PageSize,
            totalCount
        );
    }
}
