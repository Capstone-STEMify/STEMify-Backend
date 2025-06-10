# STEMify Identity Service

OpenIddict-based Identity Server for the STEMify platform.

## 🚀 Quick Start

### Mode 1: Aspire Development (Recommended)

Chạy toàn bộ microservice ecosystem với Aspire:

```bash
# Navigate to AppHost
cd src/Services/STEMify-Backend/STEMify-Backend.AppHost

# Run Aspire (automatically creates PostgreSQL container)
dotnet run
```

**Features:**
- ✅ Automatic PostgreSQL container management
- ✅ Service discovery and communication
- ✅ Built-in monitoring dashboard
- ✅ Hot reload support
- ✅ Centralized logging

**Access:**
- Identity Service: `https://localhost:7001`
- Aspire Dashboard: `https://localhost:17001`
- PostgreSQL: Managed automatically by Aspire

### Mode 2: Standalone Development

Chạy chỉ Identity service độc lập:

```bash
# 1. Start PostgreSQL container
cd src/Services/Identity
docker-compose -f docker-compose.dev.yml up -d

# 2. Run Identity service
cd Identity.Web
dotnet run
```

**Features:**
- ✅ Isolated development
- ✅ Direct database access (pgAdmin: http://localhost:8080)
- ✅ Fast iteration for Identity-specific features

**Access:**
- Identity Service: `https://localhost:7001`
- PostgreSQL: `localhost:5432`
- pgAdmin: `http://localhost:8080` (admin@stemify.local / admin)

### Mode 3: Production Deployment

Production deployment với external managed database:

```bash
# Set environment variables
export POSTGRES_CONNECTION_STRING="Host=prod-db.example.com;Port=5432;Database=STEMifyIdentity;Username=stemify_user;Password=secure_password;SSL Mode=Require;"
export OPENIDDICT_SIGNING_KEY="your-production-signing-key"
export OPENIDDICT_ENCRYPTION_KEY="your-production-encryption-key"

# Run with Production environment
dotnet run --environment Production
```

## 🧪 Testing Endpoints

### Built-in Test Users

| Role | Email | Password | Description |
|------|-------|----------|-------------|
| Admin | `admin@stemify.local` | `Admin123!` | System administrator |
| Teacher | `teacher@stemify.local` | `Teacher123!` | Content creator |
| Student | `student@stemify.local` | `Student123!` | Learner |

### OAuth Clients

| Client ID | Type | Usage | Redirect URI |
|-----------|------|-------|--------------|
| `swagger-ui` | Public | API testing | `/swagger/oauth2-redirect.html` |
| `stemify-api-client` | Confidential | Server-to-server | N/A |
| `stemify-web-client` | Public | Web application | `/authentication/login-callback` |

### Quick API Tests

#### 1. Client Credentials Flow (Server-to-server)

```http
POST https://localhost:7001/connect/token
Content-Type: application/x-www-form-urlencoded

grant_type=client_credentials
&client_id=stemify-api-client
&client_secret=stemify-api-secret-key-2024
&scope=api
```

#### 2. User Info Endpoint

```http
GET https://localhost:7001/connect/userinfo
Authorization: Bearer {access_token}
```

#### 3. Discovery Endpoint

```http
GET https://localhost:7001/.well-known/openid-configuration
```

## 🛠️ Development Tools

### Database Management

**Aspire Mode:**
- Access through Aspire Dashboard
- Connection details auto-generated

**Standalone Mode:**
- pgAdmin: http://localhost:8080
- Direct connection: `localhost:5432`

### API Documentation

- Swagger UI: `https://localhost:7001/swagger`
- Built-in OAuth2 authentication support

### Logging

- **Development:** Console + File (`logs/identity-*.txt`)
- **Production:** Structured JSON logging

## 🏗️ Architecture

```
STEMify Identity Service
├── Identity.Web          # Web API layer (Controllers, Definitions)
├── Identity.Application   # Business logic layer
├── Identity.Domain       # Domain models (StudentProfile, TeacherProfile)
└── Identity.Infrastructure # Data access (EF Core, Identity)
```

### Key Components

1. **Definition Pattern**: Modular service configuration
2. **OpenIddict Integration**: OAuth 2.0 / OpenID Connect server
3. **ASP.NET Core Identity**: User management
4. **PostgreSQL**: Primary data store
5. **Aspire Integration**: Cloud-native development

## 🔧 Configuration

### Connection String Priority

1. **Aspire Mode**: Auto-injected by AppHost
2. **Standalone**: `appsettings.json` → `DefaultConnection`
3. **Production**: Environment variable `POSTGRES_CONNECTION_STRING`

### Environment Variables

| Variable | Description | Required |
|----------|-------------|----------|
| `POSTGRES_CONNECTION_STRING` | Database connection | Production |
| `OPENIDDICT_SIGNING_KEY` | JWT signing key | Production |
| `OPENIDDICT_ENCRYPTION_KEY` | Token encryption key | Production |

## 🚀 Deployment

### Docker Production

```dockerfile
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "src/Services/Identity/Identity.Web/Identity.Web.csproj"
RUN dotnet build "src/Services/Identity/Identity.Web/Identity.Web.csproj" -c Release -o /app/build

# Publish stage  
FROM build AS publish
RUN dotnet publish "src/Services/Identity/Identity.Web/Identity.Web.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Identity.Web.dll"]
```

### Kubernetes

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: stemify-identity
spec:
  replicas: 3
  selector:
    matchLabels:
      app: stemify-identity
  template:
    metadata:
      labels:
        app: stemify-identity
    spec:
      containers:
      - name: identity
        image: stemify/identity:latest
        ports:
        - containerPort: 8080
        env:
        - name: POSTGRES_CONNECTION_STRING
          valueFrom:
            secretKeyRef:
              name: stemify-secrets
              key: postgres-connection
```

## 📚 Further Reading

- [OpenIddict Documentation](https://documentation.openiddict.com/)
- [.NET Aspire Documentation](https://learn.microsoft.com/en-us/dotnet/aspire/)
- [ASP.NET Core Identity](https://docs.microsoft.com/en-us/aspnet/core/security/authentication/identity) 