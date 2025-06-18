using Business.Models.AgeRange;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Resource;

namespace Business.Extensions.Mapping
{
    public static class AgeRangeMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static Models.AgeRange.AgeRangeResponse ToAgeRangeResponse(
            this Shared.Protos.Resource.AgeRangeResponse grpcAgeRangeModel
        )
        {
            if (grpcAgeRangeModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcAgeRangeModel),
                    "GRPC AgeRange model cannot be null"
                );
            }
            return new Models.AgeRange.AgeRangeResponse
            {
                Id = grpcAgeRangeModel.Id,
                AgeRangeLabel = grpcAgeRangeModel.AgeRangeLabel,
                MinAge = grpcAgeRangeModel.MinAge,
                MaxAge = grpcAgeRangeModel.MaxAge,
            };
        }

        public static PageList<Models.AgeRange.AgeRangeResponse> ToPagedAgeRangeResponse(
            this PagedAgeRangeList grpcPagedAgeRangesResponse
        )
        {
            if (grpcPagedAgeRangesResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedAgeRangesResponse),
                    "GRPC Paged AgeRanges response cannot be null"
                );
            }
            var items = grpcPagedAgeRangesResponse
                .AgeRanges.Select(c => c.ToAgeRangeResponse())
                .ToList();
            return new PageList<Models.AgeRange.AgeRangeResponse>(
                items,
                grpcPagedAgeRangesResponse.PageNumber,
                grpcPagedAgeRangesResponse.PageSize,
                grpcPagedAgeRangesResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request

        public static CreateAgeRangeRequest ToCreateAgeRangeRequest(
            this AgeRangeCreateRequest ageRangeCreate
        )
        {
            if (ageRangeCreate == null)
            {
                throw new ArgumentNullException(
                    nameof(ageRangeCreate),
                    "AgeRange create request cannot be null"
                );
            }
            return new CreateAgeRangeRequest
            {
                AgeRangeLabel = ageRangeCreate.AgeRangeLabel,
                MinAge = ageRangeCreate.MinAge,
                MaxAge = ageRangeCreate.MaxAge,
            };
        }

        public static QueryAgeRangesRequest ToGetAgeRangesRequest(
            this AgeRangeParams ageRangeParams
        )
        {
            if (ageRangeParams == null)
            {
                throw new ArgumentNullException(
                    nameof(ageRangeParams),
                    "AgeRange parameters cannot be null"
                );
            }
            return new QueryAgeRangesRequest
            {
                PageNumber = ageRangeParams.PageNumber,
                PageSize = ageRangeParams.PageSize,
                Search = ageRangeParams.Search ?? string.Empty,
                OrderBy = ageRangeParams.OrderBy?.ToLower() ?? string.Empty,
                Age = ageRangeParams.Age,
            };
        }

        public static UpdateAgeRangeRequest ToUpdateAgeRangeRequest(
            this AgeRangeUpdateRequest ageRangeUpdate
        )
        {
            if (ageRangeUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(ageRangeUpdate),
                    "AgeRange update request cannot be null"
                );
            }
            return new UpdateAgeRangeRequest
            {
                AgeRangeLabel = ageRangeUpdate.AgeRangeLabel,
                MinAge = ageRangeUpdate.MinAge,
                MaxAge = ageRangeUpdate.MaxAge,
            };
        }
    }
}
