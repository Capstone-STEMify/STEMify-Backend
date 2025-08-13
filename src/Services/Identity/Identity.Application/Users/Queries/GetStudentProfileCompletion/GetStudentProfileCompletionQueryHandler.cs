using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Models.Users;
using Identity.Domain.Entities;
using MediatR;

namespace Identity.Application.Users.Queries.GetStudentProfileCompletion;

public class GetStudentProfileCompletionQueryHandler
    : IRequestHandler<GetStudentProfileCompletionQuery, ProfileCompletionDto>
{
    private readonly IStudentRepository _studentRepository;

    public GetStudentProfileCompletionQueryHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<ProfileCompletionDto> Handle(
        GetStudentProfileCompletionQuery request,
        CancellationToken cancellationToken
    )
    {
        var student = await _studentRepository.FindByIdAsync(request.UserId, cancellationToken);
        if (student == null)
            throw new NotFoundException($"Student with ID {request.UserId} not found");

        return CalculateProfileCompletion(student);
    }

    private static ProfileCompletionDto CalculateProfileCompletion(Student student)
    {
        var totalFields = 6; // FirstName, LastName, Email, DateOfBirth, Bio, Major
        var completedFields = 0;
        var missingFields = new List<string>();

        if (!string.IsNullOrWhiteSpace(student.FirstName))
            completedFields++;
        else
            missingFields.Add("FirstName");

        if (!string.IsNullOrWhiteSpace(student.LastName))
            completedFields++;
        else
            missingFields.Add("LastName");

        if (!string.IsNullOrWhiteSpace(student.Email))
            completedFields++;
        else
            missingFields.Add("Email");

        if (student.DateOfBirth != default)
            completedFields++;
        else
            missingFields.Add("DateOfBirth");

        if (!string.IsNullOrWhiteSpace(student.Bio))
            completedFields++;
        else
            missingFields.Add("Bio");

        if (!string.IsNullOrWhiteSpace(student.Major))
            completedFields++;
        else
            missingFields.Add("Major");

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
