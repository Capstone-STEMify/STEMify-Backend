using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.StandardGrpcProxy
{
    public class StandardServiceProxy : BaseProxy, IStandardServiceProxy
    {
        private readonly StandardService.StandardServiceClient _standardClient;

        public StandardServiceProxy(
            StandardService.StandardServiceClient StandardClient)
            : base(typeof(StandardServiceProxy))
        {
            _standardClient = StandardClient ?? throw new ArgumentNullException(nameof(StandardClient));
        }

        public async Task<StandardResponse> GetStandardByIdAsync(int StandardId)
        {
            try
            {
                var request = new GetStandardRequest { Id = StandardId };
                var response = await _standardClient.GetStandardAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching Standard with ID {StandardId}: {ex.Message}", ex);
            }
        }

        public async Task<StandardResponse> CreateStandardAsync(CreateStandardRequest request)
        {
            try
            {
                var response = await _standardClient.CreateStandardAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating Standard: {ex.Message}", ex);
            }
        }

        public async Task<StandardResponse> UpdateStandardAsync(UpdateStandardRequest request)
        {
            try
            {
                var response = await _standardClient.UpdateStandardAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating Standard: {ex.Message}", ex);
            }
        }

        public async Task DeleteStandardAsync(int StandardId)
        {
            try
            {
                var request = new DeleteStandardRequest { Id = StandardId };
                await _standardClient.DeleteStandardAsync(request);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting Standard with ID {StandardId}: {ex.Message}", ex);
            }
        }

        public async Task<StandardList> GetAllStandardsAsync()
        {
            try
            {
                var request = new Empty();
                var response = await _standardClient.ListStandardsAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching all Standards: {ex.Message}", ex);
            }
        }

        public async Task<PagedStandardList> GetPagedStandardList(QueryStandardsRequest request)
        {
            try
            {
                var response = await _standardClient.QueryStandardsAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching paged Categories: {ex.Message}", ex);
            }
        }
    }
}