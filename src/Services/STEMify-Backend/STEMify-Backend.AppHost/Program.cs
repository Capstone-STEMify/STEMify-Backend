var builder = DistributedApplication.CreateBuilder(args);

//var apiService = builder.AddProject<Projects.STEMify_Backend_ApiService>("apiservice");

//builder.AddProject<Projects.STEMify_Backend_Web>("webfrontend")
//    .WithExternalHttpEndpoints()
//    .WithReference(apiService)
//    .WaitFor(apiService);

builder.AddProject<Projects.Saga_Orchestrator>("saga-orchestrator");

//var apiService = builder.AddProject<Projects.STEMify_Backend_ApiService>("apiservice");

//builder.AddProject<Projects.STEMify_Backend_Web>("webfrontend")
//    .WithExternalHttpEndpoints()
//    .WithReference(apiService)
//    .WaitFor(apiService);

builder.AddProject<Projects.Resource_API>("resource-api");

//var apiService = builder.AddProject<Projects.STEMify_Backend_ApiService>("apiservice");

//builder.AddProject<Projects.STEMify_Backend_Web>("webfrontend")
//    .WithExternalHttpEndpoints()
//    .WithReference(apiService)
//    .WaitFor(apiService);

builder.Build().Run();
