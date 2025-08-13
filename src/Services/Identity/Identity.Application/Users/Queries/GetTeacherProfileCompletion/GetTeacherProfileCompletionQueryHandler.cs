using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Models.Users;
using Identity.Domain.Entities;
using MediatR;

namespace Identity.Application.Users.Queries.GetTeacherProfileCompletion;

public class GetTeacherProfileCompletionQueryHandler
    : IRequestHandler<GetTeacherProfileCompletionQuery, ProfileCompletionDto>
{
    private readonly ITeacherRepository _teacherRepository;

    public GetTeacherProfileCompletionQueryHandler(ITeacherRepository teacherRepository)
    {
        _teacherRepository = teacherRepository;
    }

    public async Task<ProfileCompletionDto> Handle(
        GetTeacherProfileCompletionQuery request,
        CancellationToken cancellationToken
    )
    {
        var teacher = await _teacherRepository.FindByIdAsync(request.UserId, cancellationToken);
        if (teacher == null)
            throw new NotFoundException($"Teacher with ID {request.UserId} not found");

        return CalculateProfileCompletion(teacher);
    }

    private static ProfileCompletionDto CalculateProfileCompletion(Teacher teacher)
    {
        var totalFields = 5; // FirstName, LastName, Email, Bio, Specialization
        var completedFields = 0;
        var missingFields = new List<string>();

        if (!string.IsNullOrWhiteSpace(teacher.FirstName))
            completedFields++;
        else
            missingFields.Add("FirstName");

        if (!string.IsNullOrWhiteSpace(teacher.LastName))
            completedFields++;
        else
            missingFields.Add("LastName");

        if (!string.IsNullOrWhiteSpace(teacher.Email))
            completedFields++;
        else
            missingFields.Add("Email");

        if (!string.IsNullOrWhiteSpace(teacher.Bio))
            completedFields++;
        else
            missingFields.Add("Bio");

        if (!string.IsNullOrWhiteSpace(teacher.Specialization))
            completedFields++;
        else
            missingFields.Add("Specialization");

        var percentage = (int)Math.Round((double)completedFields / totalFields * 100);

        return new ProfileCompletionDto
        {
            CompletionPercentage = percentage,
            TotalFields = totalFields,
            CompletedFields = completedFields,
            MissingFields = missingFields,
        };
    }
}
