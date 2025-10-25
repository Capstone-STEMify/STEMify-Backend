using Contracts.Abstractions.Services;
using Google.Protobuf.WellKnownTypes;
using MediatR;
using Order.Application.Common.Interfaces;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Order;

namespace Order.Application.Commands.Organizations.UpdateOrganization
{
    public class UpdateOrganizationCommandHandler : IRequestHandler<UpdateOrganizationCommand, GrpcOrganizationModel>
    {
        private readonly IOrderUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public UpdateOrganizationCommandHandler(IOrderUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<GrpcOrganizationModel> Handle(UpdateOrganizationCommand request, CancellationToken cancellationToken)
        {
            var organization = await _unitOfWork.Organizations.FindByIdAsync(request.Id, cancellationToken);
            if (organization == null)
                throw new KeyNotFoundException($"Organization with ID {request.Id} not found.");

            if (request.OrganizationTypeId.HasValue)
            {
                var orgType = await _unitOfWork.OrganizationTypes.FindByIdAsync(request.OrganizationTypeId.Value, cancellationToken);
                if (orgType == null)
                    throw new KeyNotFoundException($"OrganizationType with ID {request.OrganizationTypeId.Value} not found.");

                organization.OrganizationTypeId = request.OrganizationTypeId.Value;
            }

            if (request.Name != null)
                organization.Name = request.Name;

            if (request.Description != null)
                organization.Description = request.Description;

            if (request.Status.HasValue)
                organization.Status = request.Status.Value;

            if (request.ImageBytes != null && request.ImageBytes.Length > 0)
            {
                var uploadRequest = new UploadImageBytesRequest
                {
                    FileBytes = request.ImageBytes,
                    FileName = $"{organization.Name}-{Guid.NewGuid()}",
                };

                var uploadResult = await _cloudinaryService.UploadImageAsync(uploadRequest);
                if (uploadResult != null)
                {
                    organization.ImageUrl = uploadResult.AssetUrl;
                }
            }

            organization.LastModifiedDate = DateTimeOffset.UtcNow;

            await _unitOfWork.Organizations.UpdateAsync(organization, cancellationToken);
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