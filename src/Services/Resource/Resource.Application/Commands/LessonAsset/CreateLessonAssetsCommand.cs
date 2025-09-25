using MediatR;
using Resource.Application.Models.Lesson;

namespace Resource.Application.Commands.LessonAsset
{
    public class CreateLessonAssetsCommand : IRequest<bool>
    {
        public List<CreateLessonAssetRequest> Assets { get; set; } = [];
    }
}
