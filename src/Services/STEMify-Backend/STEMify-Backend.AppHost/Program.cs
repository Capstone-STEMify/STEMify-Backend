using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("stemify-postgres");

var identityDb = postgres.AddDatabase("stemifyidentity");

var classroomDb = postgres.AddDatabase("stemifyclassroom");

var resourceDb = postgres.AddDatabase("stemifyresource");

// var notificationDb = postgres.AddDatabase("stemifynotification");

// // Add pgAdmin for database administration (Production)
// var pgAdmin = builder
//     .AddContainer("pgadmin", "dpage/pgadmin4")
//     .WithHttpEndpoint(targetPort: 5050, name: "http")
//     .WithExternalHttpEndpoints()
//     .WithEnvironment("PGADMIN_DEFAULT_EMAIL", "admin@stemify.com")
//     .WithEnvironment("PGADMIN_DEFAULT_PASSWORD", Environment.GetEnvironmentVariable("PGADMIN_PASSWORD") ?? "admin")
//     .WithEnvironment("PGADMIN_CONFIG_SERVER_MODE", "False")
//     .WithEnvironment("PGADMIN_CONFIG_MASTER_PASSWORD_REQUIRED", "False")
//     .WithEnvironment("PGADMIN_LISTEN_PORT", "5050")
//     .WaitFor(postgres);

// Add Identity Service with database reference and explicit postgres dependency
// Add RabbitMQ for messaging
//var username = builder.AddParameter("username", secret: true);
//var password = builder.AddParameter("password", secret: true);
//var rabbitmq = builder.AddRabbitMQ("messaging").WithManagementPlugin();

var pgAdmin = builder.Environment.IsProduction()
    ? builder
        .AddContainer("pgadmin", "dpage/pgadmin4")
        .WithHttpEndpoint(targetPort: 5050, name: "http")
        .WithExternalHttpEndpoints()
        .WithEnvironment("PGADMIN_DEFAULT_EMAIL", "admin@stemify.com")
        .WithEnvironment("PGADMIN_DEFAULT_PASSWORD", Environment.GetEnvironmentVariable("PGADMIN_PASSWORD") ?? "admin")
        .WithEnvironment("PGADMIN_CONFIG_SERVER_MODE", "False")
        .WithEnvironment("PGADMIN_CONFIG_MASTER_PASSWORD_REQUIRED", "False")
        .WithEnvironment("PGADMIN_LISTEN_PORT", "5050")
        .WaitFor(postgres)
    : postgres.WithPgAdmin();

var identityService = builder
    .AddProject<Projects.Identity_Web>("identity")
    .WithExternalHttpEndpoints()
    .WithReference(identityDb)
    .WaitFor(postgres)  // Wait for PostgreSQL container first
    .WaitFor(identityDb);


var identityApiService = builder.AddProject<Projects.Identity_API>("identity-api")
    .WithExternalHttpEndpoints()
    .WithReference(identityDb)
    .WithReference(identityService)
    .WaitFor(postgres)
    .WaitFor(identityDb)
    .WaitFor(identityService);


builder
    .AddProject<Projects.Saga_Orchestrator>("saga-orchestrator")
    .WithReference(identityService)
    .WaitFor(identityService);


var classroomService = builder
     .AddProject<Projects.Classroom_API>("classroom-api")
     .WithExternalHttpEndpoints()
     .WithReference(classroomDb)
     //.WithReference(rabbitmq)
     .WaitFor(postgres)
     .WaitFor(classroomDb);


var resourceApiService = builder
    .AddProject<Projects.Resource_API>("resource-api")
    .WithExternalHttpEndpoints()
    .WithReference(resourceDb)
    .WaitFor(postgres)
    .WaitFor(resourceDb);

// var notificationApiService = builder
//     .AddProject<Projects.Resource_API>("notification-api")
//     .WithExternalHttpEndpoints()
//     .WithReference(notificationDb)
//     .WaitFor(postgres)
//     .WaitFor(notificationDb);

var apiGateway = builder
   .AddProject<Projects.ApiGateway>("apigateway")
   .WithExternalHttpEndpoints()
   .WithReference(identityService)
   //    .WithReference(identityApiService)
   .WithReference(classroomService)
   .WithReference(resourceApiService)
   //.WithReference(notificationApiService)
   .WaitFor(identityService)
   .WaitFor(identityApiService)
   .WaitFor(resourceApiService)
   .WaitFor(classroomService)
   //.WaitFor(notificationApiService)
   ;

builder.Build().Run();
