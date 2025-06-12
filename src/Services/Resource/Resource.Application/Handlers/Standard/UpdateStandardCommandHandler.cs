using MediatR;
using Resource.Application.Commands.Standard;
using Resource.Application.Common.Interfaces;

namespace Resource.Application.Handlers.Standard
{
    public class UpdateStandardCommandHandler : IRequestHandler<UpdateStandardCommand, Shared.Protos.Resource.Standard>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateStandardCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Standard> Handle(UpdateStandardCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var standard = await _unitOfWork.Standards.FindByIdAsync(request.Id, cancellationToken);
                if (standard == null) return null;

                standard.StandardName = request.StandardName;

                await _unitOfWork.Standards.UpdateAsync(standard, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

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
