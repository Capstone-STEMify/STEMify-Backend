using Microsoft.Extensions.DependencyInjection;

var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL configuration for Azure deployment


var postgres = builder
    .AddPostgres("stemify-postgres")
    .WithEnvironment("POSTGRES_DB", "stemifyidentity")
    .WithPgAdmin()
    .WithExternalHttpEndpoints(); // Temporarily enable for database access

// Create STEMify Identity database
var identityDb = postgres.AddDatabase("stemifyidentity");

// Create STEMify ClassroomService database
// var classroomDb = postgres.AddDatabase("stemifyclassroom");

// // Create STEMify ResourceService database
// var resourceDb = postgres.AddDatabase("stemifyresource");

// Add Identity Service with database reference
var identityService = builder
    .AddProject<Projects.Identity_Web>("identity")
    .WithExternalHttpEndpoints()
    .WithReference(identityDb) // This injects the connection string automatically
    .WaitFor(postgres); // Wait for PostgreSQL to be ready

// Add Identity API Service with database reference
var identityApiService = builder
    .AddProject<Projects.Identity_API>("identity-api")
    .WithReference(identityDb)
    .WithReference(identityService)
    .WithExternalHttpEndpoints()
    .WaitFor(identityDb)
    .WaitFor(identityService);

// // Add Saga Orchestrator with Identity reference
// var sagaOrchestrator = builder
//     .AddProject<Projects.Saga_Orchestrator>("saga-orchestrator")
//     .WithReference(identityService)
//     .WaitFor(identityService);

// // Add Classroom service with database reference
// var classroomService = builder
//     .AddProject<Projects.Classroom_API>("classroom-api")
//     .WithReference(classroomDb)
//     .WithExternalHttpEndpoints()
//     .WaitFor(classroomDb);

// // Add Resource API service with database reference
// var resourceApiService = builder
//     .AddProject<Projects.Resource_API>("resource-api")
//     .WithReference(resourceDb)
//     .WithExternalHttpEndpoints()
//     .WaitFor(resourceDb);

// // Add API Gateway
// var apiGateway = builder
//     .AddProject<Projects.ApiGateway>("apigateway")
//     .WithReference(identityService)
//     .WithReference(identityApiService)
//     .WithReference(classroomService)
//     .WithReference(resourceApiService)
//     .WithExternalHttpEndpoints()
//     .WaitFor(identityService)
//     .WaitFor(identityApiService)
//     .WaitFor(classroomService)
//     .WaitFor(resourceApiService);

builder.Build().Run();
