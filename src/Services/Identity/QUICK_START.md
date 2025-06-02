# 🚀 STEMify Identity - Quick Start Guide

## 📋 Checklist Test

### ✅ Step 1: Start Services

**Option A: Aspire Mode (Recommended)**
```bash
cd src/Services/STEMify-Backend/STEMify-Backend.AppHost
dotnet run
```

**Option B: Standalone Mode**
```bash
.\run-identity.ps1 standalone start
```

### ✅ Step 2: Verify Services Running

**Aspire Dashboard**: https://localhost:17243/login
**Identity Service**: https://localhost:7001
**Swagger UI**: https://localhost:7001/swagger

### ✅ Step 3: Test with Postman

#### 🔐 Test 1: Discovery Endpoint
```http
GET https://localhost:7001/.well-known/openid-configuration
```

**Expected**: OpenID configuration JSON

#### 🔐 Test 2: Client Credentials Flow
```http
POST https://localhost:7131/connect/token
Content-Type: application/x-www-form-urlencoded

grant_type=client_credentials
&client_id=stemify-api-client
&client_secret=stemify-api-secret-key-2024
&scope=api
```

**Expected**: 
```json
{
  "access_token": "eyJ...",
  "token_type": "Bearer",
  "expires_in": 3600,
  "scope": "api"
}
```

#### 🔐 Test 3: User Info (using token from Test 2)
```http
GET https://localhost:7001/connect/userinfo
Authorization: Bearer {access_token}
```

**Expected**: User claims JSON

#### 🔐 Test 4: Authorization Code Flow (Browser)
```
https://localhost:7001/connect/authorize?response_type=code&client_id=stemify-web-client&redirect_uri=https://localhost:7000/authentication/login-callback&scope=openid%20profile%20email%20api&state=abc123&code_challenge=E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM&code_challenge_method=S256
```

**Test Users:**
- `admin@stemify.local` / `Admin123!`
- `teacher@stemify.local` / `Teacher123!`
- `student@stemify.local` / `Student123!`

## 🐛 Troubleshooting

### Problem: Database connection errors
**Solution**: 
```bash
# Stop all containers
docker stop $(docker ps -aq)
docker rm $(docker ps -aq)

# Restart
.\run-identity.ps1 aspire start
```

### Problem: Port conflicts
**Check ports:**
- 5432: PostgreSQL
- 7131: Identity Service  
- 8080: pgAdmin
- 17243: Aspire Dashboard

### Problem: SSL Certificate errors in Postman
**Solution**: Disable SSL verification in Postman settings

## 📊 Expected Results

### ✅ Success Indicators:
- [ ] Aspire Dashboard shows all services green
- [ ] Discovery endpoint returns valid JSON
- [ ] Client credentials flow returns access token
- [ ] User info endpoint returns user data
- [ ] Login page loads properly
- [ ] Database has OpenIddict tables

### ❌ Common Issues:
- Database connection timeouts → Wait longer for PostgreSQL startup
- SSL errors → Use HTTP or disable SSL verification
- Token validation failures → Check client credentials
- Login redirect loops → Verify redirect URIs match

## 🎯 Quick Postman Collection

Import this collection into Postman:

```json
{
  "info": {
    "name": "STEMify Identity Tests",
    "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
  },
  "item": [
    {
      "name": "Discovery",
      "request": {
        "method": "GET",
        "header": [],
        "url": {
          "raw": "{{base_url}}/.well-known/openid-configuration",
          "host": ["{{base_url}}"],
          "path": [".well-known", "openid-configuration"]
        }
      }
    },
    {
      "name": "Client Credentials Token",
      "request": {
        "method": "POST",
        "header": [
          {
            "key": "Content-Type",
            "value": "application/x-www-form-urlencoded"
          }
        ],
        "body": {
          "mode": "urlencoded",
          "urlencoded": [
            {"key": "grant_type", "value": "client_credentials"},
            {"key": "client_id", "value": "stemify-api-client"},
            {"key": "client_secret", "value": "stemify-api-secret-key-2024"},
            {"key": "scope", "value": "api"}
          ]
        },
        "url": {
          "raw": "{{base_url}}/connect/token",
          "host": ["{{base_url}}"],
          "path": ["connect", "token"]
        }
      }
    },
    {
      "name": "UserInfo",
      "request": {
        "method": "GET",
        "header": [
          {
            "key": "Authorization",
            "value": "Bearer {{access_token}}"
          }
        ],
        "url": {
          "raw": "{{base_url}}/connect/userinfo",
          "host": ["{{base_url}}"],
          "path": ["connect", "userinfo"]
        }
      }
    }
  ],
  "variable": [
    {
      "key": "base_url",
      "value": "https://localhost:7001"
    },
    {
      "key": "access_token",
      "value": ""
    }
  ]
}
```

## 🎉 Success!

Nếu tất cả test cases pass, bạn đã có:
- ✅ Working OpenIddict Identity Server
- ✅ PostgreSQL database with proper migrations
- ✅ OAuth 2.0 / OpenID Connect flows
- ✅ Multiple deployment modes (Aspire/Standalone/Production)
- ✅ Production-ready microservice architecture

**Next Steps:**
1. Integrate with your frontend application
2. Add custom claims and user properties  
3. Configure production certificates
4. Set up monitoring and logging
5. Deploy to cloud environment 