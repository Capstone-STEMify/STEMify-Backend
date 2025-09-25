using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Contracts.Abstractions.Services;
using Microsoft.Extensions.Configuration;
using Shared.DTOs.Cloudinary;

namespace Infrastructure.Abstractions.Services.Cloudinary
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly CloudinaryDotNet.Cloudinary _cloudinary;

        public CloudinaryService(IConfiguration configuration)
        {
            _cloudinary = new CloudinaryDotNet.Cloudinary(
                new Account(
                    configuration["Cloudinary:CloudName"],
                    configuration["Cloudinary:ApiKey"],
                    configuration["Cloudinary:ApiSecret"]
                )
            );
        }       

        public async Task DeleteVideoAsync(string publicId)
        {
            try
            {
                var deletionParams = new DeletionParams(publicId)
                {
                    ResourceType = ResourceType.Video,
                };

                var deletionResult = await _cloudinary.DestroyAsync(deletionParams);

                if (deletionResult.Result == "ok")
                {
                    Console.WriteLine("Video deleted successfully!");
                }
                else
                {
                    Console.WriteLine($"Failed to delete video. Status: {deletionResult.Result}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting video: {ex.Message}");
            }
        }

        public async Task<UploadAssetResponse> UploadImageAsync(UploadImageBytesRequest file)
        {
            using (var stream = new MemoryStream(file.FileBytes))
            {
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, stream),
                    Overwrite = true,
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                return new UploadAssetResponse
                {
                    AssetUrl = uploadResult.Url.ToString(),
                    Size = uploadResult.Bytes,
                    Width = uploadResult.Width,
                    Height = uploadResult.Height,
                    Format = uploadResult.Format,
                    Type = uploadResult.ResourceType,
                    PublicId = uploadResult.PublicId
                };
            }
        }

        public async Task<UploadAssetResponse> UploadDocumentAsync(UploadDocumentBytesRequest request)
        {
            try
            {
                using (var stream = new MemoryStream(request.FileBytes))
                {
                    var uploadParams = new RawUploadParams
                    {
                        File = new FileDescription(request.FileName, stream),
                        Overwrite = true,
                        PublicId = Path.GetFileName(request.FileName),
                    };

                    var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                    return new UploadAssetResponse
                    {
                        AssetUrl = uploadResult.Url.ToString(),
                        Format = Path.GetExtension(request.FileName).Trim('.'),
                        Type = "raw",
                        Size = request.FileBytes.Length,
                        PublicId = uploadResult.PublicId
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error uploading document: {ex.Message}");
            }
        }

        public async Task<UploadAssetResponse> UploadVideoAsync(UploadVideoBytesRequest request)
        {
            try
            {
                using (var stream = new MemoryStream(request.FileBytes))
                {
                    var uploadParams = new VideoUploadParams
                    {
                        File = new FileDescription(request.FileName, stream),
                        Overwrite = true,
                        PublicId = Path.GetFileNameWithoutExtension(request.FileName),
                    };

                    var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                    var duration = TimeSpan.FromSeconds(uploadResult.Duration);

                    return new UploadAssetResponse
                    {
                        AssetUrl = uploadResult.Url.ToString(),
                        Duration = (int?)TimeSpan.FromSeconds(uploadResult.Duration).TotalMinutes,
                        Format = Path.GetExtension(request.FileName).Trim('.'),
                        Type = "video",
                        Size = request.FileBytes.Length,
                        PublicId = uploadResult.PublicId
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error uploading video: {ex.Message}");
            }
        }
    }
}
