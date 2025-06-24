using Microsoft.Extensions.DependencyInjection;

var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL configuration for Azure deployment - avoid parameter-based password to prevent survey.Password crash
var postgres = builder.AddPostgres("stemify-postgres");

// Create STEMify Identity database
var identityDb = postgres.AddDatabase("stemifyidentity");

// Create STEMify ClassroomService database  
var classroomDb = postgres.AddDatabase("stemifyclassroom");

var resourceDb = postgres.AddDatabase("stemifyresource");

var notificationDb = postgres.AddDatabase("stemifynotification");

// Add pgAdmin for database administration (Production)
var pgAdmin = builder
    .AddContainer("pgadmin", "dpage/pgadmin4")
    .WithHttpEndpoint(targetPort: 5050, name: "http")
    .WithExternalHttpEndpoints()
    .WithEnvironment("PGADMIN_DEFAULT_EMAIL", "admin@stemify.com")
    .WithEnvironment("PGADMIN_DEFAULT_PASSWORD", Environment.GetEnvironmentVariable("PGADMIN_PASSWORD") ?? "admin")
    .WithEnvironment("PGADMIN_CONFIG_SERVER_MODE", "False")
    .WithEnvironment("PGADMIN_CONFIG_MASTER_PASSWORD_REQUIRED", "False")
    .WithEnvironment("PGADMIN_LISTEN_PORT", "5050")
    .WaitFor(postgres);

// Add Identity Service with database reference and explicit postgres dependency
var identityService = builder
    .AddProject<Projects.Identity_Web>("identity")
    .WithExternalHttpEndpoints()
    .WithReference(identityDb)
    .WaitFor(postgres)  // Wait for PostgreSQL container first
    .WaitFor(identityDb);

// Add Identity API Service with database reference
var identityApiService = builder.AddProject<Projects.Identity_API>("identity-api")
    .WithExternalHttpEndpoints()
    .WithReference(identityDb)
    .WithReference(identityService)
    .WaitFor(postgres)
    .WaitFor(identityDb)
    .WaitFor(identityService);

// Add Saga Orchestrator with Identity reference
builder
    .AddProject<Projects.Saga_Orchestrator>("saga-orchestrator")
    .WithReference(identityService)
    .WaitFor(identityService);


var classroomService = builder
     .AddProject<Projects.Classroom_API>("classroom-api")
     .WithExternalHttpEndpoints()
     .WithReference(classroomDb)
     .WaitFor(postgres)
     .WaitFor(classroomDb);


var resourceApiService = builder
    .AddProject<Projects.Resource_API>("resource-api")
    .WithExternalHttpEndpoints()
    .WithReference(resourceDb)
    .WaitFor(postgres)
    .WaitFor(resourceDb);

var notificationApiService = builder
    .AddProject<Projects.Resource_API>("notification-api")
    .WithExternalHttpEndpoints()
    .WithReference(notificationDb)
    .WaitFor(postgres)
    .WaitFor(notificationDb);

// Add API Gateway
var apiGateway = builder
   .AddProject<Projects.ApiGateway>("apigateway")
   .WithExternalHttpEndpoints()
   .WithReference(identityService)
   //    .WithReference(identityApiService)
   .WithReference(classroomService)
   .WithReference(resourceApiService)
   .WithReference(notificationApiService)
   .WaitFor(identityService)
   .WaitFor(identityApiService)
   .WaitFor(resourceApiService)
   .WaitFor(classroomService)
   .WaitFor(notificationApiService);

builder.Build().Run();
