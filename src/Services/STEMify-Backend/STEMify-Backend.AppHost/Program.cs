using Microsoft.Extensions.Hosting;
using STEMifyBackend.AppHost.Extensions;

var builder = DistributedApplication.CreateBuilder(args);

// Add hosting integrations for publishing/deployment (only for local dev)
if (builder.Environment.IsDevelopment())
{
    builder.AddDockerComposeEnvironment("docker-env");
}
builder.AddApplicationServices();

builder.Build().Run();
