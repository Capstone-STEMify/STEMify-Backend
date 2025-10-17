    using Emulator.API.Services;
    using Emulator.Service.Extensions;
    using Microsoft.AspNetCore.Server.Kestrel.Core;

    var builder = WebApplication.CreateBuilder(args);

    // Configure Kestrel for HTTP/2 (gRPC)
    builder.WebHost.ConfigureKestrel(options =>
    {
        options.ListenAnyIP(8080, listenOptions =>
        {
            listenOptions.Protocols = HttpProtocols.Http2;
        });
    });

    // Add Service layer services
    builder.Services.AddServiceServices(builder.Configuration);

    // Add gRPC services
    builder.Services.AddGrpc(options =>
    {
        options.EnableDetailedErrors = builder.Environment.IsDevelopment();
        options.MaxReceiveMessageSize = 4 * 1024 * 1024; // 4MB
        options.MaxSendMessageSize = 4 * 1024 * 1024; // 4MB
    }).AddJsonTranscoding();

    // Add gRPC reflection for development
    if (builder.Environment.IsDevelopment())
    {
        builder.Services.AddGrpcReflection();
    }

    // Add Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "Emulator Service API",
            Version = "v1",
            Description = "gRPC service for managing 3D assembly emulations"
        });
    });

    // Add health checks
    builder.Services.AddHealthChecks();

    var app = builder.Build();

    // Configure middleware
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Emulator Service v1");
        });

        app.MapGrpcReflectionService();
    }

    // Map gRPC services
    app.MapGrpcService<EmulatorGrpcService>();
    app.MapGrpcService<TemplateGrpcService>(); 

    // Health check endpoints
    app.MapHealthChecks("/health");
    app.MapGet("/", () => new
    {
        Service = "Emulator API",
        Status = "Running",
        Protocols = new[] { "HTTP/1.1", "HTTP/2 (gRPC)" },
        Environment = app.Environment.EnvironmentName,
        Endpoints = new
        {
            Health = "/health",
            Swagger = "/swagger",
            GrpcReflection = app.Environment.IsDevelopment() ? "/grpc.reflection.v1alpha.ServerReflection" : null
        }
    });

    app.Run();
