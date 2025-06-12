using Contracts.Abstractions.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Resource.Application.Queries.Standard;
using Resource.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resource.Application.Handlers.Standard
{
    public class GetStandardListQueryHandler : IRequestHandler<GetStandardListQuery, List<Shared.Protos.Resource.Standard>>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public GetStandardListQueryHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Shared.Protos.Resource.Standard>> Handle(GetStandardListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var standards = await _unitOfWork.Repository<Domain.Entities.Standard, int>()
                    .FindAll()
                    .ToListAsync(cancellationToken);
                return standards.Select(Standard => new Shared.Protos.Resource.Standard
                {
                    Id = Standard.Id,
                    StandardName = Standard.StandardName,
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the Standard list: {ex.Message}", ex);
            }
        }
    }
}
