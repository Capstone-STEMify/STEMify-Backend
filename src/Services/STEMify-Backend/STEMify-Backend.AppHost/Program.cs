using Microsoft.Extensions.DependencyInjection;

var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL configuration for Azure deployment
var postgres = builder.AddPostgres("stemify-postgres")
    .WithEnvironment("POSTGRES_DB", "stemifyidentity");

if (builder.Environment.EnvironmentName.Equals("Production", StringComparison.OrdinalIgnoreCase))
{
    postgres.WithEnvironment("POSTGRES_PASSWORD", "STEMify_Azure_DB_2024!");
    //    .WithEnvironment("POSTGRES_HOST_AUTH_METHOD", "md5")
    //    .WithEnvironment("POSTGRES_INITDB_ARGS", "--auth-host=md5 --auth-local=md5");
}


// Create STEMify Identity database
var identityDb = postgres.AddDatabase("stemifyidentity");

// Create STEMify ClassroomService database
var classroomDb = postgres.AddDatabase("stemifyclassroom");

var resourceDb = postgres.AddDatabase("stemifyresource");

// Add Identity Service with database reference
var identityService = builder
    .AddProject<Projects.Identity_Web>("identity")
    .WithExternalHttpEndpoints()
    .WithReference(identityDb)
    .WaitFor(identityDb);

// Add Identity API Service with database reference
var identityApiService = builder.AddProject<Projects.Identity_API>("identity-api")
    .WithExternalHttpEndpoints()
    .WithReference(identityDb)
    .WithReference(identityService)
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
     .WaitFor(classroomDb);


var resourceApiService = builder
    .AddProject<Projects.Resource_API>("resource-api")
    .WithExternalHttpEndpoints()
    .WithReference(resourceDb)
    .WaitFor(resourceDb);

// Add API Gateway
var apiGateway = builder
   .AddProject<Projects.ApiGateway>("apigateway")
   .WithExternalHttpEndpoints()
   .WithReference(identityService)
   //    .WithReference(identityApiService)
   .WithReference(classroomService)
   .WithReference(resourceApiService)

   .WaitFor(identityService)
   .WaitFor(identityApiService)
   .WaitFor(resourceApiService)
   .WaitFor(classroomService);

builder.Build().Run();
