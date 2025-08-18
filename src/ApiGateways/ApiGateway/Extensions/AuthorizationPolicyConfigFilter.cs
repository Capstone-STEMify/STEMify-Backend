using Yarp.ReverseProxy.Configuration;

namespace ApiGateway.Extensions
{
    public class AuthorizationPolicyConfigFilter : IProxyConfigFilter
    {
        public ValueTask<ClusterConfig> ConfigureClusterAsync(
            ClusterConfig cluster,
            CancellationToken cancel
        )
        {
            // You can modify cluster-level config here if needed
            return new ValueTask<ClusterConfig>(cluster);
        }

        public ValueTask<RouteConfig> ConfigureRouteAsync(
            RouteConfig route,
            ClusterConfig cluster,
            CancellationToken cancel
        )
        {
            if (
                route.Metadata != null
                && route.Metadata.TryGetValue("AuthorizationPolicy", out var policyName)
                && !string.IsNullOrEmpty(policyName)
            )
            {
                route = route with { AuthorizationPolicy = policyName };
            }
            return new ValueTask<RouteConfig>(route);
        }
    }
}
