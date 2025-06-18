var builder = DistributedApplication.CreateBuilder(args);

// Create PostgreSQL container for STEMify Identity database
var postgres = builder
    .AddPostgres("stemify-postgres")
    .WithDataVolume() // Persist data between container restarts
    .WithPgAdmin(); // Optional: Add pgAdmin for database management

// Create STEMify Identity database
// Note: Use lowercase for PostgreSQL database name to avoid issues
var identityDb = postgres.AddDatabase("stemifyidentity");

// Create STEMify ClassroomService database
var classroomDb = postgres.AddDatabase("stemifyclassroom");

// Create STEMify ResourceService database
var resourceDb = postgres.AddDatabase("stemifyresource");

// Add Identity Service with database reference
var identityService = builder
    .AddProject<Projects.Identity_Web>("identity")
    .WithReference(identityDb) // This injects the connection string automatically
    .WithExternalHttpEndpoints()
    .WaitFor(identityDb);

// Add Identity API Service with database reference
var identityApiService = builder
    .AddProject<Projects.Identity_API>("identity-api")
    .WithReference(identityDb)
    .WithReference(identityService)
    .WithExternalHttpEndpoints()
    .WaitFor(identityDb)
    .WaitFor(identityService);

// Add Saga Orchestrator with Identity reference
var sagaOrchestrator = builder
    .AddProject<Projects.Saga_Orchestrator>("saga-orchestrator")
    .WithReference(identityService)
    .WaitFor(identityService);

// Future services can reference both identity and database
//var apiService = builder.AddProject<Projects.STEMify_Backend_ApiService>("apiservice")
//    .WithReference(identityService)
//    .WithReference(identityDb)  // If API needs direct DB access
//    .WaitFor(identityService);

//builder.AddProject<Projects.STEMify_Backend_Web>("webfrontend")
//    .WithExternalHttpEndpoints()
//    .WithReference(apiService)
//    .WaitFor(apiService);

// Add Classroom service with database reference
var classroomService = builder
    .AddProject<Projects.Classroom_API>("classroom-api")
    .WithReference(classroomDb)
    .WithExternalHttpEndpoints()
    .WaitFor(classroomDb);

builder.AddProject<Projects.Resource_API>("resource-api");

//var apiService = builder.AddProject<Projects.STEMify_Backend_ApiService>("apiservice");

//builder.AddProject<Projects.STEMify_Backend_Web>("webfrontend")
//    .WithExternalHttpEndpoints()
//    .WithReference(apiService)
//    .WaitFor(apiService);

builder.AddProject<Projects.ApiGateway>("apigateway");

//var apiService = builder.AddProject<Projects.STEMify_Backend_ApiService>("apiservice");

//builder.AddProject<Projects.STEMify_Backend_Web>("webfrontend")
//    .WithExternalHttpEndpoints()
//    .WithReference(apiService)
//    .WaitFor(apiService);

builder.Build().Run();
