using Common.Logging.Extensions;
using FluentValidation;
using Identity.API.Middleware;
using Identity.API.Services;
using Identity.Application.Extensions;
using Identity.Infrastructure;
using Infrastructure.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog as early as possible
builder.AddCustomSerilog();

// Add service defaults (includes Aspire integration)
builder.AddServiceDefaults();

// Configure Kestrel for dual protocol support (HTTP/1.1 and HTTP/2)
// Only apply this configuration in production/Azure environments
if (!builder.Environment.IsDevelopment())
{
    builder.WebHost.ConfigureKestrel(options =>
    {
        var port = builder.Configuration.GetValue("PORT", 8080);

        // Configure endpoint to support both HTTP/1.1 and HTTP/2
        options.ListenAnyIP(
            port,
            listenOptions =>
            {
                listenOptions.Protocols = HttpProtocols.Http1AndHttp2;

                // Enable HTTP/2 without TLS for Azure Container Apps
                // This is required for gRPC in Azure Container Apps environment
                listenOptions.UseConnectionLogging();
            }
        );

        // Additional configuration for production environment
        // Configure limits for production
        options.Limits.MaxConcurrentConnections = 1000;
        options.Limits.MaxConcurrentUpgradedConnections = 100;
        options.Limits.MaxRequestBodySize = 30_000_000; // 30MB
        options.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(30);
    });
}

// Add services to the container
builder.Services.AddControllers();

// Add FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Add OpenAPI/Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc(
        "v1",
        new()
        {
            Title = "STEMify Identity API",
            Version = "v1",
            Description = "APIs for Teacher and Student management",
        }
    );

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition(
        "Bearer",
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Description = "JWT Authorization header using the Bearer scheme",
            Name = "Authorization",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
        }
    );

    c.AddSecurityRequirement(
        new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer",
                    },
                },
                Array.Empty<string>()
            },
        }
    );
});

// Add Application layer
builder.Services.AddApplicationServices();

// Add Infrastructure layer
builder.Services.AddInfrastructureServices(builder.Configuration);

// Add JWT Authentication
builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["OpenIddict:Authority"]; // URL của Identity.Web
        options.Audience = "stemify-api"; // Match với scope trong OpenIddict
        options.RequireHttpsMetadata = false; // Set true trong production

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = false, // Tạm thời disable để test
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.FromMinutes(5),
            NameClaimType = "name",
            RoleClaimType = "role",
        };

        // Add events for debugging
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                Console.WriteLine($"Token validated for: {context.Principal?.Identity?.Name}");
                return Task.CompletedTask;
            },
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Teacher", policy => policy.RequireClaim("role", "Teacher"));
    options.AddPolicy("Student", policy => policy.RequireClaim("role", "Student"));
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(@"/app/keys"))
    .SetApplicationName("Stemify.Identity");

builder
    .Services.AddGrpc(options =>
    {
        options.Interceptors.Add<GrpcExceptionInterceptor>();
    })
    .AddJsonTranscoding();

var app = builder.Build();

// Map default endpoints (Aspire)
app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "STEMify Identity API v1");
    c.RoutePrefix = string.Empty; // Swagger at root
});

app.MapGrpcService<UserGrpcService>();
app.MapGrpcService<JobRoleGrpcService>();
app.MapGrpcService<ContactGrpcService>();
app.MapGrpcService<BulkProvisioningGrpcService>();
app.MapGrpcService<InvitationGrpcService>();

app.UseHttpsRedirection();

// Add global exception handling middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
