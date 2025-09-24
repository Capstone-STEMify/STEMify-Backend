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
                    FileName = c.FileName,
                    FileUrl = c.FileUrl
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

            // This is a simplified version - you'd need to implement actual asset extraction
            // based on your content and file storage system

            foreach (var section in lesson.Sections)
            {
                foreach (var content in section.Contents)
                {
                    if (!string.IsNullOrEmpty(content.FileUrl))
                    {
                        var assetItem = new AssetItem
                        {
                            Id = $"asset-{Guid.NewGuid():N}",
                            Name = content.FileName ?? Path.GetFileName(content.FileUrl),
                            Path = $"assets/{GetAssetFolder(content.FileUrl)}/{content.FileName ?? Path.GetFileName(content.FileUrl)}",
                            Type = GetAssetType(content.FileUrl),
                            Size = await GetFileSizeAsync(content.FileUrl),
                            MimeType = GetMimeType(content.FileUrl)
                        };

                        switch (assetItem.Type)
                        {
                            case "image":
                                assets.Images.Add(assetItem);
                                break;
                            case "audio":
                                assets.Audio.Add(assetItem);
                                break;
                            case "video":
                                assets.Video.Add(assetItem);
                                break;
                            case "document":
                                assets.Documents.Add(assetItem);
                                break;
                        }
                    }
                }
            }

            return assets;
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

        private async Task CopyAssetsToArchiveAsync(ZipArchive archive, LessonExportModel lesson)
        {
            // This method should copy actual asset files to the archive
            // Implementation depends on your file storage system

            foreach (var section in lesson.Sections)
            {
                foreach (var content in section.Contents)
                {
                    if (!string.IsNullOrEmpty(content.FileUrl))
                    {
                        try
                        {
                            var fileName = content.FileName ?? Path.GetFileName(content.FileUrl);
                            if (string.IsNullOrWhiteSpace(Path.GetExtension(fileName)))
                            {
                                var urlExtension = Path.GetExtension(content.FileUrl);
                                if (!string.IsNullOrWhiteSpace(urlExtension))
                                {
                                    fileName += urlExtension;
                                }
                            }
                            var assetFolder = GetAssetFolder(content.FileUrl);
                            var assetPath = $"assets/{assetFolder}/{fileName}";

                            // Copy file to archive (you'll need to implement based on your storage)
                            await CopyFileToArchiveAsync(archive, content.FileUrl, assetPath);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"Failed to copy asset {content.FileUrl} to archive");
                        }
                    }
                }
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

        private async Task<string> GenerateHtmlContentAsync(ContentExportModel content, string title)
        {
            var template = $@"<!DOCTYPE html>
                <html lang=""en"">
                <head>
                    <meta charset=""UTF-8"">
                    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                    <title>{title} - Content {content.Id}</title>
                    <link rel=""stylesheet"" href=""../../config/style.css"">
                </head>
                <body>
                    <div class=""content-container"">
                        <h1 class=""content-title"">{title}</h1>
                        <div class=""content-body"">
                            {content.ContentBody}
                        </div>
                    </div>
                    <script>
                        // Add any interactive features here
                        document.addEventListener('DOMContentLoaded', function() {{
                            console.log('Content {content.Id} loaded');
                        }});
                    </script>
                </body>
                </html>";
            return template;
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
            // This should read your actual export.min.css file
            var cssPath = _configuration["ExportCssPath"] ?? "wwwroot/css/export.min.css";

            if (File.Exists(cssPath))
            {
                return await File.ReadAllTextAsync(cssPath);
            }

            // Fallback CSS if file not found
            return @"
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
        }
    }
}

