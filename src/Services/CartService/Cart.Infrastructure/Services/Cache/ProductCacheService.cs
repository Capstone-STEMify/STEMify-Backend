//using Caching.Cache;
//using Cart.Application.Common.Interfaces.Cache;
//using Cart.Application.Common.Interfaces.Grpc;
//using Microsoft.Extensions.Logging;

//namespace Cart.Infrastructure.Services.Cache
//{
//    public class ProductCacheService : IProductCacheService
//    {
//        private readonly ICacheRedis _cache;
//        private readonly IGrpcProductClient _grpcProductClient;
//        private readonly ILogger<ProductCacheService> _logger;
//        private readonly TimeSpan _defaultTtl = TimeSpan.FromDays(1);

//        public ProductCacheService(
//            ICacheRedis cache,
//            IGrpcProductClient grpcProductClient,
//            ILogger<ProductCacheService> logger
//        )
//        {
//            _grpcProductClient = grpcProductClient;
//            _cache = cache;
//            _logger = logger;
//        }

//        public async Task<ProductDetail> GetByIdAsync(int id, CancellationToken cancellationToken)
//        {
//            var key = $"{CacheKeys.Key_Product_By_Id}{id}";
//            _logger.LogInformation("Retrieving Product with id {ProductId} from cache", id);

//            // Check cache
//            var cached = await _cache.GetAsync<ProductDetail>(key);
//            if (cached != null)
//            {
//                _logger.LogInformation("Product {ProductId} found in cache", id);
//                return cached;
//            }

//            _logger.LogInformation("Product {ProductId} not found in cache ==> calling gRPC", id);

//            // Call gRPC
//            var Product = await _grpcProductClient.GetProductByIdAsync(id);
//            if (Product == null)
//            {
//                _logger.LogWarning("Product {ProductId} not found via gRPC", id);
//                throw new InvalidOperationException($"Product {id} not found from gRPC");
//            }

//            // Cache result
//            await _cache.SetAsync(key, Product, _defaultTtl);
//            _logger.LogInformation("Product {ProductId} cached successfully", id);

//            return Product;
//        }
//    }
//}
