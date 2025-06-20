using Business.Models.Standard;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Resource;

namespace Business.Extensions.Mapping
{
    public static class StandardMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static Models.Standard.StandardResponse ToStandardResponse(
            this Shared.Protos.Resource.StandardResponse grpcStandardModel
        )
        {
            if (grpcStandardModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcStandardModel),
                    "GRPC Standard model cannot be null"
                );
            }
            return new Models.Standard.StandardResponse
            {
                Id = grpcStandardModel.Id,
                StandardName = grpcStandardModel.StandardName,
            };
        }

        public static PageList<Models.Standard.StandardResponse> ToPagedStandardResponse(
            this PagedStandardList grpcPagedStandardsResponse
        )
        {
            if (grpcPagedStandardsResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedStandardsResponse),
                    "GRPC Paged Standards response cannot be null"
                );
            }
            var items = grpcPagedStandardsResponse
                .Standards.Select(c => c.ToStandardResponse())
                .ToList();
            return new PageList<Models.Standard.StandardResponse>(
                items,
                grpcPagedStandardsResponse.PageNumber,
                grpcPagedStandardsResponse.PageSize,
                grpcPagedStandardsResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request

        public static CreateStandardRequest ToCreateStandardRequest(
            this StandardCreateRequest standardCreate
        )
        {
            if (standardCreate == null)
            {
                throw new ArgumentNullException(
                    nameof(standardCreate),
                    "Standard create request cannot be null"
                );
            }
            return new CreateStandardRequest { StandardName = standardCreate.StandardName };
        }

        public static QueryStandardsRequest ToGetStandardsRequest(
            this StandardParams standardParams
        )
        {
            if (standardParams == null)
            {
                throw new ArgumentNullException(
                    nameof(standardParams),
                    "Standard parameters cannot be null"
                );
            }
            return new QueryStandardsRequest
            {
                PageNumber = standardParams.PageNumber,
                PageSize = standardParams.PageSize,
                Search = standardParams.Search ?? string.Empty,
                OrderBy = standardParams.OrderBy?.ToLower() ?? string.Empty,
            };
        }

        public static UpdateStandardRequest ToUpdateStandardRequest(
            this StandardUpdateRequest standardUpdate
        )
        {
            if (standardUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(standardUpdate),
                    "Standard update request cannot be null"
                );
            }
            return new UpdateStandardRequest { StandardName = standardUpdate.StandardName };
        }
    }
}
