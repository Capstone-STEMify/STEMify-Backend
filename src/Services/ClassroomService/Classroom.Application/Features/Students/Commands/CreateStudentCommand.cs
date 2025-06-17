using MediatR;

namespace Classroom.Application.Features.Students.Commands
{
    public class CreateStudentCommand : IRequest<Guid>
    {
        public Guid Id { get; set; } = default!; 
        public string StudentName { get; set; } = string.Empty;
        public string StudentEmail { get; set; } = string.Empty;
        public string? StudentImageUrl { get; set; }
    }
}
