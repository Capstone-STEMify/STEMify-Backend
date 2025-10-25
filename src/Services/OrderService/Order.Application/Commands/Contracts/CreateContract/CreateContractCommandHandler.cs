using Contracts.Abstractions.Services;
using Google.Protobuf.WellKnownTypes;
using MediatR;
using Order.Application.Common.Interfaces;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Order;

namespace Order.Application.Commands.Contracts.CreateContract
{
    public class CreateContractCommandHandler : IRequestHandler<CreateContractCommand, GrpcContractModel>
    {
        private readonly IOrderUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public CreateContractCommandHandler(IOrderUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<GrpcContractModel> Handle(CreateContractCommand request, CancellationToken cancellationToken)
        {
            var org = await _unitOfWork.Contracts.FindByIdAsync(request.OrganizationId, cancellationToken);
            if (org == null)
                throw new KeyNotFoundException($"Organization with ID {request.OrganizationId} not found.");

            var organization = new Domain.Entities.Contract
            {
                Name = request.Name,
                Description = request.Description,
                OrganizationId = request.OrganizationId,
            };

            if (request.FileBytes != null && request.FileBytes.Length > 0)
            {
                var uploadRequest = new UploadDocumentBytesRequest
                {
                    FileBytes = request.FileBytes,
                    FileName = $"{request.Name}-{Guid.NewGuid()}",
                    ContentType = "application/pdf",
                };

                var uploadResult = await _cloudinaryService.UploadDocumentAsync(uploadRequest);
                if (uploadResult != null)
                {
                    organization.FileUrl = uploadResult.AssetUrl;
                }
            }

            await _unitOfWork.Contracts.AddAsync(organization, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new GrpcContractModel()
            {
                Id = organization.Id,
                Name = organization.Name,
                Description = organization.Description,
                FileUrl = organization.FileUrl,
                OrganizationId = organization.OrganizationId,
                CreatedDate = Timestamp.FromDateTimeOffset(organization.CreatedDate),
                LastModifiedDate = organization.LastModifiedDate != null
                    ? Timestamp.FromDateTimeOffset(organization.LastModifiedDate.Value)
                    : null,
            };

            return response;
        }
    }
}