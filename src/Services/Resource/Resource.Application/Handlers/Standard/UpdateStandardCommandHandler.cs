using Contracts.Common.Interfaces;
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
        private readonly IRepositoryBaseAsync<Domain.Entities.Standard, int, ResourceDbContext> _repo;

        public UpdateStandardCommandHandler(IRepositoryBaseAsync<Domain.Entities.Standard, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<Shared.Protos.Resource.Standard> Handle(UpdateStandardCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var standard = await _repo.GetByIdAsync(request.Id);
                if (standard == null) return null;

                standard.StandardName = request.StandardName;

                await _repo.UpdateAsync(standard);
                await _repo.SaveChangesAsync();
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
