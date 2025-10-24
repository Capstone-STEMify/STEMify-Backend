using Microsoft.Extensions.Hosting;
using STEMifyBackend.AppHost.Extensions;

var builder = DistributedApplication.CreateBuilder(args);

// Add hosting integrations for publishing/deployment
builder.AddDockerComposeEnvironment("docker-env");
builder.AddApplicationServices();

builder.Build().Run();
