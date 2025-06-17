using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.StandardGrpcProxy
{
    public class StandardServiceProxy : BaseProxy, IStandardServiceProxy
    {
        private readonly StandardService.StandardServiceClient _standardClient;

        public StandardServiceProxy(StandardService.StandardServiceClient standardClient)
            : base(typeof(StandardServiceProxy))
        {
            _standardClient =
                standardClient ?? throw new ArgumentNullException(nameof(standardClient));
        }

        public async Task<StandardResponse> GetStandardByIdAsync(int standardId)
        {
            var request = new GetStandardRequest { Id = standardId };
            var response = await _standardClient.GetStandardAsync(request);

            return response;
        }

        public async Task<StandardResponse> CreateStandardAsync(CreateStandardRequest request)
        {
            var response = await _standardClient.CreateStandardAsync(request);

            return response;
        }

        public async Task<StandardResponse> UpdateStandardAsync(UpdateStandardRequest request)
        {
            var response = await _standardClient.UpdateStandardAsync(request);

            return response;
        }

        public async Task DeleteStandardAsync(int standardId)
        {
            var request = new DeleteStandardRequest { Id = standardId };

            await _standardClient.DeleteStandardAsync(request);
        }

        public async Task<StandardList> GetAllStandardsAsync()
        {
            var request = new Empty();
            var response = await _standardClient.ListStandardsAsync(request);

            return response;
        }

        public async Task<PagedStandardList> GetPagedStandardList(QueryStandardsRequest request)
        {
            var response = await _standardClient.QueryStandardsAsync(request);

            return response;
        }
    }
}
