using Business.Models.Category;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Resource;

namespace Business.Extensions.Mapping
{
    public static class CategoryMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static Models.Category.CategoryResponse ToCategoryResponse(
            this Shared.Protos.Resource.CategoryResponse grpcCategoryModel
        )
        {
            if (grpcCategoryModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcCategoryModel),
                    "GRPC Category model cannot be null"
                );
            }
            return new Models.Category.CategoryResponse
            {
                Id = grpcCategoryModel.Id,
                CategoryName = grpcCategoryModel.CategoryName,
                Slug = grpcCategoryModel.Slug,
            };
        }

        public static PageList<Models.Category.CategoryResponse> ToPagedCategoryResponse(
            this PagedCategoryList grpcPagedCategoriesResponse
        )
        {
            if (grpcPagedCategoriesResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedCategoriesResponse),
                    "GRPC Paged Categories response cannot be null"
                );
            }
            var items = grpcPagedCategoriesResponse
                .Categories.Select(c => c.ToCategoryResponse())
                .ToList();
            return new PageList<Models.Category.CategoryResponse>(
                items,
                grpcPagedCategoriesResponse.PageNumber,
                grpcPagedCategoriesResponse.PageSize,
                grpcPagedCategoriesResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request

        public static CreateCategoryRequest ToCreateCategoryRequest(
            this CategoryCreateRequest categoryCreate
        )
        {
            if (categoryCreate == null)
            {
                throw new ArgumentNullException(
                    nameof(categoryCreate),
                    "Category create request cannot be null"
                );
            }
            return new CreateCategoryRequest
            {
                CategoryName = categoryCreate.CategoryName,
                Slug = categoryCreate.Slug,
            };
        }

        public static QueryCategoriesRequest ToGetCategoriesRequest(
            this CategoryParams categoryParams
        )
        {
            if (categoryParams == null)
            {
                throw new ArgumentNullException(
                    nameof(categoryParams),
                    "Category parameters cannot be null"
                );
            }
            return new QueryCategoriesRequest
            {
                PageNumber = categoryParams.PageNumber,
                PageSize = categoryParams.PageSize,
                Search = categoryParams.Search ?? string.Empty,
                OrderBy = categoryParams.OrderBy?.ToLower() ?? string.Empty,
            };
        }

        public static UpdateCategoryRequest ToUpdateCategoryRequest(
            this CategoryUpdateRequest categoryUpdate
        )
        {
            if (categoryUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(categoryUpdate),
                    "Category update request cannot be null"
                );
            }
            return new UpdateCategoryRequest
            {
                CategoryName = categoryUpdate.CategoryName,
                Slug = categoryUpdate.Slug,
            };
        }
    }
}
