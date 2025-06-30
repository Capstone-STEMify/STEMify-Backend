using Shared.DTOs.Cloudinary;

namespace Contracts.Abstractions.Services
{
    public interface ICloudinaryService
    {
        Task<UploadVideoResponse> UploadVideoAsync(string filePath, string publicId);

        Task DeleteVideoAsync(string publicId);

        Task<string> UploadImageAsync(UploadImageRequest file);

        Task<string> UploadFileAsync(string filePath, string publicId);

        Task<string> UploadImageAsync(UploadImageBytesRequest file);

        Task<UploadVideoResponse> UploadVideoAsync(UploadVideoBytesRequest request);

        Task<string> UploadDocumentAsync(UploadDocumentBytesRequest request);
    }
}
