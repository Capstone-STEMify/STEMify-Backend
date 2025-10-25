using Contracts.Abstractions.Services;
using Google.Protobuf.WellKnownTypes;
using MediatR;
using Order.Application.Common.Interfaces;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Order;

namespace Order.Application.Commands.Organizations.CreateOrganization
{
    public class CreateOrganizationCommandHandler : IRequestHandler<CreateOrganizationCommand, GrpcOrganizationModel>
    {
        private readonly IOrderUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public CreateOrganizationCommandHandler(IOrderUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<GrpcOrganizationModel> Handle(CreateOrganizationCommand request, CancellationToken cancellationToken)
        {
            var orgType = await _unitOfWork.OrganizationTypes.FindByIdAsync(request.OrganizationTypeId, cancellationToken);
            if (orgType == null)
                throw new KeyNotFoundException($"OrganizationType with ID {request.OrganizationTypeId} not found.");

            var organization = new Domain.Entities.Organization
            {
                Name = request.Name,
                Description = request.Description,
                OrganizationTypeId = request.OrganizationTypeId,
            };

            if (request.ImageBytes != null && request.ImageBytes.Length > 0)
            {
                var uploadRequest = new UploadImageBytesRequest
                {
                    FileBytes = request.ImageBytes,
                    FileName = $"{request.Name}-{Guid.NewGuid()}",
                };

                var uploadResult = await _cloudinaryService.UploadImageAsync(uploadRequest);
                if (uploadResult != null)
                {
                    organization.ImageUrl = uploadResult.AssetUrl;
                }
            }

            await _unitOfWork.Organizations.AddAsync(organization, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new GrpcOrganizationModel()
            {
                Id = organization.Id,
                Name = organization.Name,
                Description = organization.Description,
                ImageUrl = organization.ImageUrl,
                OrganizationTypeId = organization.OrganizationTypeId,
                Status = organization.Status.ToString(),
                CreatedDate = Timestamp.FromDateTimeOffset(organization.CreatedDate),
                LastModifiedDate = organization.LastModifiedDate != null
                    ? Timestamp.FromDateTimeOffset(organization.LastModifiedDate.Value)
                    : null,
            };

            return response;
        }
    }
}