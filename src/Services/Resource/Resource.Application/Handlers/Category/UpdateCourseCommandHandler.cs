using Contracts.Abstractions.Persistence;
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
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public UpdateCategoryCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Category> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var category = await _unitOfWork.Repository<Domain.Entities.Category, int>().GetByIdAsync(request.Id);
                if (category == null) return null;

                category.CategoryName = request.CategoryName;
                category.Slug = request.Slug;

                await _unitOfWork.Repository<Domain.Entities.Category, int>().UpdateAsync(category);
                await _unitOfWork.CommitAsync();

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
