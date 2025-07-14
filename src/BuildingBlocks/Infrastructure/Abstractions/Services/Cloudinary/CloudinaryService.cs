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

        public async Task<UploadVideoResponse> UploadVideoAsync(string filePath, string publicId)
        {
            try
            {
                var uploadParams = new VideoUploadParams
                {
                    File = new FileDescription(filePath),
                    PublicId = publicId,
                    Overwrite = true,
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                var duration = TimeSpan.FromSeconds(uploadResult.Duration);

                return new UploadVideoResponse
                {
                    VideoUri = uploadResult.Url.ToString(),
                    Duration = (int)duration.TotalMinutes,
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error uploading video: {ex.Message}");
            }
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

        public async Task<string> UploadImageAsync(UploadImageRequest file)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(file.File.FileName);
            using (var stream = file.File.OpenReadStream())
            {
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(fileName, stream),
                    PublicId = Path.GetFileNameWithoutExtension(fileName),
                    Overwrite = true,
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                return uploadResult.Url.ToString();
            }
        }

        public async Task<string> UploadImageAsync(UploadImageBytesRequest file)
        {
            using (var stream = new MemoryStream(file.FileBytes))
            {
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, stream),
                    Overwrite = true,
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                return uploadResult.Url.ToString();
            }
        }

        public async Task<string> UploadFileAsync(string filePath, string publicId)
        {
            try
            {
                string fileExtension = Path.GetExtension(filePath);
                string publicIdWithoutExtension = Path.GetFileNameWithoutExtension(publicId);

                using (var stream = System.IO.File.OpenRead(filePath))
                {
                    var uploadParams = new RawUploadParams
                    {
                        File = new FileDescription(filePath),
                        PublicId = publicIdWithoutExtension,
                        Overwrite = true,
                        UseFilename = true,
                        UniqueFilename = false,
                    };

                    var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                    return uploadResult.Url.ToString();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error uploading file: {ex.Message}");
            }
        }

        public async Task<string> UploadDocumentAsync(UploadDocumentBytesRequest request)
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
                    return uploadResult.Url.ToString();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error uploading document: {ex.Message}");
            }
        }

        public async Task<UploadVideoResponse> UploadVideoAsync(UploadVideoBytesRequest request)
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

                    return new UploadVideoResponse
                    {
                        VideoUri = uploadResult.Url.ToString(),
                        Duration = (int)duration.TotalMinutes,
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
