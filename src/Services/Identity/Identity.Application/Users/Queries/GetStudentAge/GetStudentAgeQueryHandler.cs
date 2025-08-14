using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using MediatR;

namespace Identity.Application.Users.Queries.GetStudentAge;

/// <summary>
/// Handler for GetStudentAgeQuery using Student.GetAge() method
/// </summary>
public class GetStudentAgeQueryHandler(IIdentityUnitOfWork unitOfWork)
    : IRequestHandler<GetStudentAgeQuery, int>
{
    public async Task<int> Handle(GetStudentAgeQuery request, CancellationToken cancellationToken)
    {
        // Get the student using TPT-aware repository
        var student = await unitOfWork.Users.GetStudentAsync(request.UserId);

        if (student is null)
            throw new NotFoundException($"Student with ID {request.UserId} not found");

        // Use the Student.GetAge() method as specified in the requirements
        return student.GetAge();
    }
}
