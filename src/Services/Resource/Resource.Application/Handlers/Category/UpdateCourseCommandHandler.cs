using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Commands.Category;
using Resource.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resource.Application.Handlers.Category
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Shared.Protos.Resource.Category>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Category, int, ResourceDbContext> _repo;

        public UpdateCategoryCommandHandler(IRepositoryBaseAsync<Domain.Entities.Category, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<Shared.Protos.Resource.Category> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var category = await _repo.GetByIdAsync(request.Id);
                if (category == null) return null;

                category.CategoryName = request.CategoryName;
                category.Slug = request.Slug;

                await _repo.UpdateAsync(category);
                await _repo.SaveChangesAsync();
                return new Shared.Protos.Resource.Category()
                {
                    Id = category.Id,
                    CategoryName = category.CategoryName,
                    Slug = category.Slug,
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while updating the Category: {ex.Message}", ex);
            }
        }
    }
}
