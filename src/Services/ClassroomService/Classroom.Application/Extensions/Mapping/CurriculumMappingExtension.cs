using Classroom.Application.Models.ClassroomModels;
using Shared.Protos.Resource;

namespace Classroom.Application.Extensions.Mapping
{
    public static class CurriculumMappingExtension
    {
        public static CurriculumModel ToCurriculumModel(this CurriculumDetails response)
        {
            if (response == null)
            {
                throw new ArgumentNullException(nameof(response), "CurriculumDetail cannot be null");
            }
            return new CurriculumModel
            {
                Id = response.Id,
                Title = response.Title,
                Description = response.Description,
                ImageUrl = response.ImageUrl,
                Code = response.Code
            };
        }
    }
}
