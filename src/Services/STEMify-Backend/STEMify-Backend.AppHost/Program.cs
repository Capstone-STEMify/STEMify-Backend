using Microsoft.Extensions.Hosting;
using STEMifyBackend.AppHost.Extensions;

var builder = DistributedApplication.CreateBuilder(args);

var enableDockerEnvVariable = Environment.GetEnvironmentVariable("ENABLE_DOCKER_ENV");
var enableDockerCompose = builder.ExecutionContext.IsRunMode && builder.Environment.IsDevelopment();

if (!string.IsNullOrWhiteSpace(enableDockerEnvVariable))
{
    enableDockerCompose = string.Equals(enableDockerEnvVariable, "true", StringComparison.OrdinalIgnoreCase);
}

if (enableDockerCompose)
{
    builder.AddDockerComposeEnvironment("docker-env");
}
builder.AddApplicationServices();

builder.Build().Run();
