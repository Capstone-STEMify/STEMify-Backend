# Design Document

## Overview

This design addresses critical networking and port binding issues in Azure Container Apps deployment for the STEMify backend services. The main problems are:

1. **Port Binding Conflict**: Classroom API fails to start due to conflicting port configurations between `ASPNETCORE_URLS` and Kestrel endpoints
2. **Service Communication Failure**: API Gateway cannot reach backend services using incorrect internal URLs in production
3. **Configuration Inconsistency**: Mixed use of external HTTPS URLs for internal gRPC communication

## Architecture

### Current Issues Analysis

**Port Binding Conflict:**
- `ASPNETCORE_URLS=http://+:8080` and `Kestrel__Endpoints__Http__Url=http://+:8080` both try to bind to port 8080
- Azure Container Apps may have internal processes using port 8080
- Multiple configuration sources create conflicts

**Service Communication Issues:**
- API Gateway uses `http://classroom-api:8080` but services may not be accessible on this internal URL
- Mixed configuration between external HTTPS endpoints and internal gRPC URLs
- Inconsistent service discovery patterns

### Solution Architecture

```mermaid
graph TB
    subgraph "Azure Container Apps Environment"
        subgraph "API Gateway"
            AG[API Gateway<br/>Port: Dynamic]
        end
        
        subgraph "Backend Services"
            CA[Classroom API<br/>Port: Dynamic]
            RA[Resource API<br/>Port: Dynamic]
            IA[Identity API<br/>Port: Dynamic]
        end
        
        subgraph "External Access"
            EXT[External Clients]
        end
    end
    
    EXT -->|HTTPS| AG
    AG -->|Internal gRPC<br/>Service Discovery| CA
    AG -->|Internal gRPC<br/>Service Discovery| RA
    AG -->|Internal gRPC<br/>Service Discovery| IA
    
    CA -->|Internal gRPC| RA
    CA -->|Internal gRPC| IA
```

## Components and Interfaces

### 1. Port Configuration Strategy

**Dynamic Port Allocation:**
- Remove hardcoded port 8080 references
- Use Azure Container Apps' dynamic port allocation
- Let Azure handle port assignment and routing

**Single Configuration Source:**
- Remove conflicting `ASPNETCORE_URLS` and Kestrel endpoint configurations
- Use only Azure Container Apps ingress configuration
- Simplify port binding logic

### 2. Service Discovery Pattern

**Internal Communication:**
- Use Azure Container Apps internal service names without port numbers
- Format: `http://service-name` (Azure handles routing)
- Remove explicit port references for internal calls

**External Access:**
- Keep HTTPS endpoints for external access
- Use Azure Container Apps default domain for external URLs
- Maintain separate configuration for external vs internal access

### 3. Configuration Layers

**Azure Container Apps Template Level:**
```yaml
ingress:
  external: true
  targetPort: {{ targetPortOrDefault 8080 }}
  transport: auto
```

**Application Level (Program.cs):**
```csharp
// Remove explicit port binding
// Let Azure Container Apps handle port assignment
builder.WebHost.UseUrls(); // Empty - use default
```

**Environment Variables:**
```yaml
# Remove conflicting configurations
# - ASPNETCORE_URLS
# - Kestrel__Endpoints__Http__Url
# - ASPNETCORE_HTTP_PORTS

# Keep only essential configurations
- name: ASPNETCORE_ENVIRONMENT
  value: Production
```

## Data Models

### Service Configuration Model

```yaml
ServiceEndpoints:
  Internal:
    ClassroomService: "http://classroom-api"
    ResourceService: "http://resource-api"
    IdentityService: "http://identity-api"
  External:
    ClassroomService: "https://classroom-api.{domain}"
    ResourceService: "https://resource-api.{domain}"
    IdentityService: "https://identity.{domain}"
```

### Port Configuration Model

```yaml
PortStrategy:
  Development:
    UseExplicitPorts: true
    DefaultPort: 8080
  Production:
    UseExplicitPorts: false
    UseDynamicAllocation: true
```

## Error Handling

### Port Binding Errors

**Detection:**
- Monitor for "address already in use" errors
- Log port binding attempts
- Provide clear error messages

**Resolution:**
- Fallback to dynamic port allocation
- Retry with different configuration
- Clear documentation for troubleshooting

### Service Communication Errors

**Detection:**
- Monitor gRPC connection failures
- Log service discovery attempts
- Track HTTP status codes for service calls

**Resolution:**
- Implement retry logic with exponential backoff
- Fallback to alternative service endpoints
- Circuit breaker pattern for failing services

### Configuration Validation

**Startup Validation:**
- Verify service endpoint configurations
- Test internal service connectivity
- Validate Azure Container Apps environment variables

**Runtime Monitoring:**
- Health checks for all service endpoints
- Periodic connectivity tests
- Alert on service communication failures

## Testing Strategy

### Unit Tests

**Port Configuration Tests:**
- Test dynamic port allocation logic
- Verify configuration precedence
- Mock Azure Container Apps environment

**Service Discovery Tests:**
- Test internal URL generation
- Verify service name resolution
- Mock service communication

### Integration Tests

**Service Communication Tests:**
- Test API Gateway to backend service calls
- Verify gRPC communication works
- Test both HTTP and gRPC protocols

**Azure Container Apps Tests:**
- Deploy to test environment
- Verify service startup sequence
- Test internal service discovery

### Load Tests

**Port Binding Under Load:**
- Test multiple service instances
- Verify port allocation doesn't conflict
- Test service scaling scenarios

**Service Communication Performance:**
- Test gRPC call latency
- Verify connection pooling works
- Test under high concurrent load

## Implementation Phases

### Phase 1: Fix Port Binding Issues
- Remove conflicting port configurations
- Implement dynamic port allocation
- Update Azure Container Apps templates

### Phase 2: Fix Service Communication
- Update internal service URLs
- Implement proper service discovery
- Test gRPC communication

### Phase 3: Configuration Cleanup
- Remove redundant environment variables
- Standardize configuration patterns
- Update documentation

### Phase 4: Monitoring and Validation
- Add comprehensive logging
- Implement health checks
- Create troubleshooting guides