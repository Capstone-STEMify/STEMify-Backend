using MediatR;
using Resource.Application.Commands.Standard;
using Resource.Application.Common.Interfaces;

namespace Resource.Application.Handlers.Standard
{
    public class CreateStandardCommandHandler : IRequestHandler<CreateStandardCommand, Shared.Protos.Resource.Standard>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public CreateStandardCommandHandler(IResourceUnitOfWork unitOfWork)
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

                await _unitOfWork.Standards.AddAsync(standard, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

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
