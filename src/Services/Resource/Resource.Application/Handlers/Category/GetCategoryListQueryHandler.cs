using Contracts.Abstractions.Persistence;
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
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public GetCategoryListQueryHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Shared.Protos.Resource.Category>> Handle(GetCategoryListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var categories = await _unitOfWork.Repository<Domain.Entities.Category, int>()
                    .FindAll()
                    .ToListAsync(cancellationToken);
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
