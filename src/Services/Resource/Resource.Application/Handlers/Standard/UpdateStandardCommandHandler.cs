using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Commands.Standard;
using Resource.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resource.Application.Handlers.Standard
{
    public class UpdateStandardCommandHandler : IRequestHandler<UpdateStandardCommand, Shared.Protos.Resource.Standard>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public UpdateStandardCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Standard> Handle(UpdateStandardCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var standard = await _unitOfWork.Repository<Domain.Entities.Standard, int>().GetByIdAsync(request.Id);
                if (standard == null) return null;

                standard.StandardName = request.StandardName;

                await _unitOfWork.Repository<Domain.Entities.Standard, int>().UpdateAsync(standard);
                await _unitOfWork.CommitAsync();
                return new Shared.Protos.Resource.Standard()
                {
                    Id = standard.Id,
                    StandardName = standard.StandardName,
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while updating the Standard: {ex.Message}", ex);
            }
        }
    }
}
