namespace Saga.Orchestrator.Infrastructure.Options;

public class ServiceEndpointsOptions
{
    public ServiceEndpoint Order { get; set; } = new();
    public ServiceEndpoint Product { get; set; } = new();
    public ServiceEndpoint Payment { get; set; } = new();
    public ServiceEndpoint Cart { get; set; } = new();
}

public class ServiceEndpoint
{
    public string BaseUrl { get; set; } = string.Empty;
}


