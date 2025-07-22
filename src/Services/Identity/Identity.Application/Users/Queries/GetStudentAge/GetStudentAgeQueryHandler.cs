using Identity.Application.Common.Interfaces;
using MediatR;

namespace Identity.Application.Users.Queries.GetStudentAge;

/// <summary>
/// Handler for GetStudentAgeQuery using Student.GetAge() method
/// </summary>
public class GetStudentAgeQueryHandler : IRequestHandler<GetStudentAgeQuery, int>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public GetStudentAgeQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(GetStudentAgeQuery request, CancellationToken cancellationToken)
    {
        // Get the student using TPT-aware repository
        var student = await _unitOfWork.Users.GetStudentAsync(request.UserId);

        if (student == null)
            throw new InvalidOperationException($"Student with ID {request.UserId} not found");

        // Use the Student.GetAge() method as specified in the requirements
        return student.GetAge();
    }
}