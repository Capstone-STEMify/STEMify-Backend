using Business.Models.Skill;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Resource;

namespace Business.Extensions.Mapping
{
    public static class SkillMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static Models.Skill.SkillResponse ToSkillResponse(
            this Shared.Protos.Resource.SkillResponse grpcSkillModel
        )
        {
            if (grpcSkillModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcSkillModel),
                    "GRPC Skill model cannot be null"
                );
            }
            return new Models.Skill.SkillResponse
            {
                Id = grpcSkillModel.Id,
                SkillName = grpcSkillModel.SkillName,
                IconUrl = grpcSkillModel.IconUrl,
                Description = grpcSkillModel.Description,
            };
        }

        public static PageList<Models.Skill.SkillResponse> ToPagedSkillResponse(
            this PagedSkillList grpcPagedSkillsResponse
        )
        {
            if (grpcPagedSkillsResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedSkillsResponse),
                    "GRPC Paged Skills response cannot be null"
                );
            }
            var items = grpcPagedSkillsResponse.Skills.Select(c => c.ToSkillResponse()).ToList();
            return new PageList<Models.Skill.SkillResponse>(
                items,
                grpcPagedSkillsResponse.PageNumber,
                grpcPagedSkillsResponse.PageSize,
                grpcPagedSkillsResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request

        public static CreateSkillRequest ToCreateSkillRequest(this SkillCreateRequest skillCreate)
        {
            if (skillCreate == null)
            {
                throw new ArgumentNullException(
                    nameof(skillCreate),
                    "Skill create request cannot be null"
                );
            }
            return new CreateSkillRequest
            {
                SkillName = skillCreate.SkillName,
                IconUrl = skillCreate.IconUrl,
                Description = skillCreate.Description,
            };
        }

        public static QuerySkillsRequest ToGetSkillsRequest(this SkillParams skillParams)
        {
            if (skillParams == null)
            {
                throw new ArgumentNullException(
                    nameof(skillParams),
                    "Skill parameters cannot be null"
                );
            }
            return new QuerySkillsRequest
            {
                PageNumber = skillParams.PageNumber,
                PageSize = skillParams.PageSize,
                Search = skillParams.Search ?? string.Empty,
                OrderBy = skillParams.OrderBy?.ToLower() ?? string.Empty,
            };
        }

        public static UpdateSkillRequest ToUpdateSkillRequest(this SkillUpdateRequest skillUpdate)
        {
            if (skillUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(skillUpdate),
                    "Skill update request cannot be null"
                );
            }
            return new UpdateSkillRequest
            {
                SkillName = skillUpdate.SkillName,
                IconUrl = skillUpdate.IconUrl,
                Description = skillUpdate.Description,
            };
        }
    }
}
