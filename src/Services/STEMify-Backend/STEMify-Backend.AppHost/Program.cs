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

//builder.AddProject<Projects.Identity_API>("identity-api");

//var apiService = builder.AddProject<Projects.STEMify_Backend_ApiService>("apiservice");

//builder.AddProject<Projects.STEMify_Backend_Web>("webfrontend")
//    .WithExternalHttpEndpoints()
//    .WithReference(apiService)
//    .WaitFor(apiService);

// 🎯 SOLUTION: Reference external PostgreSQL container for both Aspire and standalone modes
// This ensures both modes use the same PostgreSQL container (stemify-postgres on port 56425)
var identityDb = builder.AddConnectionString("STEMifyIdentity",
	"Host=localhost;Port=56425;Database=STEMifyIdentity;Username=postgres;Password=admin");

// Add Identity Service with database reference  
var identityService = builder.AddProject<Projects.Identity_Web>("identity")
	.WithExternalHttpEndpoints();

// Add Saga Orchestrator with Identity reference
//builder.AddProject<Projects.Saga_Orchestrator>("saga-orchestrator")
//	.WithReference(identityService)
//	.WaitFor(identityService);

//var apiService = builder.AddProject<Projects.STEMify_Backend_ApiService>("apiservice");

//builder.AddProject<Projects.STEMify_Backend_Web>("webfrontend")
//    .WithExternalHttpEndpoints()
//    .WithReference(apiService)
//    .WaitFor(apiService);

builder.Build().Run();
