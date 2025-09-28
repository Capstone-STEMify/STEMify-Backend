using Classroom.Domain.Enums;
using Shared.SeedWork;

namespace Classroom.Application.Specifications.Certificates
{
    public class CertificateParams : PagingRequestParam
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
        public CertificateType? Type { get; set; }
    }
}
