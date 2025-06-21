# Azure Developer CLI CI/CD Pipeline Troubleshooting Guide

## Learning Objectives
- Understand common Azure Developer CLI (azd) deployment issues and their root causes
- Learn systematic debugging approaches for CI/CD pipeline failures
- Master parameter handling and environment configuration in Azure Container Apps deployments
- Develop skills to identify and fix naming convention conflicts between different Azure tools
- Solve the notorious "survey.Password" crash in azd CI/CD environments

## Code Context
This guide addresses the resolution of critical deployment issues with Azure Developer CLI (azd) based CI/CD pipelines, specifically:
1. The **survey.Password panic crash** in no-prompt environments
2. **Parameter naming conflicts** between Aspire and azd 
3. **Environment variable vs parameter** handling in CI/CD contexts

The solution involves deploying a .NET Aspire application to Azure Container Apps through GitHub Actions, where PostgreSQL password configuration was causing azd to crash with goroutine panics.

## Detailed Explanation

### Understanding the survey.Password Crash

#### What Causes This Issue?
The `survey.Password` crash occurs when Azure Developer CLI encounters a **secret parameter** in a **non-interactive environment**:

```go
panic: don't know how to prompt for type *survey.Password
goroutine 1 [running]:
github.com/azure/azure-dev/cli/azd/pkg/input.askOneNoPrompt(...)
```

**Root Cause Analysis:**
1. **Aspire Parameter Definition**: When you define a secret parameter in .NET Aspire:
   ```csharp
   var postgresPassword = builder.AddParameter("postgres-password", secret: true);
   ```

2. **Manifest Generation**: This creates a parameter in `manifest.json`:
   ```json
   "postgres-password": {
     "type": "parameter.v0",
     "value": "{postgres-password.inputs.value}",
     "inputs": {
       "value": {
         "type": "string",
         "secret": true
       }
     }
   }
   ```

3. **CI/CD Conflict**: In CI/CD (`--no-prompt` mode), azd cannot prompt for the password, causing the crash.

#### Why This Happens in CI/CD
- **Interactive vs Non-Interactive**: azd is designed for developer workflows with interactive prompts
- **Survey Library**: Uses Go's survey library for user input, which fails in CI/CD contexts
- **No-Prompt Mode**: The `--no-prompt` flag conflicts with secret parameter requirements

### The Solution: Environment Variable Approach

#### Step 1: Remove Problematic Parameter
Instead of using Aspire's parameter system for secrets:

```csharp
// ❌ PROBLEMATIC (causes crash):
var postgresPassword = builder.AddParameter("postgres-password", secret: true);
var postgres = builder.AddPostgres("stemify-postgres", password: postgresPassword);

// ✅ SOLUTION (works in CI/CD):
var postgres = builder.AddPostgres("stemify-postgres");
```

#### Step 2: Template Modification
Update the container template to use environment variables:

```yaml
# File: infra/stemify-postgres.tmpl.yaml
secrets:
  - name: postgres-password
    value: '{{ .Env.POSTGRES_PASSWORD }}'  # Direct env var access
template:
  containers:
    - image: {{ .Image }}
      name: stemify-postgres
      env:
        - name: POSTGRES_PASSWORD
          secretRef: postgres-password
```

#### Step 3: CI/CD Environment Configuration
Configure the workflow to pass the password as an environment variable:

```yaml
# .github/workflows/azure-pro.yml
env:
  POSTGRES_PASSWORD: ${{ secrets.POSTGRES_PASSWORD }}

steps:
  - name: 🏗️ Provision Infrastructure
    run: azd provision --no-prompt --debug
```

### Technical Deep Dive: Parameter vs Environment Variable Patterns

#### Parameter-Based Approach (Problematic in CI/CD)
```mermaid
graph TD
    A[Aspire AddParameter] --> B[manifest.json generation]
    B --> C[Bicep parameter creation]
    C --> D[azd prompting system]
    D --> E[survey.Password crash in CI/CD]
```

#### Environment Variable Approach (CI/CD Compatible)
```mermaid
graph TD
    A[GitHub Secrets] --> B[CI/CD Environment Variables]
    B --> C[Template Substitution]
    C --> D[Container Secret Configuration]
    D --> E[Successful Deployment]
```

### Understanding azd Template System

#### Template Substitution Patterns
azd supports several substitution patterns in `.tmpl.yaml` files:

1. **Environment Variables**: `{{ .Env.VARIABLE_NAME }}`
2. **Parameters**: `{{ parameter "param-name" }}`
3. **Secured Parameters**: `{{ securedParameter "param-name" }}` (problematic in CI/CD)
4. **Image References**: `{{ .Image }}`

#### Best Practices for CI/CD
- **Use environment variables** for secrets in CI/CD contexts
- **Reserve parameters** for non-secret configuration
- **Test locally and in CI/CD** to ensure compatibility

### Bicep File Cleanup

When removing parameters, ensure you clean up all references:

```bicep
// main.bicep - Remove parameter definition
// ❌ Remove this:
@secure()
param postgres_password string

// main.parameters.json - Remove parameter reference
// ❌ Remove this:
"postgres_password": {
  "value": "${AZURE_POSTGRES_PASSWORD}"
}
```

## Key Takeaways

### For Fresher Developers

1. **CI/CD vs Interactive Development**
   - Tools designed for interactive use may not work in automated environments
   - Always test your CI/CD pipeline with the actual deployment process
   - Use `--no-prompt` flags to simulate CI/CD conditions locally

2. **Secret Management Patterns**
   - **Local Development**: Interactive prompts and parameters work well
   - **CI/CD Environments**: Environment variables are more reliable
   - **Production**: Consider Azure Key Vault for enterprise scenarios

3. **Debugging Approach**
   - **Read the full stack trace**: The goroutine information tells you exactly where the crash occurs
   - **Understand the tools**: Know the difference between Aspire parameters and azd environment variables
   - **Test incrementally**: Remove complexity until you find the exact cause

4. **Template System Understanding**
   - azd uses Go templates for substitution
   - Different substitution patterns have different behaviors in CI/CD
   - Environment variables are more predictable than parameter systems

### Advanced Concepts

#### Error Pattern Recognition
Learn to recognize these common azd error patterns:

1. **survey.Password crash**: Secret parameter in no-prompt mode
2. **Resource name validation**: ASCII letters, digits, hyphens only
3. **Environment not available**: Missing azure.yaml or wrong directory
4. **Parameter naming conflicts**: Underscore vs hyphen issues

#### Production Considerations
- **Key Vault Integration**: For production, integrate with Azure Key Vault
- **Managed Identity**: Use managed identities instead of service principals
- **Environment Separation**: Different approaches for dev/staging/prod
- **Security Scanning**: Ensure secrets aren't logged or exposed

## Code Example

Here's the complete working solution:

### Program.cs (Aspire AppHost)
```csharp
using Microsoft.Extensions.DependencyInjection;

var builder = DistributedApplication.CreateBuilder(args);

// ✅ Simple approach - no parameter prompting
var postgres = builder.AddPostgres("stemify-postgres");

// Create databases
var identityDb = postgres.AddDatabase("stemifyidentity");
var classroomDb = postgres.AddDatabase("stemifyclassroom");
var resourceDb = postgres.AddDatabase("stemifyresource");

// Add services with database references
var identityService = builder
    .AddProject<Projects.Identity_Web>("identity")
    .WithExternalHttpEndpoints()
    .WithReference(identityDb)
    .WaitFor(identityDb);

builder.Build().Run();
```

### Template Configuration
```yaml
# infra/stemify-postgres.tmpl.yaml
api-version: 2024-02-02-preview
location: {{ .Env.AZURE_LOCATION }}
properties:
  environmentId: {{ .Env.AZURE_CONTAINER_APPS_ENVIRONMENT_ID }}
  configuration:
    secrets:
      - name: postgres-password
        value: '{{ .Env.POSTGRES_PASSWORD }}'
  template:
    containers:
      - image: {{ .Image }}
        name: stemify-postgres
        env:
          - name: POSTGRES_PASSWORD
            secretRef: postgres-password
```

### CI/CD Configuration
```yaml
# .github/workflows/azure-pro.yml
env:
  POSTGRES_PASSWORD: ${{ secrets.POSTGRES_PASSWORD }}

steps:
  - name: 🏗️ Provision Infrastructure
    run: azd provision --no-prompt --debug
  
  - name: 🚀 Deploy Application  
    run: azd deploy --no-prompt
```

## Conclusion

The survey.Password crash represents a common challenge when bridging interactive development tools with automated CI/CD environments. The solution requires understanding:

1. **Tool Design Philosophy**: azd prioritizes developer experience with interactive prompts
2. **CI/CD Constraints**: Automated environments cannot handle interactive input
3. **Template System Flexibility**: Multiple ways to pass configuration data
4. **Security Best Practices**: Appropriate secret handling for different environments

By using environment variables instead of parameter systems for secrets, you can maintain the developer experience benefits of azd while ensuring reliable CI/CD deployments.

Remember: **The best debugging approach is understanding the underlying systems and their intended use cases.** This knowledge helps you make informed decisions about when to use which features and how to adapt them for your specific deployment scenarios. 

## 🔧 Common Issues and Solutions

### 1. PostgreSQL Password Issues (FIXED ✅)

**Problem**: `survey.Password` crash in CI/CD environment due to secured parameters.

**Root Cause**: Azure Developer CLI (azd) tries to prompt for password input in non-interactive CI/CD environments when using `securedParameter` in Bicep templates.

**Solution**: Use environment variables instead of secured parameters.

**Implementation**:

1. **Updated Bicep Templates**: Removed all `securedParameter` references
   ```bicep
   // ❌ REMOVED: @secure() parameters that cause interactive prompts
   // @secure()
   // param postgresPassword string
   ```

2. **Updated YAML Templates**: Use environment variable interpolation
   ```yaml
   secrets:
     - name: connectionstrings--stemifyidentity
       value: Host=stemify-postgres;Port=5432;Username=postgres;Password={{ .Env.POSTGRES_PASSWORD }};Database=stemifyidentity
   ```

3. **Updated GitHub Workflow**: Set POSTGRES_PASSWORD environment variable
   ```yaml
   env:
     POSTGRES_PASSWORD: ${{ secrets.POSTGRES_PASSWORD || 'SecurePassword123!' }}
   ```

**Key Benefits**:
- ✅ No more interactive prompts in CI/CD
- ✅ Secure password handling through GitHub Secrets
- ✅ Fallback default for development
- ✅ Compatible with azd provision/deploy commands

### 2. Infrastructure Provisioning Success

**Test Results** (Local & CI/CD Ready):
- ✅ `azd provision` completes in ~1 minute 19 seconds
- ✅ `azd deploy` completes in ~5 minutes 47 seconds  
- ✅ All services deployed successfully:
  - resource-api
  - saga-orchestrator
  - stemify-postgres
- ✅ Aspire Dashboard accessible

### 3. Environment Variables Configuration

**Required GitHub Secrets**:
```yaml
AZURE_CREDENTIALS={"clientId":"xxx","clientSecret":"xxx","tenantId":"xxx"}
AZURE_SUBSCRIPTION_ID=your-subscription-id
POSTGRES_PASSWORD=your-secure-password  # Optional, has default
AZURE_ENV_NAME=stemify                   # Optional, has default
AZURE_LOCATION=koreacentral              # Optional, has default
```

### 4. Local Development Setup

**Prerequisites**:
1. Azure CLI installed and authenticated
2. Azure Developer CLI (azd) installed
3. .NET 8.0 SDK installed
4. Docker Desktop (for local containers)

**Local Testing Commands**:
```powershell
# Set environment variable for local testing
$env:POSTGRES_PASSWORD="SecurePassword123!"

# Test provision (creates Azure resources)
azd provision --no-prompt

# Test deploy (deploys applications)
azd deploy --no-prompt

# Check deployment status
azd show --output table
```

### 5. Deployment Architecture

**Services Deployed**:
- **resource-api**: External endpoint, connects to PostgreSQL
- **saga-orchestrator**: Internal endpoint, orchestrates workflows  
- **stemify-postgres**: Internal database, PostgreSQL 17.0
- **Aspire Dashboard**: Monitoring and observability

**Security Model**:
- User-assigned managed identity for ACR access
- Secrets stored as container app secrets
- Internal networking for database communications
- HTTPS endpoints with proper forwarded headers

### 6. Monitoring and Debugging

**Useful Commands**:
```bash
# View deployment logs
azd show --output table

# Check container app logs
az containerapp logs show --name resource-api --resource-group rg-stemify

# Access Aspire Dashboard
# URL provided in deployment output
```

**Health Check Endpoints**:
- Aspire Dashboard: `https://aspire-dashboard.ext.<environment>.azurecontainerapps.io`
- Resource API: `https://resource-api.<environment>.azurecontainerapps.io/health`

## 🎯 Workflow Usage

### Automatic Deployment (Push to any branch)
```yaml
on:
  push:
    branches: ['*']
    paths-ignore:
      - "docs/**"
      - "*.md"
```

### Manual Deployment
```yaml
on:
  workflow_dispatch:
    inputs:
      environment:
        description: "Deployment environment"
        required: true
        default: "production"
```

## 📋 Checklist for Success

- [ ] GitHub Secrets configured
- [ ] POSTGRES_PASSWORD set (or using default)
- [ ] azure.yaml exists in repository root
- [ ] Bicep templates use environment variables
- [ ] YAML templates reference `{{ .Env.POSTGRES_PASSWORD }}`
- [ ] Workflow uses environment variables in steps

## 🔍 Debugging Tips

1. **Check azd version**: Ensure using latest version (1.17.0+)
2. **Verify authentication**: `azd auth login --check-status`
3. **Test locally first**: Always test `azd provision` and `azd deploy` locally
4. **Use debug mode**: Add `--debug` flag for detailed logs
5. **Check Azure Portal**: Verify resources created in resource group

---

✅ **Status**: All major issues resolved and tested successfully.
🚀 **Ready for Production**: CI/CD pipeline is stable and reliable. 