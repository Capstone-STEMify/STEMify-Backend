# 🚀 STEMify Backend - Comprehensive STEM Education Platform

[![Dynamic CI for Services](https://github.com/Capstone-STEMify/STEMify-Backend/actions/workflows/ci-script.yml/badge.svg)](https://github.com/Capstone-STEMify/STEMify-Backend/actions/workflows/ci-script.yml)
[![Azure Deployment](https://github.com/Capstone-STEMify/STEMify-Backend/actions/workflows/azure-pro.yml/badge.svg)](https://github.com/Capstone-STEMify/STEMify-Backend/actions/workflows/azure-pro.yml)
![MIT License](https://img.shields.io/badge/License-MIT-yellow.svg)

![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-5C2D91?style=for-the-badge&logo=dot-net&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-316192?style=for-the-badge&logo=postgresql&logoColor=white)
![Redis](https://img.shields.io/badge/Redis-DC382D?style=for-the-badge&logo=redis&logoColor=white)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ-FF6600?style=for-the-badge&logo=rabbitmq&logoColor=white)
![gRPC](https://img.shields.io/badge/gRPC-00ADD8?style=for-the-badge&logo=grpc&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![Azure](https://img.shields.io/badge/Azure-0078D4?style=for-the-badge&logo=microsoft-azure&logoColor=white)

> **A comprehensive, enterprise-grade STEM education platform backend built with .NET 8 microservices architecture, featuring advanced communication patterns, robust deployment strategies, and cutting-edge cloud-native technologies.**

## 🎯 Project Overview

STEMify is a revolutionary educational platform designed to transform STEM (Science, Technology, Engineering, and Mathematics) learning experiences. This backend provides a robust, scalable microservices architecture that powers interactive classrooms, comprehensive user management, educational content delivery, and real-time collaboration tools.

### 🌟 Key Features
- **Multi-tenant user management** with role-based access control
- **Interactive virtual classrooms** with real-time collaboration
- **Comprehensive course management** with structured learning paths
- **Advanced notification system** with multiple delivery channels
- **Real-time progress tracking** and analytics
- **Scalable infrastructure** designed for educational institutions
- **Cloud-native deployment** with Azure Container Apps

## Architecture Overview

### Architectural Patterns

#### **Domain-Driven Design (DDD) with Clean Architecture**
- **Domain Layer**: Core business logic and entities
- **Application Layer**: Use cases and business workflows
- **Infrastructure Layer**: External concerns and data persistence
- **Presentation Layer**: API controllers and web interfaces

#### **Microservices Architecture**
- **Service Independence**: Each service operates autonomously
- **Database per Service**: Isolated data storage for scalability
- **API Gateway**: Centralized routing and authentication
- **Event-Driven Communication**: Asynchronous message processing

#### **CQRS Pattern Implementation**
- **Command/Query Separation**: Clear distinction between read and write operations
- **MediatR Integration**: Decoupled request/response handling
- **Optimized Data Access**: Separate models for different use cases

### Communication Patterns

#### **1. Synchronous Communication (HTTP/gRPC)**
```csharp
// Service-to-service communication via gRPC
services.AddGrpcClient<GrpcUser.GrpcUserClient>(options =>
{
    options.Address = new Uri(configuration["GrpcIdentityUrl"]);
});
```

#### **2. Asynchronous Communication (Event-Driven)**
```csharp
// RabbitMQ message publishing
await publishEndpoint.Publish(new CourseCreatedEvent
{
    CourseId = course.Id,
    Title = course.Title,
    CreatedByUserId = course.CreatedByUserId
});
```

#### **3. Real-time Communication (SignalR)**
```csharp
// Real-time notifications via SignalR
await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", notification);
```

#### **4. Service Discovery & Load Balancing**
- **Internal Service URLs**: `http://classroom-api:8081`, `http://resource-api:8082`
- **Port Configuration**: Unique ports for each service in Azure Container Apps
- **Protocol Support**: HTTP/1.1 + HTTP/2 (h2c) for gRPC compatibility

## 🔧 Core Services Architecture

### **Identity Service** - Authentication & Authorization Hub

#### **Architecture Layers**
```
Identity.Web (MVC) ←→ Identity.API (REST) ←→ Identity.Application ←→ Identity.Domain ←→ Identity.Infrastructure
```

#### **Key Components**
- **TPT Inheritance Pattern**: `ApplicationUser` → `Teacher`/`Student`/`Staff`/`Admin`
- **OpenIddict Integration**: OAuth 2.0 and OpenID Connect support
- **Role-Based Access Control**: 5-tier role system (Guest → Admin)
- **JWT Token Management**: Secure authentication with refresh tokens

#### **Domain Entities**
```csharp
public abstract class ApplicationUser : IdentityUser<Guid>, IAggregateRoot<Guid>
{
    public UserRole Role { get; protected set; }
    public UserStatus Status { get; protected set; }
    public abstract string FirstName { get; protected set; }
    public abstract string LastName { get; protected set; }
}

public class Teacher : ApplicationUser { /* Teacher-specific properties */ }
public class Student : ApplicationUser { /* Student-specific properties */ }
```

#### **Authentication Flow**
1. **User Registration**: Role-based account creation
2. **OAuth Authorization**: Multiple grant types support
3. **Token Generation**: JWT with role claims
4. **Access Control**: Policy-based authorization

### **Classroom Service** - Virtual Learning Environment

#### **Core Features**
- **Classroom Management**: Create, configure, and manage virtual classrooms
- **Student Enrollment**: Automated enrollment workflows
- **Progress Tracking**: Real-time learning progress monitoring
- **Resource Integration**: Seamless content delivery

#### **Domain Entities**
```csharp
public class Classroom : EntityBase<int>
{
    public string Name { get; set; }
    public string Grade { get; set; }
    public Guid TeacherId { get; set; }
    public string ClassCode { get; set; }
    public ClassroomStatus Status { get; set; }
    public virtual ICollection<ClassroomResource> Resources { get; set; }
}
```

#### **gRPC Communication**
- **Protocol Buffers**: Efficient binary serialization
- **HTTP/2 Support**: High-performance communication
- **Service Contracts**: Strongly-typed interfaces

### **Resource Service** - Educational Content Management

#### **Content Structure**
```
Course → Lessons → Sections → Learning Materials
```

#### **Domain Entities**
```csharp
public class Course : EntityAuditBase<int>
{
    public string Title { get; set; }
    public string Code { get; set; }
    public CourseStatus Status { get; set; }
    public CourseLevel Level { get; set; }
    public virtual ICollection<Lesson> Lessons { get; set; }
}

public class Lesson : EntityAuditBase<int>
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int OrderIndex { get; set; }
    public virtual ICollection<Section> Sections { get; set; }
}
```

#### **Content Management Features**
- **Multi-format Support**: Text, images, videos, interactive content
- **Version Control**: Content revision management
- **Approval Workflows**: Content review and publishing
- **Search & Discovery**: Advanced content search capabilities

### **Notification Service** - Multi-Channel Communication

#### **Notification Types**
- **Real-time Notifications**: Instant delivery via SignalR
- **Email Notifications**: SendGrid integration
- **Push Notifications**: FCM (Firebase Cloud Messaging)
- **In-app Notifications**: Persistent notification storage

#### **Event-Driven Architecture**
```csharp
// Course creation triggers notification
public class CourseCreatedConsumer : IConsumer<CourseCreatedEvent>
{
    public async Task Consume(ConsumeContext<CourseCreatedEvent> context)
    {
        var notification = new Notification
        {
            UserId = context.Message.CreatedByUserId,
            Title = "Course Created",
            Message = $"Course '{context.Message.Title}' has been created successfully"
        };
        await _notificationService.CreateAsync(notification);
    }
}
```

### **Saga Orchestrator** - Distributed Transaction Management

#### **Saga Pattern Implementation**
- **Choreography-based**: Services coordinate through events
- **Compensation Logic**: Rollback mechanisms for failed operations
- **Event Sourcing**: Complete audit trail of business operations
- **Consistency Guarantees**: Eventual consistency with compensation

### **Hangfire API** - Background Job Processing

#### **Job Types**
- **Recurring Jobs**: Scheduled maintenance tasks
- **Fire-and-Forget**: Asynchronous processing
- **Delayed Jobs**: Time-based execution
- **Continuations**: Job dependency chains

## API Gateway & Communication

### **YARP Reverse Proxy Configuration**
```csharp
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddTransforms(builderContext =>
    {
        // Authentication header passthrough
        builderContext.AddRequestTransform(async transformContext =>
        {
            // Preserve JWT tokens and user context
        });
    });
```

### **Service Routing**
- **Identity Service**: `/identity/**` → Authentication & user management
- **Classroom Service**: `/classroom/**` → Virtual classroom operations
- **Resource Service**: `/resource/**` → Content management
- **Notification Service**: `/notification/**` → Communication hub

### **Authentication & Authorization**
```csharp
// Role-based policies
options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
options.AddPolicy("TeacherOrStudent", policy => policy.RequireRole("Teacher", "Student"));
options.AddPolicy("EducationalStaff", policy => policy.RequireRole("Admin", "Teacher", "Staff"));
```

## Data Architecture

### **Database Strategy**
- **PostgreSQL**: Primary relational database
- **Database per Service**: Isolated data storage
- **Connection Pooling**: Optimized database connections
- **Migration Management**: Entity Framework Core migrations

### **Caching Strategy**
- **Redis**: Distributed caching layer
- **Hybrid Cache**: Memory + Redis combination
- **Cache Invalidation**: Event-driven cache updates
- **Performance Optimization**: Reduced database load

### **Event Store**
- **Domain Events**: Business operation tracking
- **Integration Events**: Service communication
- **Event Persistence**: Complete audit trail
- **Event Replay**: System recovery capabilities

## Deployment & Infrastructure

### **Multi-Environment Support**

#### **Development Environment**
```yaml
# docker-compose.local.yml
services:
  postgres:
    image: postgres:17
    ports: ["5432:5432"]
  pgadmin:
    image: dpage/pgadmin4
    ports: ["8080:80"]
```

#### **Production Environment (Azure Container Apps)**
```yaml
# azure.yaml
services:
  app:
    language: dotnet
    project: ./src/Services/STEMify-Backend/STEMify-Backend.AppHost
    host: containerapp
```

### **Azure Container Apps Configuration**

#### **Single-Port Architecture**
```csharp
// Each service now uses unique ports in Azure Container Apps
if (!builder.Environment.IsDevelopment())
{
    builder.WebHost.ConfigureKestrel(options =>
    {
        // Identity Web: Port 8084
        // Identity API: Port 8083  
        // Classroom API: Port 8081
        // Resource API: Port 8082
        // API Gateway: Port 8085
        var port = builder.Configuration.GetValue("PORT", 8080);
        
        options.ListenAnyIP(port, listenOptions =>
        {
            // Support both HTTP/1.1 and HTTP/2 for gRPC
            listenOptions.Protocols = HttpProtocols.Http1AndHttp2;
        });
    });
}
```

#### **Service Discovery**
```csharp
// Internal communication URLs with unique ports
services__classroom-api__http__0: "http://classroom-api:8081"
services__resource-api__http__0: "http://resource-api:8082"
services__identity-api__http__0: "http://identity-api:8083"
services__identity__http__0: "http://identity:8084"
services__apigateway__http__0: "http://apigateway:8085"
```

### **Infrastructure as Code (Bicep)**
```bicep
// main.bicep
resource postgresServer 'Microsoft.DBforPostgreSQL/servers@2023-06-01-preview' = {
  name: '${namePrefix}-postgres'
  location: location
  properties: {
    administratorLogin: 'postgres'
    administratorLoginPassword: postgresPassword
    version: '17'
    sslEnforcement: 'Enabled'
  }
}
```

## CI/CD Pipeline

### **GitHub Actions Workflows**

#### **1. Dynamic CI for Services**
```yaml
# ci-script.yml
- **Smart Change Detection**: Only builds affected services
- **Parallel Execution**: Optimized build performance
- **Test Coverage**: Comprehensive testing with results artifacts
- **Cross-Platform**: Ubuntu runners for consistency
```

#### **2. Azure Production Deployment**
```yaml
# azure-pro.yml
- **Automated Deployment**: Push to STEM-deploy branch
- **Infrastructure Provisioning**: Bicep templates via azd
- **Service Deployment**: Container Apps with health checks
- **Environment Management**: Production-ready configurations
```

#### **3. Identity Service CI/CD**
```yaml
# identity.yml
- **Matrix Builds**: Web + API components
- **Docker Publishing**: Azure Container Registry
- **Semantic Versioning**: Automated version management
- **Quality Gates**: Pre-deployment validation
```

### **Deployment Strategies**

#### **Blue-Green Deployment**
- **Zero Downtime**: Seamless service updates
- **Rollback Capability**: Quick failure recovery
- **Health Monitoring**: Automated health checks
- **Traffic Routing**: Gradual traffic migration

#### **Canary Releases**
- **Risk Mitigation**: Gradual feature rollout
- **Performance Monitoring**: Real-time metrics
- **User Segmentation**: Controlled audience exposure
- **Automatic Rollback**: Failure detection and recovery

## 🧪 Testing Strategy

### **Test Pyramid**
```
    🔺 E2E Tests (Few)
   🔺🔺 Integration Tests
  🔺🔺🔺 Unit Tests (Many)
```

### **Test Coverage**
- **Identity Domain**: 51 comprehensive unit tests
- **Application Layer**: Business logic validation
- **Infrastructure**: Data access and external service tests
- **API Integration**: End-to-end workflow testing

### **Testing Tools**
- **NUnit**: Primary testing framework
- **Moq**: Mocking and test doubles
- **FluentAssertions**: Readable assertions
- **TestContainers**: Isolated test environments

## 🔒 Security Implementation

### **Authentication & Authorization**
- **JWT Tokens**: Secure stateless authentication
- **OpenID Connect**: Industry-standard identity protocol
- **Role-Based Access Control**: Granular permission management
- **Multi-Factor Authentication**: Enhanced security for sensitive operations

### **Data Protection**
- **Encryption at Rest**: Database-level encryption
- **TLS/SSL**: Secure communication channels
- **Input Validation**: Comprehensive request sanitization
- **SQL Injection Prevention**: Parameterized queries

### **Security Headers**
```csharp
// Security middleware configuration
app.UseHsts();
app.UseHttpsRedirection();
app.UseForwardedHeaders();
```

## 📊 Monitoring & Observability

### **Health Checks**
```csharp
// Comprehensive health monitoring
app.MapHealthChecks("/health");
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Name == "database-initialization" || check.Name == "database"
});
app.MapHealthChecks("/health/live");
```

### **Logging Infrastructure**
- **Serilog**: Structured logging with enrichment
- **OpenTelemetry**: Distributed tracing and metrics
- **Log Aggregation**: Centralized log management
- **Performance Monitoring**: Request/response timing

### **Metrics & Alerting**
- **Application Metrics**: Business KPIs and performance indicators
- **Infrastructure Monitoring**: Resource utilization and health
- **Custom Dashboards**: Real-time system visibility
- **Automated Alerting**: Proactive issue detection

## 🚀 Getting Started

### **Prerequisites**
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [PostgreSQL 17](https://www.postgresql.org/download/)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

### **Quick Start**

#### **1. Clone and Setup**
```bash
git clone <repository-url>
cd STEMify-Backend
dotnet restore
```

#### **2. Local Development**
```bash
# Start local infrastructure
docker-compose -f docker-compose.local.yml up -d

# Run Identity Service
cd src/Services/Identity/Identity.Web
dotnet run

# Run Classroom Service
cd src/Services/ClassroomService/Classroom.API
dotnet run

# Run API Gateway
cd src/ApiGateways/ApiGateway
dotnet run
```

#### **3. Docker Development**
```bash
# Full stack with Docker
docker-compose up -d

# Access services
# Identity Web: http://localhost:5000
# Identity API: http://localhost:7002
# Classroom API: http://localhost:7001
# Resource API: http://localhost:7003
# Notification API: http://localhost:7004
# API Gateway: http://localhost:6001
```

#### **4. Azure Deployment**
```bash
# Install Azure Developer CLI
azd install

# Login to Azure
azd auth login

# Deploy to Azure
azd up
```

## 📁 Project Structure

```
STEMify-Backend/
├── 📁 src/
│   ├── 🏗️ BuildingBlocks/           # Shared components
│   │   ├── Common.Logging/       # Centralized logging
│   │   ├── Contracts/            # Domain contracts
│   │   ├── EventBus.Messages/    # Event messaging
│   │   ├── Infrastructure/       # Common infrastructure
│   │   └── Shared/               # DTOs, utilities, protos
│   │
│   ├── Services/
│   │   ├── Identity/             # Authentication service
│   │   ├── ClassroomService/     # Virtual classroom
│   │   ├── Resource/             # Content management
│   │   ├── Notification/         # Communication hub
│   │   └── Hangfire.API/         # Background jobs
│   │
│   ├── Saga.Orchestrator/        # Transaction orchestration
│   └── ApiGateways/              # API Gateway
│
├── 🧪 tests/                        # Comprehensive test suite
├── 🚀 infra/                        # Infrastructure as Code
├── 📚 docs/                         # Documentation
└── 🔄 .github/workflows/            # CI/CD pipelines
```

## 🔧 Configuration Management

### **Environment-Specific Settings**
```json
// Development
{
  "ConnectionStrings": {
    "stemifyidentity": "Server=localhost;Database=stemifyidentity;..."
  },
  "Kestrel": {
    "Endpoints": {
      "WebApi": { "Url": "http://+:80" },
      "Grpc": { "Url": "http://+:5002" }
    }
  }
}

// Production (Azure Container Apps)
{
  "PORT": 8080,
  "ConnectionStrings": {
    "stemifyidentity": "{aspire-connection-string}"
  }
}
```

### **Feature Flags**
```csharp
// Conditional feature activation
if (builder.Configuration.GetValue<bool>("FeatureFlags:AdvancedAnalytics"))
{
    services.AddAdvancedAnalytics();
}
```

## 🌟 Advanced Features

### **Resilience Patterns**
- **Circuit Breaker**: Automatic failure isolation
- **Retry Policies**: Exponential backoff strategies
- **Timeout Management**: Request lifecycle control
- **Fallback Mechanisms**: Graceful degradation

### **Performance Optimization**
- **Response Caching**: HTTP-level caching
- **Compression**: Gzip/Brotli compression
- **Connection Pooling**: Database optimization
- **Async/Await**: Non-blocking operations

### **Scalability Features**
- **Horizontal Scaling**: Container-based scaling
- **Load Balancing**: Traffic distribution
- **Auto-scaling**: Dynamic resource allocation
- **Database Sharding**: Data distribution strategies

## 🤝 Contributing

### **Development Guidelines**
1. **Fork the repository**
2. **Create feature branch**: `git checkout -b feature/amazing-feature`
3. **Follow coding standards**:
   - Clean Architecture principles
   - Comprehensive unit testing
   - Conventional commit messages
   - Code review process
4. **Submit pull request**

### **Code Quality Standards**
- **Clean Code**: Readable and maintainable code
- **SOLID Principles**: Object-oriented design
- **Test Coverage**: Minimum 80% coverage
- **Performance**: Response time < 200ms for API calls
- **Security**: OWASP compliance

## 📚 Documentation

- [Development Guide](DEVELOPMENT_GUIDE.md) - Detailed setup and coding guidelines
- [API Documentation](docs/) - Service endpoints and contracts
- [Architecture Decision Records](docs/adr/) - Design decisions and rationale
- [Deployment Guide](docs/deployment/) - Infrastructure and deployment instructions

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👥 Team

**STEMify Development Team**
- **Backend Architecture**: Microservices design and implementation
- **Cloud Infrastructure**: Azure deployment and optimization
- **Educational Technology**: Learning experience innovation
- **Quality Assurance**: Testing and performance optimization

## 🎓 Educational Impact

STEMify revolutionizes STEM education by providing:
- **Interactive Learning Environments**: Engaging virtual classrooms
- **Real-time Collaboration**: Seamless student-teacher interaction
- **Progress Analytics**: Data-driven learning insights
- **Scalable Infrastructure**: Support for educational institutions of all sizes
- **Accessibility**: Inclusive learning for diverse student populations

---

*Built with ❤️ for STEM education innovation and powered by cutting-edge cloud-native technologies*

## 🔗 Quick Links

- [🚀 Deploy to Azure](docs/deployment/azure.md)
- [🔧 Development Setup](DEVELOPMENT_GUIDE.md)
- [📊 API Documentation](docs/api/)
- [🧪 Testing Guide](docs/testing/)
- [🔒 Security Guidelines](docs/security/)
- [📈 Performance Monitoring](docs/monitoring/)
