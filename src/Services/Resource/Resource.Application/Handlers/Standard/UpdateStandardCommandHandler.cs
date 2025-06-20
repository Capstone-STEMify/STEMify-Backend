using MediatR;
using Resource.Application.Commands.Standard;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.Standards;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Standard
{
    public class UpdateStandardCommandHandler
        : IRequestHandler<UpdateStandardCommand, StandardResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateStandardCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<StandardResponse> Handle(
            UpdateStandardCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new StandardByIdSpecification(request.Id);
                var standard = await _unitOfWork.Standards.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );
                if (standard == null)
                    return null;

                standard.StandardName = request.StandardName;

                await _unitOfWork.Standards.UpdateAsync(standard, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new StandardResponse()
                {
                    Id = standard.Id,
                    StandardName = standard.StandardName,
                };
                response.CourseIds.AddRange(
                    standard.CourseStandards?.Select(x => x.CourseId.ToString())
                        ?? Enumerable.Empty<string>()
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while updating the Standard: {ex.Message}",
                    ex
                );
            }
        }
    }
}
