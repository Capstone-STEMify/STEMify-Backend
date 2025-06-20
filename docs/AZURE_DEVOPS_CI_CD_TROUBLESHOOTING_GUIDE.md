# Azure Developer CLI CI/CD Pipeline Troubleshooting Guide

## Learning Objectives
- Understand common Azure Developer CLI (azd) deployment issues and their root causes
- Learn systematic debugging approaches for CI/CD pipeline failures
- Master parameter handling and environment configuration in Azure Container Apps deployments
- Develop skills to identify and fix naming convention conflicts between different Azure tools

## Code Context
This guide addresses the resolution of a critical deployment issue where an Azure Developer CLI (azd) based CI/CD pipeline was failing with the error: `azd environment is not available, skipping all hook registrations`. The problem involved deploying a .NET Aspire application to Azure Container Apps through GitHub Actions, where PostgreSQL password parameters were causing deployment failures due to naming convention conflicts between Aspire hosting and azd environment systems.

## Detailed Explanation

### Problem Background
When deploying modern .NET applications using Azure Developer CLI (azd) in CI/CD pipelines, developers often encounter environment configuration issues. This particular case involved a complex interaction between:

1. **Azure Container Apps** - The hosting platform for containerized applications
2. **Azure Developer CLI (azd)** - Microsoft's developer-focused deployment tool
3. **GitHub Actions** - The CI/CD platform automating the deployment
4. **PostgreSQL** - The database requiring secure password configuration

### Root Cause Analysis

#### Issue #1: Working Directory Mismatch
The `azure.yaml` configuration file was located in the repository root, but the workflow was attempting to run azd commands from a subdirectory (`src/Services/STEMify-Backend/STEMify-Backend.AppHost`). Azure Developer CLI requires the `azure.yaml` file to be in the working directory where commands execute.

**Why this happens**: azd looks for configuration files relative to the current working directory, following standard Unix/Linux conventions.

#### Issue #2: Parameter Naming Convention Conflict
The most critical issue was a naming convention conflict:
- **Aspire Hosting**: Requires parameter names with only ASCII letters, digits, and hyphens (e.g., `postgres-password`)
- **azd env set**: Cannot handle parameter names with hyphens in environment variable context

This created an impossible situation where neither naming convention would work across both systems.

#### Issue #3: Environment Initialization Sequence
The azd environment wasn't being properly initialized before attempting to set parameters, causing the "environment is not available" error.

### The Solution Strategy

#### Step 1: Correct Working Directory Configuration
```yaml
# ❌ Incorrect - Commands run in wrong directory
- name: 🏗️ Provision Infrastructure
  working-directory: src/Services/STEMify-Backend/STEMify-Backend.AppHost
  run: azd provision --no-prompt

# ✅ Correct - Commands run where azure.yaml exists
- name: 🏗️ Provision Infrastructure
  run: azd provision --no-prompt
```

**Learning Point**: Always ensure azd commands execute in the directory containing `azure.yaml`. This is fundamental to how azd discovers and loads configuration.

#### Step 2: Parameter Passing via Environment Variables
Instead of using `azd env set` (which doesn't support hyphens), we pass parameters as environment variables:

```yaml
env:
  AZURE_SUBSCRIPTION_ID: ${{ secrets.AZURE_SUBSCRIPTION_ID }}
  AZURE_CREDENTIALS: ${{ secrets.AZURE_CREDENTIALS }}
  AZURE_ENV_NAME: ${{ secrets.AZURE_ENV_NAME || 'stemify' }}
  AZURE_LOCATION: ${{ secrets.AZURE_LOCATION || 'koreacentral' }}
  # ✅ Environment variable approach bypasses azd env set limitations
  postgres-password: ${{ secrets.POSTGRES_PASSWORD }}
```

**Learning Point**: When facing tool limitations, look for alternative approaches. Environment variables often provide more flexibility than tool-specific configuration methods.

#### Step 3: Proper Environment Initialization Sequence
```yaml
- name: 🚀 Initialize azd Environment
  run: |
    # Verify azure.yaml exists
    if [ ! -f "azure.yaml" ]; then
      echo "❌ azure.yaml not found"
      exit 1
    fi
    
    # Initialize environment with proper error handling
    azd env new "$AZURE_ENV_NAME" --location "$AZURE_LOCATION" --subscription "$AZURE_SUBSCRIPTION_ID" --no-prompt || echo "Environment might already exist, continuing..."
    
    # Select the environment
    azd env select "$AZURE_ENV_NAME"
```

**Learning Point**: Always validate prerequisites before executing commands. Graceful error handling prevents pipeline failures on re-runs.

### Advanced Concepts

#### Environment Variable vs azd env set
- **Environment Variables**: Set at the process level, inherited by child processes
- **azd env set**: Stores values in azd's internal environment configuration
- **When to use which**: Use environment variables for CI/CD scenarios, azd env set for interactive development

#### Parameter Security in CI/CD
```yaml
# ✅ Secure approach
postgres-password: ${{ secrets.POSTGRES_PASSWORD }}

# ❌ Insecure approach 
postgres-password: "myplaintextpassword"
```

**Security Principle**: Never hardcode secrets in workflow files. Always use GitHub Secrets or similar secure storage mechanisms.

#### Debugging CI/CD Issues
1. **Add debug logging** to understand execution context
2. **Verify file locations** with `ls -la` commands  
3. **Check environment variables** are properly set
4. **Test locally first** before pushing to CI/CD
5. **Use `|| true`** for non-critical commands to prevent pipeline failures

## Key Takeaways
- **Tool Integration Challenges**: Different Azure tools may have conflicting requirements. Understanding these conflicts helps you choose the right approach.
- **Environment Variable Flexibility**: Environment variables often provide more flexibility than tool-specific configuration methods in CI/CD scenarios.
- **Working Directory Awareness**: Configuration-dependent tools like azd require careful attention to working directory context.
- **Systematic Debugging**: Following a structured debugging approach (verify prerequisites → check configuration → test incrementally) saves time and reduces frustration.
- **Security First**: Always use secure methods for handling sensitive information like passwords in CI/CD pipelines.

## Code Example

```yaml
name: 🚀 Deploy STEMify to Azure

on:
  push:
    branches: ['*']
    paths-ignore:
      - "docs/**"
      - "*.md"
  workflow_dispatch:
    inputs:
      environment:
        description: "Deployment environment"
        required: true
        default: "production"
        type: choice
        options:
          - production

permissions:
  contents: read

jobs:
  deploy:
    name: 🌐 Deploy to Azure
    runs-on: ubuntu-latest
    environment: ${{ github.event.inputs.environment || 'production' }}
    env:
      AZURE_SUBSCRIPTION_ID: ${{ secrets.AZURE_SUBSCRIPTION_ID }}
      AZURE_CREDENTIALS: ${{ secrets.AZURE_CREDENTIALS }}
      AZURE_ENV_NAME: ${{ secrets.AZURE_ENV_NAME || 'stemify' }}
      AZURE_LOCATION: ${{ secrets.AZURE_LOCATION || 'koreacentral' }}
      # Environment variable approach for parameter passing
      postgres-password: ${{ secrets.POSTGRES_PASSWORD }}

    steps:
    - name: 📥 Checkout Code
      uses: actions/checkout@v4

    - name: 🔧 Setup .NET
      uses: actions/setup-dotnet@v4
      with:
        dotnet-version: '8.0.x'

    - name: 📦 Install Azure Developer CLI
      uses: Azure/setup-azd@v2.1.0

    - name: 🛠️ Install .NET Aspire Workload
      run: dotnet workload install aspire

    - name: 🔐 Log in with Azure (Client Credentials)
      if: ${{ env.AZURE_CREDENTIALS != '' }}
      run: |
        CLIENT_ID=$(echo '${{ secrets.AZURE_CREDENTIALS }}' | jq -r .clientId)
        CLIENT_SECRET=$(echo '${{ secrets.AZURE_CREDENTIALS }}' | jq -r .clientSecret)
        TENANT_ID=$(echo '${{ secrets.AZURE_CREDENTIALS }}' | jq -r .tenantId)
        
        echo "::add-mask::$CLIENT_SECRET"
        azd auth login \
          --client-id "$CLIENT_ID" \
          --client-secret "$CLIENT_SECRET" \
          --tenant-id "$TENANT_ID"

    - name: 🚀 Initialize azd Environment
      run: |
        echo "🔧 Initializing azd environment..."
        echo "📂 Current directory: $(pwd)"
        echo "📋 Listing files:"
        ls -la
        
        # Check if azure.yaml exists
        if [ ! -f "azure.yaml" ]; then
          echo "❌ azure.yaml not found in current directory"
          find . -name "azure.yaml" -type f
          exit 1
        fi
        
        # Initialize azd environment with error handling
        azd env new "$AZURE_ENV_NAME" --location "$AZURE_LOCATION" --subscription "$AZURE_SUBSCRIPTION_ID" --no-prompt || echo "Environment might already exist, continuing..."
        
        # Select the environment to use
        azd env select "$AZURE_ENV_NAME"
        
        echo "✅ azd environment initialized successfully"

    - name: 🏗️ Provision Infrastructure
      run: |
        echo "🚀 Starting infrastructure provisioning..."
        echo "🔒 Using postgres-password from environment variable"
        azd provision --no-prompt --debug

    - name: 🚀 Deploy Application
      run: |
        echo "📦 Deploying application..."
        azd deploy --no-prompt

    - name: 📊 Get Deployment Info
      run: |
        echo "🎉 Deployment completed successfully!"
        azd show --output table || true
```

This example demonstrates a robust CI/CD pipeline that handles common azd deployment issues through proper environment configuration, working directory management, and secure parameter passing. 