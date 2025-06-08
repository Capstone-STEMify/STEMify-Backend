using Contracts.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Resource.Application.Queries.Category;
using Resource.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resource.Application.Handlers.Category
{
    public class GetCategoryListQueryHandler : IRequestHandler<GetCategoryListQuery, List<Shared.Protos.Resource.Category>>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Category, int, ResourceDbContext> _repo;

        public GetCategoryListQueryHandler(IRepositoryBaseAsync<Domain.Entities.Category, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<List<Shared.Protos.Resource.Category>> Handle(GetCategoryListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var categories = await _repo.FindAll().ToListAsync(cancellationToken);
                return categories.Select(Category => new Shared.Protos.Resource.Category
                {
                    Id = Category.Id,
                    CategoryName = Category.CategoryName,
                    Slug = Category.Slug
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the Category list: {ex.Message}", ex);
            }
        }
    }
}
