using Contracts.Abstractions.Services;
using IronPdf.Rendering;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Abstractions.Services.IronPdf
{
    public class PdfService : IPdfService
    {
        public PdfService(IConfiguration configuration)
        {
            License.LicenseKey = configuration["IronPdf:LicenseKey"];

            // Configure IronPdf for Linux/Azure
            Installation.LinuxAndDockerDependenciesAutoConfig = true;
        }

        public async Task<byte[]> GeneratePdfAsync(string htmlContent)
        {
            // Configure PDF renderer
            var renderer = new ChromePdfRenderer
            {
                RenderingOptions = new ChromePdfRenderOptions
                {
                    PaperSize = PdfPaperSize.A4,
                    MarginTop = 0,
                    MarginBottom = 0,
                    MarginLeft = 0,
                    MarginRight = 0,
                    PrintHtmlBackgrounds = true,
                    EnableJavaScript = false,
                    Timeout = 60
                }
            };

            // Generate PDF
            var pdf = renderer.RenderHtmlAsPdf(htmlContent);
            return pdf.BinaryData;
        }
    }
}
