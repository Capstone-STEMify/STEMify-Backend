# PostgreSQL Environment Variables in Azure CI/CD Pipelines

## Learning Objectives
- Understand the difference between secured parameters and environment variables in Azure deployments
- Learn how to implement secure password handling in CI/CD environments  
- Master the concept of non-interactive deployment patterns
- Understand Azure Container Apps configuration with dynamic values
- Learn troubleshooting techniques for CI/CD pipeline failures

## Code Context

This learning material focuses on a critical fix implemented to resolve PostgreSQL password handling issues in Azure CI/CD pipelines. The problem occurred when using Azure Developer CLI (azd) with secured parameters that triggered interactive prompts in automated environments, causing deployment failures.

## Detailed Explanation

### The Problem: Interactive Prompts in Non-Interactive Environments

When deploying applications to Azure using CI/CD pipelines, we often need to handle sensitive information like database passwords. Initially, the common approach was to use Bicep's `@secure()` parameter decorator:

```bicep
@secure()
param postgresPassword string
```

**Why this approach failed in CI/CD:**
- CI/CD environments are "headless" - no human interaction possible
- Azure Developer CLI tries to prompt for missing secure parameters
- Results in `survey.Password` crash when no terminal input available
- Pipeline fails with cryptic error messages

Think of it like trying to ask someone a question in an empty room - there's no one there to answer!

### The Solution: Environment Variable Pattern

The fix involved shifting from interactive parameter collection to environment variable injection:

```yaml
# In Container App template
secrets:
  - name: postgres-password
    value: {{ .Env.POSTGRES_PASSWORD }}
```

```yaml
# In GitHub Workflow
env:
  POSTGRES_PASSWORD: ${{ secrets.POSTGRES_PASSWORD || 'SecurePassword123!' }}
```

**Why this works better:**
1. **Predictable**: Environment variables are set before deployment starts
2. **Secure**: GitHub Secrets are encrypted and only accessible during workflow execution
3. **Flexible**: Supports fallback values for development environments
4. **Non-interactive**: No prompts needed during deployment

### Implementation Architecture

```mermaid
graph TB
    A[GitHub Secrets] --> B[Workflow Environment]
    B --> C[azd provision/deploy]
    C --> D[Template Processing]
    D --> E[Container App Secrets]
    E --> F[Application Runtime]
    
    style A fill:#ff9999
    style E fill:#99ff99
    style F fill:#9999ff
```

**Flow Explanation:**
1. **GitHub Secrets**: Encrypted storage for sensitive values
2. **Workflow Environment**: Variables available to all workflow steps
3. **azd Commands**: Process templates with environment context
4. **Template Processing**: Replace `{{ .Env.POSTGRES_PASSWORD }}` with actual value
5. **Container App Secrets**: Secure storage within Azure infrastructure
6. **Application Runtime**: Apps access secrets via environment variables

### Key Code Changes

**Before (Problematic)**:
```bicep
// main.bicep - CAUSED INTERACTIVE PROMPTS
@secure()
param postgresPassword string

// Used in resources
postgresPassword: postgresPassword
```

**After (Fixed)**:
```yaml
# Container template - USES ENVIRONMENT VARIABLES
secrets:
  - name: connectionstrings--stemifyidentity
    value: Host=stemify-postgres;Port=5432;Username=postgres;Password={{ .Env.POSTGRES_PASSWORD }};Database=stemifyidentity
```

**Alternative Approaches Considered:**

1. **Azure Key Vault**: More complex, requires additional setup
2. **Bicep Parameter Files**: Still requires secure parameter handling
3. **Hardcoded Values**: Insecure, not recommended for production

### Security Considerations

**Environment Variable Security:**
- ✅ Encrypted in GitHub Secrets
- ✅ Masked in workflow logs  
- ✅ Only available during workflow execution
- ✅ Can be rotated independently

**Best Practices Applied:**
1. **Principle of Least Privilege**: Only necessary secrets exposed
2. **Separation of Concerns**: Secrets management separate from application logic
3. **Fallback Patterns**: Default values for development scenarios
4. **Audit Trail**: GitHub tracks secret usage and modifications

### Testing and Validation

**Local Testing Process:**
```powershell
# 1. Set environment variable
$env:POSTGRES_PASSWORD="SecurePassword123!"

# 2. Test infrastructure provisioning
azd provision --no-prompt --debug

# 3. Test application deployment  
azd deploy --no-prompt --debug

# 4. Verify deployment success
azd show --output table
```

**Success Metrics Achieved:**
- ✅ Provision time: ~1 minute 19 seconds
- ✅ Deploy time: ~5 minutes 47 seconds
- ✅ Zero interactive prompts
- ✅ All services operational

## Key Takeaways

- **Environment variables are more CI/CD friendly than secured parameters** for Azure deployments
- **Always test deployment pipelines locally first** before pushing to CI/CD
- **Fallback values in workflows** provide flexibility for different environments  
- **Template interpolation** (`{{ .Env.VAR }}`) allows dynamic configuration
- **Proper secret management** balances security with operational efficiency
- **Debug logging** is crucial for troubleshooting deployment issues
- **Non-interactive deployment patterns** are essential for automated systems

## Code Example

```yaml
# Complete GitHub Workflow Implementation
name: 🚀 Deploy STEMify to Azure

on:
  push:
    branches: ['*']
  workflow_dispatch:
    inputs:
      environment:
        description: "Deployment environment"
        default: "production"

env:
  AZURE_SUBSCRIPTION_ID: ${{ secrets.AZURE_SUBSCRIPTION_ID }}
  AZURE_CREDENTIALS: ${{ secrets.AZURE_CREDENTIALS }}
  # The key fix: Environment variable instead of secured parameter
  POSTGRES_PASSWORD: ${{ secrets.POSTGRES_PASSWORD || 'SecurePassword123!' }}

steps:
  - name: 📥 Checkout Code
    uses: actions/checkout@v4
    
  - name: 🔐 Azure Authentication
    run: |
      CLIENT_ID=$(echo '${{ secrets.AZURE_CREDENTIALS }}' | jq -r .clientId)
      CLIENT_SECRET=$(echo '${{ secrets.AZURE_CREDENTIALS }}' | jq -r .clientSecret)
      TENANT_ID=$(echo '${{ secrets.AZURE_CREDENTIALS }}' | jq -r .tenantId)
      
      azd auth login \
        --client-id "$CLIENT_ID" \
        --client-secret "$CLIENT_SECRET" \
        --tenant-id "$TENANT_ID"
        
  - name: 🏗️ Deploy Infrastructure
    run: |
      azd provision --no-prompt
      azd deploy --no-prompt
```

This implementation demonstrates how proper environment variable handling creates robust, secure, and maintainable CI/CD pipelines for cloud deployments. 