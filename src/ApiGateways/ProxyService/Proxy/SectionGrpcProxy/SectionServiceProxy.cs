using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.SectionGrpcProxy
{
    public class SectionServiceProxy : BaseProxy, ISectionServiceProxy
    {
        private readonly SectionService.SectionServiceClient _sectionClient;

        public SectionServiceProxy(SectionService.SectionServiceClient sectionClient)
            : base(typeof(SectionServiceProxy))
        {
            _sectionClient =
                sectionClient ?? throw new ArgumentNullException(nameof(sectionClient));
        }

        public async Task<SectionResponse> GetSectionByIdAsync(int sectionId)
        {
            var request = new GetSectionRequest { Id = sectionId };
            var response = await _sectionClient.GetSectionAsync(request);

            return response;
        }

        public async Task<SectionResponse> CreateSectionAsync(CreateSectionRequest request)
        {
            var response = await _sectionClient.CreateSectionAsync(request);

            return response;
        }

        public async Task<SectionResponse> UpdateSectionAsync(UpdateSectionRequest request)
        {
            var response = await _sectionClient.UpdateSectionAsync(request);

            return response;
        }

        public async Task DeleteSectionAsync(int sectionId)
        {
            var request = new DeleteSectionRequest { Id = sectionId };

            await _sectionClient.DeleteSectionAsync(request);
        }

        public async Task<SectionList> GetAllSectionsAsync()
        {
            var request = new Empty();
            var response = await _sectionClient.ListSectionsAsync(request);

            return response;
        }

        public async Task<PagedSectionList> GetPagedSectionList(QuerySectionsRequest request)
        {
            var response = await _sectionClient.QuerySectionsAsync(request);

            return response;
        }

        public async Task UpdateSectionsOrderAsync(UpdateSectionsOrderRequest request)
        {
            await _sectionClient.UpdateSectionsOrderAsync(request);
        }
    }
}
