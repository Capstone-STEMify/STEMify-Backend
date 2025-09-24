using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Resource.Application.Common.Interfaces;
using Resource.Application.Models.ExportData;
using Resource.Application.Queries.Exporter;
using Resource.Application.Specifications.Lessons;
using Shared.Protos.Resource;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Resource.Application.Handlers.Exporter
{
    public class GetExportedLessonHandler : IRequestHandler<GetExportedLesson, ExportLessonResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly ILogger<GetExportedLessonHandler> _logger;
        private readonly IConfiguration _configuration;

        public GetExportedLessonHandler(IResourceUnitOfWork unitOfWork, ILogger<GetExportedLessonHandler> logger, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<ExportLessonResponse> Handle(
            GetExportedLesson request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var stream = await ExportLessonStreamAsync(request.Id);
                var fileName = $"lesson-{request.Id}.rsa";

                byte[] bytes;
                using (var ms = new MemoryStream())
                {
                    await stream.CopyToAsync(ms);
                    bytes = ms.ToArray();
                }
                var zipData = Google.Protobuf.ByteString.CopyFrom(bytes);
                return new ExportLessonResponse
                {
                    ZipData = zipData,
                    Filename = fileName,
                    Size = zipData.Length
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the lesson: {ex.Message}",
                    ex
                );
            }
        }

        public async Task<byte[]> ExportLessonAsync(int lessonId)
        {
            using var stream = await ExportLessonStreamAsync(lessonId);
            return ((MemoryStream)stream).ToArray();
        }

        public async Task<Stream> ExportLessonStreamAsync(int lessonId)
        {
            var lesson = await GetLessonWithDetailsAsync(lessonId);
            if (lesson == null)
            {
                throw new ArgumentException($"Lesson with ID {lessonId} not found");
            }

            var memoryStream = new MemoryStream();
            using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
            {
                await CreateManifestAsync(archive, lesson);
                await CreateSectionsAsync(archive, lesson);
                await CreateConfigAsync(archive);
            }

            memoryStream.Position = 0;
            return memoryStream;
        }

        private async Task<LessonExportModel?> GetLessonWithDetailsAsync(int lessonId)
        {
            var spec = new LessonDetailByIdSpecification(lessonId);
            var lesson = await _unitOfWork.Lessons.FirstOrDefaultAsync(spec);

            if (lesson == null)
                throw new KeyNotFoundException($"Lesson with ID {lessonId} not found.");

            // Project the lesson entity to an anonymous object
            var result = new LessonExportModel
            {
                Id = lesson.Id,
                Level = lesson.Course.Level.ToString(),
                Topics = lesson.LessonTopics.Select(t => t.Topic.Name.Trim()).ToList(),
                Title = lesson.Title,
                Description = lesson.Description,
                LearningOutcome = lesson.LearningOutcome,
                Duration = lesson.Duration,
                CreatedDate = lesson.CreatedDate,
                Sections = lesson.Sections
        .OrderBy(s => s.OrderIndex)
        .Select(s => new SectionExportModel
        {
            Id = s.Id,
            Title = s.Title,
            Description = s.Description,
            OrderIndex = s.OrderIndex,
            Duration = s.Duration,
            Contents = s.Contents
                .Where(c => c.Status == Domain.Enums.ContentStatus.Published)
                .Select(c => new ContentExportModel
                {
                    Id = c.Id,
                    ContentType = c.ContentType.ToString(),
                    ContentBody = c.ContentBody,
                    //FileName = c.FileName,
                    //FileUrl = c.FileUrl
                }).ToList(),
            Quizzes = s.Quizzes
                .Where(q => q.Status == Domain.Enums.QuizStatus.Published)
                .Select(q => new QuizExportDataModel
                {
                    Id = q.Id,
                    Title = q.Title,
                    TotalMarks = q.TotalMarks,
                    PassingMarks = q.PassingMarks,
                    Duration = q.Duration,
                    Questions = q.Questions
                        .OrderBy(qu => qu.OrderIndex)
                        .Select(qu => new QuestionExportModel
                        {
                            Id = qu.Id,
                            Content = qu.Content,
                            QuestionType = qu.QuestionType.ToString(),
                            OrderIndex = qu.OrderIndex,
                            Answers = qu.Answers.Select(a => new AnswerExportModel
                            {
                                Id = a.Id,
                                Content = a.Content,
                                IsCorrect = a.IsCorrect
                            }).ToList()
                        }).ToList()
                }).ToList()
        }).ToList()
            };
            return result;
        }

        private async Task CreateManifestAsync(ZipArchive archive, LessonExportModel lesson)
        {
            try
            {
                var slideIndex = 1;
                var slides = new List<SlideManifest>();
                var assets = new AssetsManifest();

                List<string> tags = lesson.Topics ?? new List<string>();
                string difficulty = lesson.Level ?? "";

                foreach (var section in lesson.Sections)
                {
                    // Process contents as slides
                    foreach (var content in section.Contents)
                    {
                        var slideId = $"slide-{slideIndex:000}";
                        var fileName = $"{slideIndex:000}.html";

                        var slide = new SlideManifest
                        {
                            Id = slideId,
                            Title = section.Title,
                            Description = section.Description,
                            File = $"slides/{fileName}",
                            Type = content.ContentType.ToString(),
                            Duration = section.Duration / section.Contents.Count(), // Distribute section duration
                            Tags = tags,
                            Difficulty = difficulty,
                            HasQuiz = false,
                            HasAnnotation = true,
                            HasMedia = HasMediaContent(content.ContentBody)
                        };

                        slides.Add(slide);
                        slideIndex++;
                    }

                    // Process quizzes as slides
                    foreach (var quiz in section.Quizzes)
                    {
                        var slideId = $"quiz-{quiz.Id}";
                        var fileName = $"quiz-{quiz.Id}.json";

                        var slide = new SlideManifest
                        {
                            Id = slideId,
                            Title = quiz.Title,
                            Description = quiz.Title,
                            File = $"slides/{fileName}",
                            Type = "quiz",
                            Duration = quiz.Duration,
                            Tags = new List<string> { "quiz", "assessment" },
                            Difficulty = "medium",
                            HasQuiz = true,
                            HasAnnotation = false,
                            HasMedia = false
                        };

                        slides.Add(slide);
                    }
                }

                // Extract assets from content
                assets = await ExtractAssetsAsync(lesson);

                var manifest = new ManifestModel
                {
                    Id = $"lesson-{lesson.Id}",
                    Title = lesson.Title,
                    Description = lesson.Description,
                    Author = "STEM Education Team",
                    Version = "1.0.0",
                    CreatedAt = lesson.CreatedDate.UtcDateTime,
                    LastModified = DateTime.UtcNow,
                    TotalSlides = slides.Count,
                    Slides = slides,
                    Assets = assets,
                    Metadata = new LessonMetadata
                    {
                        Language = "en",
                        Subject = "STEM",
                        Grade = "K-12",
                        Keywords = ExtractKeywords(lesson),
                        License = "CC-BY-4.0",
                        CustomMetadata = new Dictionary<string, object>
                    {
                        { "learningOutcome", lesson.LearningOutcome },
                        { "originalLessonId", lesson.Id },
                        { "exportedAt", DateTime.UtcNow }
                    }
                    }
                };

                var manifestEntry = archive.CreateEntry("manifest.json");
                using var manifestStream = manifestEntry.Open();
                var jsonOptions = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                await JsonSerializer.SerializeAsync(manifestStream, manifest, jsonOptions);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to create manifest: {ex.Message}", ex);
            }
        }

        private string GetSlideType(int contentType)
        {
            return contentType switch
            {
                1 => "html", // Text content
                2 => "video",
                3 => "audio",
                4 => "image",
                5 => "document",
                _ => "html"
            };
        }

        private List<string> ExtractTagsFromContent(string contentBody)
        {
            var tags = new List<string> { "stem" };

            // Simple keyword extraction - you can enhance this
            if (contentBody.ToLower().Contains("khoa học") || contentBody.ToLower().Contains("science"))
                tags.Add("science");
            if (contentBody.ToLower().Contains("công nghệ") || contentBody.ToLower().Contains("technology"))
                tags.Add("technology");
            if (contentBody.ToLower().Contains("kỹ thuật") || contentBody.ToLower().Contains("engineering"))
                tags.Add("engineering");
            if (contentBody.ToLower().Contains("toán") || contentBody.ToLower().Contains("math"))
                tags.Add("math");

            return tags;
        }

        private bool HasMediaContent(string contentBody)
        {
            return contentBody.Contains("<img") ||
                   contentBody.Contains("<video") ||
                   contentBody.Contains("<audio") ||
                   contentBody.Contains("youtube.com") ||
                   contentBody.Contains(".mp4") ||
                   contentBody.Contains(".mp3") ||
                   contentBody.Contains(".png") ||
                   contentBody.Contains(".jpg");
        }

        private List<string> ExtractKeywords(LessonExportModel lesson)
        {
            var keywords = new List<string> { "STEM", "khoa học", "công nghệ", "kỹ thuật", "toán học" };

            // Extract from title and description
            var text = $"{lesson.Title} {lesson.Description} {lesson.LearningOutcome}".ToLower();

            if (text.Contains("robot")) keywords.Add("robotics");
            if (text.Contains("lập trình")) keywords.Add("programming");
            if (text.Contains("arduino")) keywords.Add("arduino");
            if (text.Contains("sensor")) keywords.Add("sensors");

            return keywords.Distinct().ToList();
        }

        private async Task<AssetsManifest> ExtractAssetsAsync(LessonExportModel lesson)
        {
            var assets = new AssetsManifest();

            foreach (var section in lesson.Sections)
            {
                foreach (var content in section.Contents)
                {
                    // Extract URLs from HTML content body
                    var imageUrls = ExtractImageUrlsFromHtml(content.ContentBody);
                    var videoUrls = ExtractVideoUrlsFromHtml(content.ContentBody);
                    var audioUrls = ExtractAudioUrlsFromHtml(content.ContentBody);

                    // Process image URLs
                    foreach (var imageUrl in imageUrls)
                    {
                        var fileName = GetFileNameFromCloudinaryUrl(imageUrl);
                        var assetItem = new AssetItem
                        {
                            Id = $"asset-{Guid.NewGuid():N}",
                            Name = fileName,
                            Path = $"assets/images/{fileName}",
                            Type = "image",
                            Size = await GetFileSizeAsync(imageUrl),
                            MimeType = GetMimeType(imageUrl)
                        };
                        assets.Images.Add(assetItem);
                    }

                    // Process video URLs
                    foreach (var videoUrl in videoUrls)
                    {
                        var fileName = GetFileNameFromCloudinaryUrl(videoUrl);
                        var assetItem = new AssetItem
                        {
                            Id = $"asset-{Guid.NewGuid():N}",
                            Name = fileName,
                            Path = $"assets/video/{fileName}",
                            Type = "video",
                            Size = await GetFileSizeAsync(videoUrl),
                            MimeType = GetMimeType(videoUrl)
                        };
                        assets.Video.Add(assetItem);
                    }

                    // Process audio URLs
                    foreach (var audioUrl in audioUrls)
                    {
                        var fileName = GetFileNameFromCloudinaryUrl(audioUrl);
                        var assetItem = new AssetItem
                        {
                            Id = $"asset-{Guid.NewGuid():N}",
                            Name = fileName,
                            Path = $"assets/audio/{fileName}",
                            Type = "audio",
                            Size = await GetFileSizeAsync(audioUrl),
                            MimeType = GetMimeType(audioUrl)
                        };
                        assets.Audio.Add(assetItem);
                    }
                }
            }

            return assets;
        }

        private List<string> ExtractImageUrlsFromHtml(string htmlContent)
        {
            var urls = new List<string>();
            if (string.IsNullOrEmpty(htmlContent)) return urls;

            // Regex to match img src attributes with Cloudinary URLs
            var imgRegex = new Regex(@"<img[^>]+src=[""']([^""']+)[""'][^>]*>", RegexOptions.IgnoreCase);
            var matches = imgRegex.Matches(htmlContent);

            foreach (Match match in matches)
            {
                if (match.Groups.Count > 1)
                {
                    var url = match.Groups[1].Value;
                    if (IsValidImageUrl(url))
                    {
                        urls.Add(url);
                    }
                }
            }

            return urls.Distinct().ToList();
        }

        private List<string> ExtractVideoUrlsFromHtml(string htmlContent)
        {
            var urls = new List<string>();
            if (string.IsNullOrEmpty(htmlContent)) return urls;

            // Regex to match video src attributes
            var videoRegex = new Regex(@"<video[^>]+src=[""']([^""']+)[""'][^>]*>", RegexOptions.IgnoreCase);
            var sourceRegex = new Regex(@"<source[^>]+src=[""']([^""']+)[""'][^>]*>", RegexOptions.IgnoreCase);

            var matches = videoRegex.Matches(htmlContent);
            foreach (Match match in matches)
            {
                if (match.Groups.Count > 1)
                {
                    var url = match.Groups[1].Value;
                    if (IsValidVideoUrl(url))
                    {
                        urls.Add(url);
                    }
                }
            }

            // Only check source tags that are inside video elements, not audio elements
            var videoSourceRegex = new Regex(@"<video[^>]*>.*?<source[^>]+src=[""']([^""']+)[""'][^>]*>.*?</video>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            var videoSourceMatches = videoSourceRegex.Matches(htmlContent);
            foreach (Match match in videoSourceMatches)
            {
                if (match.Groups.Count > 1)
                {
                    var url = match.Groups[1].Value;
                    if (IsValidVideoUrl(url))
                    {
                        urls.Add(url);
                    }
                }
            }

            return urls.Distinct().ToList();
        }

        private List<string> ExtractAudioUrlsFromHtml(string htmlContent)
        {
            var urls = new List<string>();
            if (string.IsNullOrEmpty(htmlContent)) return urls;

            // Regex to match audio src attributes
            var audioRegex = new Regex(@"<audio[^>]+src=[""']([^""']+)[""'][^>]*>", RegexOptions.IgnoreCase);

            var matches = audioRegex.Matches(htmlContent);
            foreach (Match match in matches)
            {
                if (match.Groups.Count > 1)
                {
                    var url = match.Groups[1].Value;
                    if (IsValidAudioUrl(url))
                    {
                        urls.Add(url);
                    }
                }
            }

            // Check source tags that are inside audio elements
            var audioSourceRegex = new Regex(@"<audio[^>]*>.*?<source[^>]+src=[""']([^""']+)[""'][^>]*>.*?</audio>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            var audioSourceMatches = audioSourceRegex.Matches(htmlContent);
            foreach (Match match in audioSourceMatches)
            {
                if (match.Groups.Count > 1)
                {
                    var url = match.Groups[1].Value;
                    if (IsValidAudioUrl(url))
                    {
                        urls.Add(url);
                    }
                }
            }

            return urls.Distinct().ToList();
        }

        private string GetFileNameFromCloudinaryUrl(string url)
        {
            try
            {
                var uri = new Uri(url);
                var segments = uri.Segments;

                if (segments.Length > 0)
                {
                    var lastSegment = segments[segments.Length - 1];
                    // Remove the leading slash if present
                    if (lastSegment.StartsWith("/"))
                        lastSegment = lastSegment.Substring(1);

                    // URL decode the filename to handle special characters
                    lastSegment = Uri.UnescapeDataString(lastSegment);

                    // If no extension, try to determine from URL
                    if (!Path.HasExtension(lastSegment))
                    {
                        var fileExtension = DetermineExtensionFromUrl(url);
                        lastSegment += fileExtension;
                    }

                    // Clean up filename for file system
                    lastSegment = CleanFileName(lastSegment);

                    return lastSegment;
                }

                // Fallback: generate a name based on URL hash
                var extension = DetermineExtensionFromUrl(url);
                return $"asset_{Math.Abs(url.GetHashCode())}{extension}";
            }
            catch
            {
                // Fallback filename
                var extension = DetermineExtensionFromUrl(url);
                return $"asset_{Math.Abs(url.GetHashCode())}{extension}";
            }
        }

        private string CleanFileName(string fileName)
        {
            // Remove or replace invalid characters
            var invalidChars = Path.GetInvalidFileNameChars();
            foreach (var c in invalidChars)
            {
                fileName = fileName.Replace(c, '_');
            }

            // Also replace some common problematic characters
            fileName = fileName.Replace("%", "_")
                               .Replace(" ", "_")
                               .Replace("#", "_")
                               .Replace("&", "_")
                               .Replace("?", "_");

            return fileName;
        }

        private bool IsValidVideoUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return false;

            // Check file extension first (most reliable)
            if (url.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase) ||
                url.EndsWith(".webm", StringComparison.OrdinalIgnoreCase) ||
                url.EndsWith(".avi", StringComparison.OrdinalIgnoreCase) ||
                url.EndsWith(".mov", StringComparison.OrdinalIgnoreCase) ||
                url.EndsWith(".mkv", StringComparison.OrdinalIgnoreCase) ||
                url.EndsWith(".wmv", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // If it's a Cloudinary URL, check if it's NOT an audio file
            if (url.Contains("cloudinary.com/"))
            {
                return !IsAudioFileExtension(url);
            }

            return false;
        }

        private bool IsValidAudioUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return false;

            // Check file extension first (most reliable)
            if (url.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) ||
                url.EndsWith(".wav", StringComparison.OrdinalIgnoreCase) ||
                url.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase) ||
                url.EndsWith(".m4a", StringComparison.OrdinalIgnoreCase) ||
                url.EndsWith(".aac", StringComparison.OrdinalIgnoreCase) ||
                url.EndsWith(".flac", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // For Cloudinary URLs, we need to be more specific
            if (url.Contains("cloudinary.com/"))
            {
                return IsAudioFileExtension(url);
            }

            return false;
        }

        private bool IsAudioFileExtension(string url)
        {
            return url.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) ||
                   url.EndsWith(".wav", StringComparison.OrdinalIgnoreCase) ||
                   url.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase) ||
                   url.EndsWith(".m4a", StringComparison.OrdinalIgnoreCase) ||
                   url.EndsWith(".aac", StringComparison.OrdinalIgnoreCase) ||
                   url.EndsWith(".flac", StringComparison.OrdinalIgnoreCase);
        }

        private string DetermineExtensionFromUrl(string url)
        {
            // First check if URL already has a valid extension
            var urlExtension = Path.GetExtension(url).ToLower();
            if (!string.IsNullOrEmpty(urlExtension) &&
                (urlExtension == ".mp3" || urlExtension == ".wav" || urlExtension == ".ogg" ||
                 urlExtension == ".mp4" || urlExtension == ".webm" || urlExtension == ".avi" ||
                 urlExtension == ".png" || urlExtension == ".jpg" || urlExtension == ".jpeg" ||
                 urlExtension == ".gif" || urlExtension == ".svg" || urlExtension == ".webp"))
            {
                return urlExtension;
            }

            // Fallback based on Cloudinary resource type
            if (url.Contains("/video/upload/"))
            {
                // Could be video or audio, need to check context or assume based on usage
                if (url.Contains(".mp3") || url.Contains(".wav") || url.Contains(".ogg"))
                    return ".mp3"; // Default audio extension
                return ".mp4"; // Default video extension
            }
            if (url.Contains("/image/upload/")) return ".png";
            if (url.Contains("/raw/upload/")) return ".pdf";

            return ".png"; // Default fallback
        }

        private bool IsValidImageUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return false;

            return url.Contains("cloudinary.com") ||
                   url.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                   url.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                   url.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                   url.EndsWith(".gif", StringComparison.OrdinalIgnoreCase) ||
                   url.EndsWith(".svg", StringComparison.OrdinalIgnoreCase) ||
                   url.EndsWith(".webp", StringComparison.OrdinalIgnoreCase);
        }

        private async Task CopyAssetsToArchiveAsync(ZipArchive archive, LessonExportModel lesson)
        {
            foreach (var section in lesson.Sections)
            {
                foreach (var content in section.Contents)
                {
                    // Extract and copy images from HTML content
                    var imageUrls = ExtractImageUrlsFromHtml(content.ContentBody);
                    foreach (var imageUrl in imageUrls)
                    {
                        try
                        {
                            var fileName = GetFileNameFromCloudinaryUrl(imageUrl);
                            var assetPath = $"assets/images/{fileName}";
                            await CopyFileToArchiveAsync(archive, imageUrl, assetPath);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"Failed to copy image asset {imageUrl} to archive");
                        }
                    }

                    // Extract and copy videos from HTML content
                    var videoUrls = ExtractVideoUrlsFromHtml(content.ContentBody);
                    foreach (var videoUrl in videoUrls)
                    {
                        try
                        {
                            var fileName = GetFileNameFromCloudinaryUrl(videoUrl);
                            var assetPath = $"assets/video/{fileName}";
                            await CopyFileToArchiveAsync(archive, videoUrl, assetPath);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"Failed to copy video asset {videoUrl} to archive");
                        }
                    }

                    // Extract and copy audio from HTML content
                    var audioUrls = ExtractAudioUrlsFromHtml(content.ContentBody);
                    foreach (var audioUrl in audioUrls)
                    {
                        try
                        {
                            var fileName = GetFileNameFromCloudinaryUrl(audioUrl);
                            var assetPath = $"assets/audio/{fileName}";
                            await CopyFileToArchiveAsync(archive, audioUrl, assetPath);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"Failed to copy audio asset {audioUrl} to archive");
                        }
                    }
                }
            }
        }

        // Update the GenerateHtmlContentAsync method to use local asset paths:
        private async Task<string> GenerateHtmlContentAsync(ContentExportModel content, string title)
        {
            var contentBody = content.ContentBody;

            // Replace Cloudinary URLs with local asset paths
            contentBody = await ReplaceUrlsWithLocalPaths(contentBody);

            var template = $@"<!DOCTYPE html>
            <html lang=""en"">
            <head>
                <meta charset=""UTF-8"">
                <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                <title>{title} - Content {content.Id}</title>
                <link rel=""stylesheet"" href=""../config/style.css"">
            </head>
            <body>
                <div class=""content-container"">
                    <h1 class=""content-title"">{title}</h1>
                    <div class=""content-body"">
                        {contentBody}
                    </div>
                </div>
            </body>
            </html>";
            return template;
        }

        private async Task<string> ReplaceUrlsWithLocalPaths(string htmlContent)
        {
            if (string.IsNullOrEmpty(htmlContent)) return htmlContent;

            // Replace image URLs
            var imgRegex = new Regex(@"<img([^>]+)src=[""']([^""']+)[""']([^>]*>)", RegexOptions.IgnoreCase);
            htmlContent = imgRegex.Replace(htmlContent, match =>
            {
                var beforeSrc = match.Groups[1].Value;
                var url = match.Groups[2].Value;
                var afterSrc = match.Groups[3].Value;

                if (IsValidImageUrl(url))
                {
                    var fileName = GetFileNameFromCloudinaryUrl(url);
                    var localPath = $"../assets/images/{fileName}";
                    return $"<img{beforeSrc}src=\"{localPath}\"{afterSrc}";
                }

                return match.Value;
            });

            // Replace video URLs
            var videoRegex = new Regex(@"<video([^>]+)src=[""']([^""']+)[""']([^>]*>)", RegexOptions.IgnoreCase);
            htmlContent = videoRegex.Replace(htmlContent, match =>
            {
                var beforeSrc = match.Groups[1].Value;
                var url = match.Groups[2].Value;
                var afterSrc = match.Groups[3].Value;

                if (IsValidVideoUrl(url))
                {
                    var fileName = GetFileNameFromCloudinaryUrl(url);
                    var localPath = $"../assets/video/{fileName}";
                    return $"<video{beforeSrc}src=\"{localPath}\"{afterSrc}";
                }

                return match.Value;
            });

            // Replace source URLs in video/audio tags
            var sourceRegex = new Regex(@"<source([^>]+)src=[""']([^""']+)[""']([^>]*>)", RegexOptions.IgnoreCase);
            htmlContent = sourceRegex.Replace(htmlContent, match =>
            {
                var beforeSrc = match.Groups[1].Value;
                var url = match.Groups[2].Value;
                var afterSrc = match.Groups[3].Value;

                if (IsValidVideoUrl(url) || IsValidAudioUrl(url))
                {
                    var fileName = GetFileNameFromCloudinaryUrl(url);
                    var folder = IsValidVideoUrl(url) ? "video" : "audio";
                    var localPath = $"../assets/{folder}/{fileName}";
                    return $"<source{beforeSrc}src=\"{localPath}\"{afterSrc}";
                }

                return match.Value;
            });

            return htmlContent;
        }

        private string GetAssetFolder(string fileUrl)
        {
            var extension = Path.GetExtension(fileUrl).ToLower();
            return extension switch
            {
                ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" or ".svg" => "images",
                ".mp3" or ".wav" or ".ogg" or ".m4a" => "audio",
                ".mp4" or ".avi" or ".mov" or ".wmv" or ".flv" => "video",
                ".pdf" or ".doc" or ".docx" or ".ppt" or ".pptx" => "documents",
                ".ttf" or ".otf" or ".woff" or ".woff2" => "fonts",
                _ => "documents"
            };
        }

        private string GetAssetType(string fileUrl)
        {
            var extension = Path.GetExtension(fileUrl).ToLower();
            return extension switch
            {
                ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" or ".svg" => "image",
                ".mp3" or ".wav" or ".ogg" or ".m4a" => "audio",
                ".mp4" or ".avi" or ".mov" or ".wmv" or ".flv" => "video",
                ".ttf" or ".otf" or ".woff" or ".woff2" => "font",
                _ => "document"
            };
        }

        private string GetMimeType(string fileUrl)
        {
            var extension = Path.GetExtension(fileUrl).ToLower();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".svg" => "image/svg+xml",
                ".mp3" => "audio/mpeg",
                ".wav" => "audio/wav",
                ".mp4" => "video/mp4",
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                _ => "application/octet-stream"
            };
        }

        private async Task<long> GetFileSizeAsync(string fileUrl)
        {
            try
            {
                // If it's a local file path
                if (File.Exists(fileUrl))
                {
                    return new FileInfo(fileUrl).Length;
                }

                return 0;
            }
            catch
            {
                return 0;
            }
        }

        private async Task CreateSectionsAsync(ZipArchive archive, LessonExportModel lesson)
        {
            try
            {

                var slideIndex = 1;
                var title = lesson.Title ?? "Lesson";
                foreach (var section in lesson.Sections)
                {
                    // Process contents as HTML slides
                    foreach (var content in section.Contents)
                    {
                        var fileName = $"{slideIndex:000}.html";
                        var contentEntry = archive.CreateEntry($"slides/{fileName}");

                        using var contentStream = contentEntry.Open();
                        using var writer = new StreamWriter(contentStream, Encoding.UTF8);

                        var htmlContent = await GenerateHtmlContentAsync(content, title);
                        await writer.WriteAsync(htmlContent);

                        slideIndex++;
                    }

                    // Process quizzes as JSON files
                    foreach (var quiz in section.Quizzes)
                    {
                        var quizModel = new QuizExportModel
                        {
                            QuizId = quiz.Id,
                            Title = quiz.Title,
                            TotalMarks = quiz.TotalMarks,
                            PassingMarks = quiz.PassingMarks,
                            Duration = quiz.Duration,
                            Questions = quiz.Questions.Select(q => new QuestionModel
                            {
                                QuestionId = q.Id,
                                Content = q.Content,
                                QuestionType = q.QuestionType.ToString(),
                                OrderIndex = q.OrderIndex,
                                Answers = (q.Answers).Select(a => new AnswerModel
                                {
                                    AnswerId = a.Id,
                                    Content = a.Content,
                                    IsCorrect = a.IsCorrect
                                }).ToList()
                            }).ToList()
                        };


                        var quizEntry = archive.CreateEntry($"slides/quiz-{quiz.Id}.json");
                        using var quizStream = quizEntry.Open();
                        var jsonOptions = new JsonSerializerOptions
                        {
                            WriteIndented = true,
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                        };
                        await JsonSerializer.SerializeAsync(quizStream, quizModel, jsonOptions);
                    }
                }

                // Create assets directories with placeholder files
                archive.CreateEntry("assets/images/");
                archive.CreateEntry("assets/audio/");
                archive.CreateEntry("assets/video/");

                // TODO: Copy actual asset files based on the extracted assets from manifest
                await CopyAssetsToArchiveAsync(archive, lesson);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to create sections: {ex.Message}", ex);
            }
        }

        private async Task CopyFileToArchiveAsync(ZipArchive archive, string sourceUrl, string targetPath)
        {
            var entry = archive.CreateEntry(targetPath);
            using var entryStream = entry.Open();

            if (File.Exists(sourceUrl))
            {
                using var fileStream = File.OpenRead(sourceUrl);
                await fileStream.CopyToAsync(entryStream);
            }
            else if (Uri.IsWellFormedUriString(sourceUrl, UriKind.Absolute) &&
                     (sourceUrl.StartsWith("http://") || sourceUrl.StartsWith("https://")))
            {
                using var httpClient = new HttpClient();
                var response = await httpClient.GetAsync(sourceUrl);
                response.EnsureSuccessStatusCode();
                using var remoteStream = await response.Content.ReadAsStreamAsync();
                await remoteStream.CopyToAsync(entryStream);
            }
        }

        private async Task CreateConfigAsync(ZipArchive archive)
        {
            // Get the export.min.css content from your configuration or file system
            var cssContent = await GetExportCssContentAsync();

            var styleEntry = archive.CreateEntry("config/style.css");
            using var styleStream = styleEntry.Open();
            using var writer = new StreamWriter(styleStream, Encoding.UTF8);
            await writer.WriteAsync(cssContent);
        }

        private async Task<string> GetExportCssContentAsync()
        {
            var customCss = @"
                .content-container {
                    max-width: 1200px;
                    margin: 0 auto;
                    padding: 20px;
                    font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
                }
        
                .content-body {
                    line-height: 1.6;
                    color: #333;
                }
        
                .content-body h1, .content-body h2, .content-body h3 {
                    margin-top: 2em;
                    margin-bottom: 1em;
                    color: #2c3e50;
                }
        
                .content-body p {
                    margin-bottom: 1em;
                }
        
                .content-body img {
                    max-width: 100%;
                    height: auto;
                }
            ";

            var cssPath = _configuration["ExportCssPath"] ?? "wwwroot/css/export.min.css";
            string fileCss = string.Empty;

            if (File.Exists(cssPath))
            {
                fileCss = await File.ReadAllTextAsync(cssPath);
            }

            // Always include custom CSS
            return fileCss + customCss;
        }
    }
}

