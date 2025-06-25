using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.ContentGrpcProxy
{
    public class ContentServiceProxy : BaseProxy, IContentServiceProxy
    {
        private readonly ContentService.ContentServiceClient _contentClient;

        public ContentServiceProxy(ContentService.ContentServiceClient contentClient)
            : base(typeof(ContentServiceProxy))
        {
            _contentClient =
                contentClient ?? throw new ArgumentNullException(nameof(contentClient));
        }

        public async Task<ContentResponse> GetContentByIdAsync(int contentId)
        {
            var request = new GetContentRequest { Id = contentId };
            var response = await _contentClient.GetContentAsync(request);

            return response;
        }

        public async Task<ContentResponse> CreateContentAsync(CreateContentRequest request)
        {
            var response = await _contentClient.CreateContentAsync(request);

            return response;
        }

        public async Task<ContentResponse> UpdateContentAsync(UpdateContentRequest request)
        {
            var response = await _contentClient.UpdateContentAsync(request);

            return response;
        }

        public async Task DeleteContentAsync(int contentId)
        {
            var request = new DeleteContentRequest { Id = contentId };

            await _contentClient.DeleteContentAsync(request);
        }

        public async Task<ContentList> GetAllContentsAsync()
        {
            var request = new Empty();
            var response = await _contentClient.ListContentsAsync(request);

            return response;
        }

        public async Task<PagedContentList> GetPagedContentList(QueryContentsRequest request)
        {
            var response = await _contentClient.QueryContentsAsync(request);

            return response;
        }
    }
}
