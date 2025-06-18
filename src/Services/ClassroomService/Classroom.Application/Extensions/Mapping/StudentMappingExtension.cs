using Classroom.Application.Features.Students.Commands;
using Classroom.Domain.Entities;
using EventBus.Messages;

namespace Classroom.Application.Extensions.Mapping
{
    public static class StudentMappingExtension
    {
        /// Converts a CreateStudentCommand to a Student entity.
        public static Student ToStudentEntity(this CreateStudentCommand command)
        {
            if (command == null)
            {
                throw new ArgumentNullException(
                    nameof(command),
                    "CreateStudentCommand cannot be null"
                );
            }
            return new Student
            {
                Id = command.Id,
                StudentName = command.StudentName,
                StudentEmail = command.StudentEmail,
                StudentImageUrl = command.StudentImageUrl,
            };
        }

        /// Converts a Student created event to a CreateStudentCommand.
        public static CreateStudentCommand ToCreateStudentCommand(this StudentCreatedEvent student)
        {
            if (student == null)
            {
                throw new ArgumentNullException(
                    nameof(student),
                    "StudentCreatedEvent cannot be null"
                );
            }
            return new CreateStudentCommand
            {
                Id = student.Id,
                StudentName = student.Name,
                StudentEmail = student.Email,
                StudentImageUrl = student.ImageUrl,
            };
        }
    }
}
