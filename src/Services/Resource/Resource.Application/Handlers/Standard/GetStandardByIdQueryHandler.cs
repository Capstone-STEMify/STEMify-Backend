using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Queries.Standard;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Standard
{
    public class GetStandardByIdQueryHandler : IRequestHandler<GetStandardByIdQuery, Shared.Protos.Resource.Standard>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Standard, int, ResourceDbContext> _repo;

        public GetStandardByIdQueryHandler(IRepositoryBaseAsync<Domain.Entities.Standard, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<Shared.Protos.Resource.Standard> Handle(GetStandardByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var standard = await _repo.GetByIdAsync(request.Id);
                if (standard == null)
                    throw new KeyNotFoundException($"Standard with ID {request.Id} not found.");

                return new Shared.Protos.Resource.Standard()
                {
                    Id = standard.Id,
                    StandardName = standard.StandardName,
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the Standard: {ex.Message}", ex);
            }
        }
    }
}
