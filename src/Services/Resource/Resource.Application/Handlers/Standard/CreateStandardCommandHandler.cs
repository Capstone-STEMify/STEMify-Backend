using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Commands.Standard;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Standard
{
    public class CreateStandardCommandHandler : IRequestHandler<CreateStandardCommand, Shared.Protos.Resource.Standard>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public CreateStandardCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Standard> Handle(CreateStandardCommand request, CancellationToken cancellationToken)
        {
            try
            {

                var standard = new Domain.Entities.Standard
                {
                    StandardName = request.StandardName,

                };

                await _unitOfWork.Repository<Domain.Entities.Standard, int>().CreateAsync(standard);
                await _unitOfWork.CommitAsync();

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
