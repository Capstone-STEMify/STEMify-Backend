using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Commands.Standard;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Standard
{
    public class CreateStandardCommandHandler : IRequestHandler<CreateStandardCommand, Shared.Protos.Resource.Standard>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Standard, int, ResourceDbContext> _repo;

        public CreateStandardCommandHandler(IRepositoryBaseAsync<Domain.Entities.Standard, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<Shared.Protos.Resource.Standard> Handle(CreateStandardCommand request, CancellationToken cancellationToken)
        {
            try
            {

                var standard = new Domain.Entities.Standard
                {
                    StandardName = request.StandardName,

                };

                await _repo.CreateAsync(standard);
                await _repo.SaveChangesAsync();

                return new Shared.Protos.Resource.Standard()
                {
                    Id = standard.Id,
                    StandardName = standard.StandardName,
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while creating the Standard: {ex.Message}", ex);
            }
        }
    }
}
