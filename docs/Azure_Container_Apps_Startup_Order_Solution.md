# Azure Container Apps - Service Startup Order Solution

## 🎯 Problem Overview

### The Issue
Azure Container Apps deployment không tự động respect dependencies được định nghĩa trong Aspire Program.cs bằng `.WaitFor()`. Khi deploy lên Azure, các services khởi động **song song** thay vì **tuần tự**, dẫn đến:

```
password authentication failed for user "postgres"
```

### Root Cause Analysis

1. **Local vs Azure Behavior:**
   - **Local**: Aspire orchestrates startup order correctly
   - **Azure**: Container Apps deploy services concurrently, ignore `.WaitFor()` relationships

2. **Missing Health Checks:**
   - Services start accepting traffic before being ready
   - Database connections attempted before PostgreSQL is fully initialized
   - No readiness validation between service layers

3. **Azure Container Apps Limitations:**
   - `initialDelaySeconds` must be in range [0, 60] seconds
   - Cannot use longer initial delays, must use increased `failureThreshold` instead

## 🔧 Complete Solution Implementation

### 1. Enhanced Health Probes Configuration

#### PostgreSQL Database (Enhanced Reliability)
```yaml
# stemify-postgres.tmpl.yaml
probes:
  - type: Startup
    tcpSocket:
      port: 5432
    initialDelaySeconds: 15  # Within Azure limits (max 60s)
    periodSeconds: 5
    failureThreshold: 60     # 5 minutes max startup time
  - type: Readiness
    tcpSocket:
      port: 5432
    initialDelaySeconds: 5
    periodSeconds: 3
    failureThreshold: 10
  - type: Liveness
    tcpSocket:
      port: 5432
    initialDelaySeconds: 30
    periodSeconds: 10
    failureThreshold: 3
```

#### Identity Services (Database-Dependent)
```yaml
# identity.tmpl.yaml & identity-api.tmpl.yaml
probes:
  - type: Startup
    httpGet:
      path: "/health/ready"  # Custom endpoint that checks DB connectivity
      port: 8080
    initialDelaySeconds: 60  # Maximum allowed by Azure
    periodSeconds: 10
    failureThreshold: 90     # 15 minutes max for database initialization
  - type: Readiness
    httpGet:
      path: "/health/ready"
      port: 8080
    initialDelaySeconds: 30
    periodSeconds: 5
    failureThreshold: 24     # 2 minutes readiness window
```

#### Application Services (Standard Health Checks)
```yaml
# classroom-api.tmpl.yaml & resource-api.tmpl.yaml
probes:
  - type: Startup
    httpGet:
      path: "/health"
      port: 8080
    initialDelaySeconds: 60  # Maximum allowed by Azure
    periodSeconds: 10
    failureThreshold: 90     # 15 minutes max startup time
```

### 2. Ordered Deployment Pipeline

#### Stage 1: Database Layer
```bash
# Deploy PostgreSQL first with enhanced health probes
azd deploy stemify-postgres --no-prompt
sleep 60  # Wait for startup probe to stabilize
```

#### Stage 2: Core Services (Identity)
```bash
# Deploy Identity services with database readiness checks
azd deploy identity --no-prompt
sleep 45  # Wait for database initialization

azd deploy identity-api --no-prompt
sleep 30  # Wait for service readiness
```

#### Stage 3: Application Services
```bash
# Deploy in parallel (no interdependencies)
azd deploy classroom-api --no-prompt &
azd deploy resource-api --no-prompt &
wait  # Wait for both to complete
sleep 30
```

#### Stage 4: Supporting Services
```bash
# Deploy supporting services
azd deploy pgadmin --no-prompt &
azd deploy saga-orchestrator --no-prompt &
wait
```

#### Stage 5: API Gateway (Final)
```bash
# Deploy gateway last (depends on all upstream services)
azd deploy apigateway --no-prompt
```

### 3. Database Initialization Service Enhancement

The Identity service already has `DatabaseInitializationHostedService` that:

1. **Background Initialization**: Runs database setup in background
2. **Health Check Integration**: Exposes `/health/ready` endpoint
3. **Retry Logic**: Handles temporary connection failures
4. **Coordination**: Marks initialization status for health checks

```csharp
// This endpoint is used by Container Apps readiness probe
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Name == "database-initialization" || check.Name == "database"
});
```

## 📋 Health Probe Strategy

### Probe Types & Timing (Azure Compliant)

| Service Type | Startup Delay | Readiness Delay | Failure Threshold | Total Timeout | Rationale |
|--------------|---------------|-----------------|-------------------|---------------|-----------|
| PostgreSQL | 15s | 5s | 60 attempts | 5 minutes | Database needs time to accept connections |
| Identity | 60s | 30s | 90 attempts | 15 minutes | Must wait for DB + run migrations + seed data |
| Identity API | 60s | 30s | 90 attempts | 15 minutes | Depends on Identity service readiness |
| App Services | 60s | 30s | 90 attempts | 15 minutes | Standard startup time for API services |
| API Gateway | Default | Default | Default | Default | Lightweight proxy, starts quickly |

### Failure Threshold Calculations (Azure Limits Compliant)

```
PostgreSQL: 15s + (60 failures × 5s) = 5 minutes max startup
Identity:   60s + (90 failures × 10s) = 15 minutes max (includes DB migration)
Apps:       60s + (90 failures × 10s) = 15 minutes max
```

### Azure Container Apps Constraints

- ✅ `initialDelaySeconds`: Must be [0, 60] seconds
- ✅ `periodSeconds`: Typically [1, 300] seconds  
- ✅ `timeoutSeconds`: Must be reasonable for network calls
- ✅ `failureThreshold`: Use this to extend total timeout instead of `initialDelaySeconds`

## 🔄 Deployment Flow Diagram

```
1. 🗄️  PostgreSQL
   ├── Startup Probe (TCP:5432, 15s + 5min)
   ├── Readiness Probe (TCP:5432, 5s + 30s)
   └── ✅ Ready for connections

2. 🔧 Identity Services
   ├── Wait for DB readiness (CI/CD pipeline)
   ├── Database initialization (background service)
   ├── Startup Probe (/health/ready, 60s + 15min)
   └── ✅ Ready for requests

3. 📊 Application Services (Parallel)
   ├── Classroom API (/health, 60s + 15min)
   ├── Resource API (/health, 60s + 15min)
   └── ✅ Both ready

4. 🌐 Supporting Services (Parallel)
   ├── pgAdmin (database admin)
   ├── Saga Orchestrator
   └── ✅ Supporting ready

5. 🚪 API Gateway
   ├── All upstream dependencies ready
   └── ✅ Complete system ready
```

## 🎯 Benefits of This Solution

### 1. **Guaranteed Startup Order**
- Database ready before applications start
- Dependencies respect actual readiness, not just container start

### 2. **Robust Health Checking**
- Custom health endpoints validate database connectivity
- Proper startup/readiness/liveness probe configuration
- Automatic retry and failure handling

### 3. **Production Reliability**
- No race conditions between services
- Graceful handling of temporary failures
- Comprehensive monitoring and alerting readiness

### 4. **Azure Compliance**
- All probe configurations within Azure Container Apps limits
- Efficient use of failure thresholds for extended timeouts
- Future-proof for additional services

## 🔍 Troubleshooting Guide

### Common Issues & Solutions

#### 1. Services Still Fail to Connect
```bash
# Check health probe status
az containerapp revision list --name identity --resource-group <rg>

# Verify database readiness
az containerapp logs show --name stemify-postgres --resource-group <rg>
```

#### 2. Startup Probes Timeout
```yaml
# Increase failure threshold for slow environments (within Azure limits)
initialDelaySeconds: 60  # Maximum allowed
failureThreshold: 120    # Extend total timeout
```

#### 3. Health Endpoint Not Found
```csharp
// Ensure health checks are properly configured
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Name == "database-initialization"
});
```

#### 4. Azure Limits Violation
```
Error: ContainerAppProbeInitialDelaySecondsOutOfRange
Solution: Use initialDelaySeconds ≤ 60, increase failureThreshold instead
```

### Monitoring Commands

```bash
# Check all container apps status
azd show --output table

# Monitor specific service logs
az containerapp logs show --name identity --follow

# Check health probe failures
az monitor metrics list --resource <container-app-id> --metric "Health probe failures"
```

## 📚 References

- [Azure Container Apps Health Probes](https://docs.microsoft.com/en-us/azure/container-apps/health-probes)
- [Container Apps Troubleshooting](https://docs.microsoft.com/en-us/azure/container-apps/troubleshoot-container-start-failures)
- [Aspire Deployment Order Discussion](https://github.com/dotnet/aspire/issues/921)
- [Azure Container Apps Probe Limits](https://docs.microsoft.com/en-us/azure/container-apps/health-probes#restrictions)

---

✅ **Result**: Reliable, ordered service startup in Azure Container Apps production environment with full Azure compliance. 