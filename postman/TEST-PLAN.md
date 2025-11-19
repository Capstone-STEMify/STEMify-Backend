# HYBRID IDENTITY SERVICE TEST PLAN
**STEMify Backend - Identity Service Integration & E2E Testing**

**Version**: 1.0
**Date**: 2025-11-07
**Test Framework**: Postman + Newman (E2E) + ISTQB Test Cases (Detailed)
**Authentication**: OpenID Connect (OIDC) + PKCE Flow

---

## 📋 TABLE OF CONTENTS

- [PHẦN A - Executive Summary](#phần-a---executive-summary)
- [PHẦN B - Layer 1: Integration & E2E Test Strategy](#phần-b---layer-1-integration--e2e-test-strategy)
- [PHẦN C - Layer 2: ISTQB Detailed Test Cases](#phần-c---layer-2-istqb-detailed-test-cases)
- [PHẦN D - Traceability Mapping Table](#phần-d---traceability-mapping-table)

---

## PHẦN A - EXECUTIVE SUMMARY

### Why 2-Layer Test Model?

Chiến lược kiểm thử Identity Service của STEMify sử dụng **2-Layer Test Model** để đạt được sự cân bằng giữa coverage, maintainability và automation:

#### **Layer 1: Integration & E2E Test Strategy**
- **Mục đích**: Kiểm thử các luồng nghiệp vụ end-to-end quan trọng (critical user journeys)
- **Phạm vi**: OAuth2/OIDC flows, PKCE authorization, token lifecycle, user registration workflows
- **Công cụ**: Postman Collections + Newman CLI
- **Automation**: Fully automated, CI/CD ready
- **Đặc điểm**:
  - Fast feedback (scenario-based)
  - Business-flow oriented
  - Automated token refresh & cleanup
  - Real-world user journey simulation

#### **Layer 2: ISTQB Detailed Test Cases**
- **Mục đích**: Kiểm thử chi tiết từng API endpoint với positive/negative/security test cases
- **Phạm vi**: 200+ test cases covering all API endpoints, edge cases, validation rules
- **Chuẩn**: ISTQB/QA standard format (TC001-TCxxx)
- **Automation**: Postman assertions + Newman reports
- **Đặc điểm**:
  - Comprehensive coverage
  - Audit/compliance ready
  - Traceability to requirements
  - Suitable for regulatory review, academic submission, QA reports

### Benefits of Hybrid Approach

| Aspect | Layer 1 (E2E) | Layer 2 (ISTQB) |
|--------|---------------|-----------------|
| **Coverage** | Critical paths (20%) | All scenarios (100%) |
| **Execution Time** | Fast (5-10 min) | Comprehensive (30-60 min) |
| **Maintenance** | Low (stable flows) | Medium (detailed assertions) |
| **Failure Detection** | Business impact | Specific defects |
| **Documentation** | Developer-friendly | Auditor-friendly |
| **CI/CD** | Every commit | Nightly/Release |

### Test Execution Strategy

```
┌─────────────────────────────────────────────────────────────┐
│                    CI/CD Pipeline                            │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  Pull Request → Layer 1 (E2E Smoke)     [5-10 min]         │
│       ↓                                                      │
│  Merge to Dev → Layer 2 (Full ISTQB)    [30-60 min]       │
│       ↓                                                      │
│  Nightly Build → Both Layers + Reports                      │
│       ↓                                                      │
│  Release → Full Regression + Performance Tests              │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

---

## PHẦN B - LAYER 1: INTEGRATION & E2E TEST STRATEGY

### Overview

Layer 1 focuses on **critical user journeys** and **OAuth2/OIDC integration testing** with PKCE (Proof Key for Code Exchange) for secure authorization code flow.

### Test Environment Setup

#### Prerequisites
- Identity.API running at `https://localhost:7131`
- Identity.Web running at `https://localhost:5248`
- PostgreSQL database seeded with test data
- Google OAuth credentials configured (optional for external auth tests)
- Postman Desktop or Newman CLI

#### Environment Variables

```javascript
{
  "client_id": "postman-client",
  "client_secret": "postman-secret",
  "identity_base_url": "https://localhost:5248",
  "protected_api_url": "https://localhost:7131",
  "scopes": "openid profile email roles",
  "redirect_uri": "https://oauth.pstmn.io/v1/callback",
  "access_token": "",
  "refresh_token": "",
  "auth_code": "",
  "code_verifier": "",
  "code_challenge": "",
  "test_user_id": "",
  "verification_code": ""
}
```

### E2E Test Scenarios (Folder Structure)

#### **Folder 10: Register & Verify**
**Purpose**: Test user registration and email verification flow

**Scenarios**:
- **E2E-REG-001**: Register new student account with valid data
- **E2E-REG-002**: Register new teacher account with valid data
- **E2E-REG-003**: Verify email with confirmation token
- **E2E-REG-004**: Resend email confirmation
- **E2E-REG-005**: Register with duplicate email (negative)
- **E2E-REG-006**: Register with invalid password (negative)

**Key Flows**:
```
1. POST /account/register
   → Body: { email, userName, password, userType, ... }
   → Assert: 302 Redirect to email confirmation sent page
   → Save: test_user_id to environment

2. GET /account/confirmemail?userId={{test_user_id}}&token={{verification_code}}
   → Assert: 200 OK, email confirmed
   → Verify: User status changed to Active
```

**Automation Notes**:
- Generate unique email with `{{$timestamp}}` to avoid duplicates
- Verification code can be obtained from:
  - Email service (if configured)
  - Database query (for automated tests)
  - Manual copy from logs (for manual tests)

---

#### **Folder 20: Auth (OAuth2/OIDC + PKCE)**
**Purpose**: Test OAuth2 Authorization Code Flow with PKCE and token management

**Scenarios**:
- **E2E-AUTH-001**: Password grant flow (direct login)
- **E2E-AUTH-002**: Authorization code flow without PKCE
- **E2E-AUTH-003**: Authorization code flow with PKCE (recommended)
- **E2E-AUTH-004**: Token refresh flow
- **E2E-AUTH-005**: Token introspection
- **E2E-AUTH-006**: Client credentials flow (service-to-service)
- **E2E-AUTH-007**: Invalid credentials (negative)
- **E2E-AUTH-008**: Expired token handling (negative)

**Key Flow: Authorization Code + PKCE** (E2E-AUTH-003):

```
┌─────────────────────────────────────────────────────────────────┐
│ Step 1: Generate PKCE Challenge (Pre-request Script)            │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  const verifier = base64UrlEncode(randomBytes(32));            │
│  const challenge = base64UrlEncode(sha256(verifier));          │
│  pm.environment.set("code_verifier", verifier);                │
│  pm.environment.set("code_challenge", challenge);              │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│ Step 2: Request Authorization Code (Manual Browser Step)        │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  GET /connect/authorize                                         │
│    ?client_id={{client_id}}                                    │
│    &redirect_uri={{redirect_uri}}                              │
│    &response_type=code                                          │
│    &scope={{scopes}}                                           │
│    &code_challenge={{code_challenge}}                          │
│    &code_challenge_method=S256                                  │
│    &state={{$randomUUID}}                                      │
│                                                                  │
│  → User logs in                                                 │
│  → Redirect: https://oauth.pstmn.io/v1/callback?code=ABC123   │
│  → Copy 'code' parameter to environment var 'auth_code'        │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│ Step 3: Exchange Code for Tokens (Automated)                    │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  POST /connect/token                                            │
│  Content-Type: application/x-www-form-urlencoded               │
│                                                                  │
│  Body:                                                          │
│    grant_type=authorization_code                               │
│    code={{auth_code}}                                          │
│    redirect_uri={{redirect_uri}}                               │
│    client_id={{client_id}}                                     │
│    client_secret={{client_secret}}                             │
│    code_verifier={{code_verifier}}                             │
│                                                                  │
│  Response:                                                      │
│  {                                                              │
│    "access_token": "eyJhbGc...",                               │
│    "refresh_token": "Bq8xT...",                                │
│    "id_token": "eyJhbGc...",                                   │
│    "token_type": "Bearer",                                     │
│    "expires_in": 3600,                                         │
│    "scope": "openid profile email roles"                       │
│  }                                                              │
│                                                                  │
│  Test Assertions:                                               │
│    ✓ Status code is 200                                        │
│    ✓ Response has access_token                                 │
│    ✓ Response has refresh_token                                │
│    ✓ Response has id_token (OpenID)                            │
│    ✓ token_type is "Bearer"                                    │
│    ✓ expires_in > 0                                            │
│                                                                  │
│  Auto-save to environment:                                      │
│    pm.environment.set("access_token", jsonData.access_token);  │
│    pm.environment.set("refresh_token", jsonData.refresh_token);│
│    pm.environment.set("id_token", jsonData.id_token);          │
│    pm.environment.set("token_expiry", Date.now() + 3600*1000);│
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

**Token Refresh Flow** (E2E-AUTH-004):
```javascript
// Pre-request Script (Auto-refresh)
const tokenExpiry = pm.environment.get("token_expiry");
const refreshToken = pm.environment.get("refresh_token");

if (tokenExpiry && Date.now() >= tokenExpiry && refreshToken) {
    pm.sendRequest({
        url: pm.environment.get("identity_base_url") + "/connect/token",
        method: 'POST',
        header: { 'Content-Type': 'application/x-www-form-urlencoded' },
        body: {
            mode: 'urlencoded',
            urlencoded: [
                {key: 'grant_type', value: 'refresh_token'},
                {key: 'refresh_token', value: refreshToken},
                {key: 'client_id', value: pm.environment.get("client_id")},
                {key: 'client_secret', value: pm.environment.get("client_secret")}
            ]
        }
    }, function (err, response) {
        if (!err && response.code === 200) {
            const jsonData = response.json();
            pm.environment.set("access_token", jsonData.access_token);
            pm.environment.set("token_expiry", Date.now() + jsonData.expires_in*1000);
            console.log("✓ Token auto-refreshed");
        }
    });
}
```

**Security Tests** (Negative):
- **E2E-AUTH-NEG-001**: Authorization code without PKCE (should fail if required)
- **E2E-AUTH-NEG-002**: Invalid code_verifier (PKCE mismatch)
- **E2E-AUTH-NEG-003**: Reuse authorization code (should be single-use)
- **E2E-AUTH-NEG-004**: Expired authorization code
- **E2E-AUTH-NEG-005**: Invalid client credentials

---

#### **Folder 30: Protected API**
**Purpose**: Test authenticated API endpoints with valid tokens

**Scenarios**:
- **E2E-API-001**: Get current user info (/api/user/me)
- **E2E-API-002**: Get user by ID (Admin)
- **E2E-API-003**: Create student profile
- **E2E-API-004**: Update student profile
- **E2E-API-005**: Get student profile completion status
- **E2E-API-006**: Create teacher profile
- **E2E-API-007**: Update teacher specialization
- **E2E-API-008**: Get all users (Admin only)
- **E2E-API-009**: Search users by filters

**Sample Request**:
```http
GET {{protected_api_url}}/api/user/me
Authorization: Bearer {{access_token}}
Content-Type: application/json

Test Script:
pm.test("Status code is 200", function () {
    pm.response.to.have.status(200);
});

pm.test("Response contains user data", function () {
    var jsonData = pm.response.json();
    pm.expect(jsonData).to.have.property('id');
    pm.expect(jsonData).to.have.property('email');
    pm.expect(jsonData).to.have.property('firstName');
    pm.expect(jsonData).to.have.property('lastName');
    pm.expect(jsonData).to.have.property('role');
});

pm.test("No sensitive data exposed", function () {
    var responseBody = pm.response.text();
    pm.expect(responseBody).to.not.include('password');
    pm.expect(responseBody).to.not.include('passwordHash');
});
```

---

#### **Folder 40: Negative & Edge Cases**
**Purpose**: Test error handling, validation, and security boundaries

**Scenarios**:

**Authorization & Authentication**:
- **E2E-NEG-001**: Access protected endpoint without token → 401
- **E2E-NEG-002**: Access protected endpoint with expired token → 401
- **E2E-NEG-003**: Access protected endpoint with invalid token → 401
- **E2E-NEG-004**: Access admin endpoint with student token → 403
- **E2E-NEG-005**: Access teacher endpoint with student token → 403

**Validation**:
- **E2E-NEG-006**: Create user with invalid email format → 400
- **E2E-NEG-007**: Create user with weak password → 400
- **E2E-NEG-008**: Create user with duplicate email → 400
- **E2E-NEG-009**: Update user with invalid data → 400
- **E2E-NEG-010**: Create student with age < 16 → 400
- **E2E-NEG-011**: Create student with future birth date → 400

**Resource Not Found**:
- **E2E-NEG-012**: Get user by non-existent ID → 404
- **E2E-NEG-013**: Update non-existent user → 404
- **E2E-NEG-014**: Delete non-existent user → 404

**Business Logic**:
- **E2E-NEG-015**: Login with unconfirmed email → 400
- **E2E-NEG-016**: Login with disabled account → 400
- **E2E-NEG-017**: Login with deleted account → 400
- **E2E-NEG-018**: Change password with mismatched confirmation → 400

**Sample Negative Test**:
```http
GET {{protected_api_url}}/api/user/me
Authorization: Bearer invalid_token_xyz

Test Script:
pm.test("Status code is 401", function () {
    pm.response.to.have.status(401);
});

pm.test("WWW-Authenticate header present", function () {
    pm.response.to.have.header("WWW-Authenticate");
});

pm.test("No user data leaked", function () {
    var body = pm.response.text();
    pm.expect(body).to.not.include('@');  // No email leaked
    pm.expect(body.length).to.be.below(500);  // Short error message
});
```

---

#### **Folder 90: Cleanup**
**Purpose**: Clean up test data after test execution

**Scenarios**:
- **E2E-CLEANUP-001**: Delete test users created during test run
- **E2E-CLEANUP-002**: Revoke test tokens
- **E2E-CLEANUP-003**: Clean up test student profiles
- **E2E-CLEANUP-004**: Clean up test teacher profiles
- **E2E-CLEANUP-005**: Reset database to initial state (optional)

**Cleanup Script (Idempotent)**:
```javascript
// Accept 200/204/404 as success (idempotent cleanup)
pm.test("Cleanup successful (200/204/404)", function () {
    pm.expect(pm.response.code).to.be.oneOf([200, 204, 404]);
});

// Log cleanup result
if (pm.response.code === 404) {
    console.log("⚠ Resource already deleted or not found");
} else {
    console.log("✓ Resource successfully deleted");
}

// Clear environment tokens after cleanup
if (pm.request.url.toString().includes("revoke")) {
    pm.environment.unset("access_token");
    pm.environment.unset("refresh_token");
    console.log("✓ Tokens cleared from environment");
}
```

**Cleanup Requests**:
```http
# 1. Delete test user
DELETE {{protected_api_url}}/api/user/{{test_user_id}}
Authorization: Bearer {{admin_access_token}}

# 2. Revoke refresh token (if endpoint available)
POST {{identity_base_url}}/connect/revoke
Content-Type: application/x-www-form-urlencoded

token={{refresh_token}}&client_id={{client_id}}&client_secret={{client_secret}}

# 3. Logout
GET {{identity_base_url}}/connect/logout
```

---

### Usage Instructions

#### Manual Execution (Postman Desktop)

1. **Import Collection & Environment**:
   ```
   - File → Import → postman/Identity.postman_collection.json
   - Environment → Import → postman/environments/local.postman_environment.json
   ```

2. **Set Environment Variables** (if needed):
   - `client_id`, `identity_base_url`, `protected_api_url`, `scopes`

3. **Execute Test Scenarios**:
   ```
   Step 1: Run folder "10-Register & Verify" to create test user
           → Obtain verification_code from email/logs/database

   Step 2: In folder "20-Auth", open request
           "TC005 – Auth code flow + PKCE – [POS] (manual code capture)"
           → Copy URL to browser
           → Log in with test user
           → Copy 'code' from redirect URL
           → Paste to environment var 'auth_code'

   Step 3: Run "TC005b – Exchange code for tokens – [POS]"
           → Populates access_token/refresh_token automatically

   Step 4: Run folder "30-Protected API" to test authenticated endpoints

   Step 5: Run folder "40-Negative & Edge Cases" to test error handling

   Step 6: Run folder "90-Cleanup" to remove test data
   ```

4. **View Results**:
   - Postman Console: Detailed logs and assertions
   - Collection Runner: Summary of pass/fail for all tests

---

#### Automated Execution (Newman CLI)

**Installation**:
```bash
npm install -g newman newman-reporter-htmlextra
```

**Run All Tests**:
```bash
newman run postman/Identity.postman_collection.json \
  -e postman/environments/local.postman_environment.json \
  -r cli,htmlextra,junit,json \
  --reporter-htmlextra-export reports/identity-test-report.html \
  --reporter-junit-export reports/junit.xml \
  --reporter-json-export reports/results.json \
  --bail \
  --color on
```

**Run Specific Folder**:
```bash
# Run only Auth tests
newman run postman/Identity.postman_collection.json \
  -e postman/environments/local.postman_environment.json \
  --folder "20-Auth"

# Run only Negative tests
newman run postman/Identity.postman_collection.json \
  -e postman/environments/local.postman_environment.json \
  --folder "40-Negative & Edge Cases"
```

**CI/CD Integration** (GitHub Actions):
```yaml
name: Identity Service E2E Tests

on:
  push:
    branches: [ dev, main ]
  pull_request:
    branches: [ dev ]

jobs:
  e2e-tests:
    runs-on: ubuntu-latest

    services:
      postgres:
        image: postgres:15
        env:
          POSTGRES_DB: STEMifyIdentity
          POSTGRES_USER: postgres
          POSTGRES_PASSWORD: 12345
        options: >-
          --health-cmd pg_isready
          --health-interval 10s
          --health-timeout 5s
          --health-retries 5

    steps:
    - uses: actions/checkout@v3

    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'

    - name: Start Identity Services
      run: |
        dotnet run --project src/Services/Identity/Identity.API &
        dotnet run --project src/Services/Identity/Identity.Web &
        sleep 30

    - name: Install Newman
      run: npm install -g newman newman-reporter-htmlextra

    - name: Run E2E Tests
      run: |
        newman run postman/Identity.postman_collection.json \
          -e postman/environments/ci.postman_environment.json \
          --reporters cli,htmlextra,junit \
          --reporter-htmlextra-export reports/e2e-report.html \
          --reporter-junit-export reports/junit.xml \
          --bail

    - name: Upload Test Results
      if: always()
      uses: actions/upload-artifact@v3
      with:
        name: e2e-test-results
        path: reports/

    - name: Publish Test Report
      uses: dorny/test-reporter@v1
      if: always()
      with:
        name: E2E Test Results
        path: reports/junit.xml
        reporter: java-junit
```

---

### Technical Notes

#### PKCE Implementation Details

**Code Verifier Generation**:
```javascript
// Generate 32-byte random string, base64url-encoded
function generateCodeVerifier() {
    const randomBytes = CryptoJS.lib.WordArray.random(32);
    return base64UrlEncode(randomBytes);
}

function base64UrlEncode(wordArray) {
    const base64 = CryptoJS.enc.Base64.stringify(wordArray);
    return base64
        .replace(/\+/g, '-')
        .replace(/\//g, '_')
        .replace(/=/g, '');
}
```

**Code Challenge Generation (S256)**:
```javascript
// SHA-256 hash of code_verifier, base64url-encoded
function generateCodeChallenge(verifier) {
    const hash = CryptoJS.SHA256(verifier);
    return base64UrlEncode(hash);
}
```

**Why PKCE?**
- Prevents authorization code interception attacks
- Required for public clients (SPAs, mobile apps)
- Recommended even for confidential clients
- Standard: RFC 7636

#### Token Refresh Strategy

**Pre-request Script (Collection Level)**:
```javascript
// Auto-refresh token if expired (runs before every request)
const currentToken = pm.environment.get("access_token");
const tokenExpiry = pm.environment.get("token_expiry");
const refreshToken = pm.environment.get("refresh_token");

// Only refresh if:
// 1. Token exists
// 2. Token is expired or will expire in next 60 seconds
// 3. Refresh token available
// 4. Not already in token endpoint (prevent infinite loop)

const now = Date.now();
const isExpired = tokenExpiry && (now >= tokenExpiry - 60000);
const isNotTokenEndpoint = !pm.request.url.toString().includes("/connect/token");

if (currentToken && isExpired && refreshToken && isNotTokenEndpoint) {
    console.log("🔄 Token expired, refreshing...");

    pm.sendRequest({
        url: pm.environment.get("identity_base_url") + "/connect/token",
        method: 'POST',
        header: {
            'Content-Type': 'application/x-www-form-urlencoded'
        },
        body: {
            mode: 'urlencoded',
            urlencoded: [
                {key: 'grant_type', value: 'refresh_token'},
                {key: 'refresh_token', value: refreshToken},
                {key: 'client_id', value: pm.environment.get("client_id")},
                {key: 'client_secret', value: pm.environment.get("client_secret")}
            ]
        }
    }, function (err, response) {
        if (!err && response.code === 200) {
            const jsonData = response.json();
            pm.environment.set("access_token", jsonData.access_token);
            pm.environment.set("token_expiry", Date.now() + jsonData.expires_in*1000);
            if (jsonData.refresh_token) {
                pm.environment.set("refresh_token", jsonData.refresh_token);
            }
            console.log("✓ Token successfully refreshed");
        } else {
            console.error("✗ Token refresh failed:", err || response.code);
        }
    });
}
```

#### Cleanup Strategy (Idempotent)

**Why Idempotent Cleanup?**
- Tests may fail mid-execution, leaving partial data
- Re-running tests should not fail due to existing test data
- Cleanup should succeed whether resources exist or not

**Implementation**:
```javascript
// Accept multiple status codes as success
pm.test("Cleanup successful", function () {
    const validCodes = [200, 204, 404];
    pm.expect(pm.response.code).to.be.oneOf(validCodes);
});

// Log different outcomes
switch(pm.response.code) {
    case 200:
    case 204:
        console.log("✓ Resource deleted successfully");
        break;
    case 404:
        console.log("⚠ Resource not found (already deleted or never existed)");
        break;
    default:
        console.error("✗ Unexpected status:", pm.response.code);
}
```

---

### Key Features

✅ **Auto Token Refresh**: Collection pre-request script automatically refreshes tokens using `refresh_token` when expired
✅ **PKCE Security**: Code verifier/challenge generated per run in Auth folder
✅ **Idempotent Cleanup**: Accepts `200/204/404` status codes for cleanup operations
✅ **Environment Isolation**: Separate environments for local/dev/staging/production
✅ **Comprehensive Coverage**: Positive, negative, security, and edge case scenarios
✅ **CI/CD Ready**: Newman CLI integration with JUnit/HTML reports
✅ **Audit Trail**: Detailed logging and traceability for compliance

---

## PHẦN C - LAYER 2: ISTQB DETAILED TEST CASES

### Overview

Layer 2 provides comprehensive test coverage with ISTQB-standard test cases for all Identity Service endpoints. Each test case includes detailed preconditions, test steps, test data, expected results, and traceability to requirements.

### Test Case Format

```yaml
Test Case ID: TCxxx
Module: [Module Name]
Priority: High/Medium/Low
Test Type: Positive/Negative/Security/Performance
HTTP Method: GET/POST/PUT/PATCH/DELETE
Endpoint: /api/path

Preconditions:
  - [List of conditions that must be true before test execution]

Test Steps:
  1. [Step-by-step instructions]
  2. [Each step should be clear and actionable]
  3. [Include both setup and verification steps]

Test Data:
  [Input data, request body, query parameters]

Expected Result:
  - [Status code]
  - [Response format]
  - [Data validation rules]
  - [Side effects in database]

Actual Result: [To be filled after execution]
Status: [Pass/Fail/Blocked]
```

---

## MODULE 1: AUTHENTICATION & AUTHORIZATION (TC001-TC020)

### TC001_GetToken_WithValidCredentials_ShouldReturnOk
```yaml
Test Case ID: TC001
Module: Authentication & Authorization
Priority: High
Test Type: Positive
HTTP Method: POST
Endpoint: /connect/token

Preconditions:
  - Admin user exists in database
  - User email: admin@stemify.com
  - User password: Admin@123
  - User status is Active
  - Email is confirmed

Test Steps:
  1. Send POST request to /connect/token
  2. Use grant_type=password
  3. Provide valid admin credentials
  4. Request scopes: openid, profile, email, roles
  5. Verify response contains all required tokens

Test Data:
  grant_type: password
  username: admin@stemify.com
  password: Admin@123
  scope: openid profile email roles
  client_id: postman-client
  client_secret: postman-secret

Expected Result:
  - Status Code: 200 OK
  - Response contains: access_token, refresh_token, id_token, expires_in, token_type
  - token_type = "Bearer"
  - expires_in > 0 (typically 3600 seconds)
  - Access token is valid JWT with correct claims
  - ID token contains: sub, email, name, aud, iss, exp
  - Refresh token is opaque string

Actual Result: [To be filled]
Status: [Pass/Fail]
Traceability: E2E-AUTH-001
```

### TC002_GetToken_WithInvalidPassword_ShouldReturn401
```yaml
Test Case ID: TC002
Module: Authentication & Authorization
Priority: High
Test Type: Negative

HTTP Method: POST
Endpoint: /connect/token

Preconditions:
  - User admin@stemify.com exists in database

Test Steps:
  1. Send POST request to /connect/token
  2. Provide valid username but incorrect password
  3. Verify error response format

Test Data:
  grant_type: password
  username: admin@stemify.com
  password: WrongPassword123
  scope: openid profile email roles
  client_id: postman-client
  client_secret: postman-secret

Expected Result:
  - Status Code: 400 Bad Request
  - Response contains error: "invalid_grant"
  - Error description mentions invalid credentials
  - No tokens returned
  - No sensitive information leaked in error message

Actual Result:
Status:
Traceability: E2E-AUTH-007
```

### TC003_GetToken_WithNonExistentUser_ShouldReturn400
```yaml
Test Case ID: TC003
Module: Authentication & Authorization
Priority: High
Test Type: Negative

HTTP Method: POST
Endpoint: /connect/token

Preconditions: None

Test Steps:
  1. Send POST request to /connect/token
  2. Provide non-existent email address
  3. Verify error response

Test Data:
  grant_type: password
  username: nonexistent@test.com
  password: AnyPassword123
  scope: openid profile email roles
  client_id: postman-client
  client_secret: postman-secret

Expected Result:
  - Status Code: 400 Bad Request
  - Error: "invalid_grant"
  - Error description generic (not revealing if user exists)
  - No tokens returned

Actual Result:
Status:
Traceability: E2E-AUTH-007
```

### TC004_GetToken_WithUnconfirmedEmail_ShouldReturn400
```yaml
Test Case ID: TC004
Module: Authentication & Authorization
Priority: High
Test Type: Negative

HTTP Method: POST
Endpoint: /connect/token

Preconditions:
  - User exists in database
  - User email is NOT confirmed
  - User status is Pending

Test Steps:
  1. Create user without confirming email
  2. Attempt to get token with valid credentials
  3. Verify login is blocked

Test Data:
  username: unconfirmed@test.com
  password: ValidPassword@123
  grant_type: password

Expected Result:
  - Status Code: 400 Bad Request
  - Error message indicates email not confirmed
  - Suggests resending confirmation email
  - No tokens returned

Actual Result:
Status:
Traceability: E2E-NEG-015
```

### TC005_GetToken_WithDisabledUser_ShouldReturn400
```yaml
Test Case ID: TC005
Module: Authentication & Authorization
Priority: Medium
Test Type: Negative

HTTP Method: POST
Endpoint: /connect/token

Preconditions:
  - User exists with status = Disabled
  - Admin has disabled the account

Test Steps:
  1. Admin disables user account (status → Disabled)
  2. User attempts to login with valid credentials
  3. Verify login is blocked

Test Data:
  username: disabled@test.com
  password: ValidPassword@123
  grant_type: password

Expected Result:
  - Status Code: 400 Bad Request
  - Error indicates account is disabled
  - No tokens returned
  - Suggests contacting administrator

Actual Result:
Status:
Traceability: E2E-NEG-016
```

### TC006_RefreshToken_WithValidToken_ShouldReturnNewToken
```yaml
Test Case ID: TC006
Module: Authentication & Authorization
Priority: High
Test Type: Positive

HTTP Method: POST
Endpoint: /connect/token

Preconditions:
  - Valid refresh token exists in environment
  - Refresh token not expired
  - User status is Active

Test Steps:
  1. Get initial access token (execute TC001)
  2. Extract refresh_token from response
  3. Send refresh token request
  4. Verify new tokens returned
  5. Verify old refresh token is invalidated

Test Data:
  grant_type: refresh_token
  refresh_token: {{admin_refresh_token}}
  client_id: postman-client
  client_secret: postman-secret

Expected Result:
  - Status Code: 200 OK
  - New access_token returned (different from old one)
  - New refresh_token returned (different from old one)
  - expires_in > 0
  - token_type = "Bearer"
  - Old refresh token invalidated (cannot be reused)

Actual Result:
Status:
Traceability: E2E-AUTH-004
```

### TC007_RefreshToken_WithInvalidToken_ShouldReturn400
```yaml
Test Case ID: TC007
Module: Authentication & Authorization
Priority: Medium
Test Type: Negative

HTTP Method: POST
Endpoint: /connect/token

Preconditions: None

Test Steps:
  1. Send refresh token request with invalid token string
  2. Verify error response

Test Data:
  grant_type: refresh_token
  refresh_token: invalid_token_123
  client_id: postman-client
  client_secret: postman-secret

Expected Result:
  - Status Code: 400 Bad Request
  - Error: "invalid_grant"
  - Error description indicates invalid refresh token
  - No tokens returned

Actual Result:
Status:
Traceability: E2E-NEG-003
```

### TC008_GetUserInfo_WithValidToken_ShouldReturnUserClaims
```yaml
Test Case ID: TC008
Module: Authentication & Authorization
Priority: High
Test Type: Positive

HTTP Method: GET
Endpoint: /connect/userinfo

Preconditions:
  - Valid access token exists in environment
  - Token not expired

Test Steps:
  1. Get access token (execute TC001)
  2. Send GET request to /connect/userinfo
  3. Include access token in Authorization header
  4. Verify user claims returned

Test Data:
  Authorization: Bearer {{access_token}}

Expected Result:
  - Status Code: 200 OK
  - Response contains: sub (user ID), email, name, given_name, family_name
  - Response contains: roles claim (array)
  - Email matches authenticated user
  - Sub claim is valid GUID
  - No password/sensitive data in response

Actual Result:
Status:
Traceability: E2E-AUTH-001, E2E-API-001
```

### TC009_GetUserInfo_WithoutToken_ShouldReturn401
```yaml
Test Case ID: TC009
Module: Authentication & Authorization
Priority: High
Test Type: Security

HTTP Method: GET
Endpoint: /connect/userinfo

Preconditions: None

Test Steps:
  1. Send GET request to /connect/userinfo
  2. Do NOT include Authorization header
  3. Verify authentication required

Test Data: None

Expected Result:
  - Status Code: 401 Unauthorized
  - WWW-Authenticate header present
  - Error indicates missing authentication
  - No user data leaked in response

Actual Result:
Status:
Traceability: E2E-NEG-001, E2E-NEG-009
```

### TC010_GetUserInfo_WithExpiredToken_ShouldReturn401
```yaml
Test Case ID: TC010
Module: Authentication & Authorization
Priority: Medium
Test Type: Negative

HTTP Method: GET
Endpoint: /connect/userinfo

Preconditions:
  - Access token has expired (past expires_in time)

Test Steps:
  1. Wait for token to expire (or use pre-expired token)
  2. Attempt to get user info with expired token
  3. Verify request is rejected

Test Data:
  Authorization: Bearer {{expired_token}}

Expected Result:
  - Status Code: 401 Unauthorized
  - WWW-Authenticate header indicates token expired
  - Error message: "token_expired" or similar
  - No user data returned

Actual Result:
Status:
Traceability: E2E-NEG-002, E2E-AUTH-NEG-004
```

### TC011_IntrospectToken_WithValidToken_ShouldReturnActiveTrue
```yaml
Test Case ID: TC011
Module: Authentication & Authorization
Priority: Medium
Test Type: Positive

HTTP Method: POST
Endpoint: /connect/introspect

Preconditions:
  - Valid access token exists
  - Client credentials configured

Test Steps:
  1. Get access token (execute TC001)
  2. Send introspection request
  3. Verify token is active and claims returned

Test Data:
  token: {{access_token}}
  client_id: postman-client
  client_secret: postman-secret

Expected Result:
  - Status Code: 200 OK
  - Response: { "active": true }
  - Contains token claims: sub, email, scope, exp, iat
  - exp (expiration) is future timestamp
  - iat (issued at) is past timestamp

Actual Result:
Status:
Traceability: E2E-AUTH-005
```

### TC012_IntrospectToken_WithInvalidToken_ShouldReturnActiveFalse
```yaml
Test Case ID: TC012
Module: Authentication & Authorization
Priority: Medium
Test Type: Negative

HTTP Method: POST
Endpoint: /connect/introspect

Preconditions: None

Test Steps:
  1. Send introspection request with invalid/malformed token
  2. Verify response indicates inactive

Test Data:
  token: invalid_token_xyz
  client_id: postman-client
  client_secret: postman-secret

Expected Result:
  - Status Code: 200 OK
  - Response: { "active": false }
  - No additional claims returned
  - No error thrown (introspection always returns 200)

Actual Result:
Status:
Traceability: E2E-NEG-003
```

### TC013_ClientCredentials_WithValidClient_ShouldReturnToken
```yaml
Test Case ID: TC013
Module: Authentication & Authorization
Priority: Medium
Test Type: Positive

HTTP Method: POST
Endpoint: /connect/token

Preconditions:
  - Service client configured in OpenIddict
  - Client ID: service-client
  - Client credentials grant enabled

Test Steps:
  1. Request token using client credentials flow
  2. Provide client ID and secret
  3. Verify access token returned

Test Data:
  grant_type: client_credentials
  scope: api
  client_id: service-client
  client_secret: service-secret

Expected Result:
  - Status Code: 200 OK
  - access_token returned (JWT)
  - token_type = "Bearer"
  - expires_in > 0
  - NO refresh_token (client credentials flow doesn't issue refresh tokens)
  - NO id_token (not OpenID flow)
  - Token contains client_id claim

Actual Result:
Status:
Traceability: E2E-AUTH-006
```

### TC014_AuthorizationCode_WithPKCE_ShouldReturnAuthCode
```yaml
Test Case ID: TC014
Module: Authentication & Authorization
Priority: High
Test Type: Positive

HTTP Method: GET
Endpoint: /connect/authorize

Preconditions:
  - User is logged in via session cookie
  - PKCE code_verifier generated
  - PKCE code_challenge generated (SHA256 of verifier)

Test Steps:
  1. Generate code_verifier (32 random bytes, base64url)
  2. Generate code_challenge (SHA256(verifier), base64url)
  3. Send authorization request with PKCE parameters
  4. User authenticates (if not already)
  5. User grants consent
  6. Verify redirect contains authorization code

Test Data:
  client_id: postman-client
  redirect_uri: https://oauth.pstmn.io/v1/callback
  response_type: code
  scope: openid profile email roles
  code_challenge: E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM
  code_challenge_method: S256
  state: random_state_{{$randomUUID}}

Expected Result:
  - Status Code: 302 Found (Redirect)
  - Location header contains redirect_uri
  - Query parameter 'code' present (authorization code)
  - Query parameter 'state' matches sent state
  - Authorization code is single-use, short-lived (~10 min)
  - Code can be exchanged for tokens (TC015)

Actual Result:
Status:
Traceability: E2E-AUTH-003
```

### TC015_ExchangeAuthCode_WithValidCode_ShouldReturnTokens
```yaml
Test Case ID: TC015
Module: Authentication & Authorization
Priority: High
Test Type: Positive

HTTP Method: POST
Endpoint: /connect/token

Preconditions:
  - Authorization code obtained from TC014
  - code_verifier saved from PKCE generation

Test Steps:
  1. Execute TC014 to get authorization code
  2. Exchange authorization code for tokens
  3. Provide code_verifier for PKCE validation
  4. Verify all tokens returned

Test Data:
  grant_type: authorization_code
  code: {{auth_code}}
  redirect_uri: https://oauth.pstmn.io/v1/callback
  client_id: postman-client
  client_secret: postman-secret
  code_verifier: dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk

Expected Result:
  - Status Code: 200 OK
  - access_token returned (JWT)
  - id_token returned (JWT with OpenID claims)
  - refresh_token returned
  - token_type = "Bearer"
  - expires_in > 0
  - scope matches requested scopes
  - Authorization code invalidated after use (cannot reuse)

Actual Result:
Status:
Traceability: E2E-AUTH-003
```

### TC016_AccessProtectedEndpoint_WithValidToken_ShouldReturnOk
```yaml
Test Case ID: TC016
Module: Authentication & Authorization
Priority: High
Test Type: Positive

HTTP Method: GET
Endpoint: /api/user/me

Preconditions:
  - Valid access token exists in environment
  - Token contains user claims

Test Steps:
  1. Get access token (execute TC001)
  2. Send GET request to protected endpoint
  3. Include token in Authorization header
  4. Verify user data returned

Test Data:
  Authorization: Bearer {{access_token}}

Expected Result:
  - Status Code: 200 OK
  - User data returned (id, email, firstName, lastName, role)
  - Data matches token claims
  - No sensitive data exposed (password, hash)

Actual Result:
Status:
Traceability: E2E-API-001
```

### TC017_AccessProtectedEndpoint_WithoutToken_ShouldReturn401
```yaml
Test Case ID: TC017
Module: Authentication & Authorization
Priority: High
Test Type: Security

HTTP Method: GET
Endpoint: /api/user/me

Preconditions: None

Test Steps:
  1. Send GET request to protected endpoint
  2. Do NOT include Authorization header
  3. Verify authentication required

Test Data: None

Expected Result:
  - Status Code: 401 Unauthorized
  - WWW-Authenticate header: Bearer realm="..."
  - Error message indicates authentication required
  - No user data leaked

Actual Result:
Status:
Traceability: E2E-NEG-001
```

### TC018_AccessAdminEndpoint_WithStudentToken_ShouldReturn403
```yaml
Test Case ID: TC018
Module: Authentication & Authorization
Priority: High
Test Type: Security

HTTP Method: POST
Endpoint: /api/user

Preconditions:
  - Student user exists
  - Student token obtained

Test Steps:
  1. Get student access token
  2. Attempt to create user (Admin-only endpoint)
  3. Verify forbidden response

Test Data:
  Authorization: Bearer {{student_access_token}}
  Body:
    {
      "email": "test@test.com",
      "userName": "test",
      "password": "Password@123",
      "userType": "student"
    }

Expected Result:
  - Status Code: 403 Forbidden
  - Error indicates insufficient permissions
  - Error message: "You do not have permission to perform this action"
  - No user created in database

Actual Result:
Status:
Traceability: E2E-NEG-004
```

### TC019_Logout_WithValidSession_ShouldClearSession
```yaml
Test Case ID: TC019
Module: Authentication & Authorization
Priority: Medium
Test Type: Positive

HTTP Method: GET
Endpoint: /connect/logout

Preconditions:
  - User is logged in with session cookie
  - Session cookie: .AspNetCore.Identity.Application

Test Steps:
  1. Login via /account/login (get session cookie)
  2. Send logout request
  3. Verify session cleared
  4. Attempt to access protected resource
  5. Verify access denied

Test Data:
  post_logout_redirect_uri: https://localhost:3000

Expected Result:
  - Status Code: 302 Found (Redirect)
  - Redirect to post_logout_redirect_uri
  - Session cookie cleared (Set-Cookie with expired date)
  - Subsequent requests with old cookie return 401

Actual Result:
Status:
Traceability: E2E-AUTH-003
```

### TC020_GetToken_WithMissingScope_ShouldReturnLimitedToken
```yaml
Test Case ID: TC020
Module: Authentication & Authorization
Priority: Low
Test Type: Positive

HTTP Method: POST
Endpoint: /connect/token

Preconditions:
  - User exists with roles assigned

Test Steps:
  1. Request token without 'roles' scope
  2. Verify token issued but without roles claim
  3. Call /connect/userinfo and verify no roles

Test Data:
  grant_type: password
  username: admin@stemify.com
  password: Admin@123
  scope: openid profile email

Expected Result:
  - Status Code: 200 OK
  - Token returned successfully
  - Token does NOT contain 'roles' claim
  - UserInfo endpoint returns user data but no roles
  - Access control based on roles will fail

Actual Result:
Status:
Traceability: E2E-AUTH-001
```

---

## MODULE 2: USER MANAGEMENT - ADMIN (TC021-TC040)

### TC021_CreateUser_WithValidData_ShouldReturnOkAndSaveId
```yaml
Test Case ID: TC021
Module: User Management
Priority: High
Test Type: Positive

HTTP Method: POST
Endpoint: /api/user

Preconditions:
  - Admin token exists
  - Email newuser@test.com not in use

Test Steps:
  1. Get admin token (execute TC001)
  2. Send POST request to create user
  3. Verify user created in database
  4. Verify userId returned
  5. Save userId for subsequent tests

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Content-Type: application/json
  Body:
    {
      "email": "newuser_{{$timestamp}}@test.com",
      "userName": "newuser_{{$timestamp}}",
      "firstName": "John",
      "lastName": "Doe",
      "password": "Password@123",
      "userType": "student",
      "dateOfBirth": "2005-01-15T00:00:00Z",
      "major": "Computer Science"
    }

Expected Result:
  - Status Code: 201 Created
  - Response contains userId (valid GUID)
  - Location header: /api/user/{{userId}}
  - User saved in database with correct data
  - Password is hashed (not stored as plain text)
  - Status = Pending (awaiting email confirmation)
  - Email confirmation sent to user
  - CreatedAt timestamp populated
  - Role = Student assigned

Actual Result:
Status:
Traceability: E2E-REG-001, E2E-API-002
```

### TC022_CreateUser_WithDuplicateEmail_ShouldReturnBadRequest
```yaml
Test Case ID: TC022
Module: User Management
Priority: High
Test Type: Negative

HTTP Method: POST
Endpoint: /api/user

Preconditions:
  - Admin token exists
  - User with email admin@stemify.com already exists

Test Steps:
  1. Attempt to create user with duplicate email
  2. Verify validation error returned
  3. Verify no duplicate user created

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Body:
    {
      "email": "admin@stemify.com",
      "userName": "duplicate_user",
      "firstName": "Duplicate",
      "lastName": "User",
      "password": "Password@123",
      "userType": "student"
    }

Expected Result:
  - Status Code: 400 Bad Request
  - Error message: "Email already in use" or "DuplicateEmail"
  - Validation error for email field
  - No user created in database
  - Original user data unchanged

Actual Result:
Status:
Traceability: E2E-REG-005, E2E-NEG-008
```

### TC023_CreateUser_WithInvalidEmail_ShouldReturnBadRequest
```yaml
Test Case ID: TC023
Module: User Management
Priority: Medium
Test Type: Negative

HTTP Method: POST
Endpoint: /api/user

Preconditions:
  - Admin token exists

Test Steps:
  1. Send create request with invalid email format
  2. Verify validation error

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Body:
    {
      "email": "invalid-email-format",
      "userName": "testuser",
      "firstName": "Test",
      "lastName": "User",
      "password": "Password@123",
      "userType": "student"
    }

Expected Result:
  - Status Code: 400 Bad Request
  - Validation error for email field
  - Error message: "Email is not valid" or similar
  - No user created

Actual Result:
Status:
Traceability: E2E-NEG-006
```

### TC024_CreateUser_WithWeakPassword_ShouldReturnBadRequest
```yaml
Test Case ID: TC024
Module: User Management
Priority: High
Test Type: Negative

HTTP Method: POST
Endpoint: /api/user

Preconditions:
  - Admin token exists

Test Steps:
  1. Send create request with password not meeting policy
  2. Verify password validation error with detailed requirements

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Body:
    {
      "email": "test@test.com",
      "userName": "testuser",
      "firstName": "Test",
      "lastName": "User",
      "password": "123",
      "userType": "student"
    }

Expected Result:
  - Status Code: 400 Bad Request
  - Validation errors for password field
  - Error indicates password requirements:
    * Minimum 6 characters
    * Requires at least one uppercase letter
    * Requires at least one lowercase letter
    * Requires at least one digit
  - No user created

Actual Result:
Status:
Traceability: E2E-REG-006, E2E-NEG-007
```

### TC025_CreateUser_WithInvalidUserType_ShouldReturnBadRequest
```yaml
Test Case ID: TC025
Module: User Management
Priority: Medium
Test Type: Negative

HTTP Method: POST
Endpoint: /api/user

Preconditions:
  - Admin token exists

Test Steps:
  1. Send create request with invalid userType value
  2. Verify validation error

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Body:
    {
      "email": "test@test.com",
      "userName": "testuser",
      "firstName": "Test",
      "lastName": "User",
      "password": "Password@123",
      "userType": "invalid_type"
    }

Expected Result:
  - Status Code: 400 Bad Request
  - Validation error for userType field
  - Error indicates valid values: "student" or "teacher"
  - No user created

Actual Result:
Status:
Traceability: E2E-NEG-009
```

### TC026_CreateUser_WithoutToken_ShouldReturn401
```yaml
Test Case ID: TC026
Module: User Management
Priority: High
Test Type: Security

HTTP Method: POST
Endpoint: /api/user

Preconditions: None

Test Steps:
  1. Send create request without Authorization header
  2. Verify authentication required

Test Data:
  Body:
    {
      "email": "test@test.com",
      "userName": "testuser",
      "firstName": "Test",
      "lastName": "User",
      "password": "Password@123",
      "userType": "student"
    }

Expected Result:
  - Status Code: 401 Unauthorized
  - WWW-Authenticate header present
  - Error indicates authentication required
  - No user created

Actual Result:
Status:
Traceability: E2E-NEG-001
```

### TC027_CreateUser_WithTeacherToken_ShouldReturn403
```yaml
Test Case ID: TC027
Module: User Management
Priority: High
Test Type: Security

HTTP Method: POST
Endpoint: /api/user

Preconditions:
  - Teacher token exists

Test Steps:
  1. Get teacher access token
  2. Attempt to create user (Admin-only endpoint)
  3. Verify forbidden response

Test Data:
  Authorization: Bearer {{teacher_access_token}}
  Body:
    {
      "email": "test@test.com",
      "userName": "testuser",
      "firstName": "Test",
      "lastName": "User",
      "password": "Password@123",
      "userType": "student"
    }

Expected Result:
  - Status Code: 403 Forbidden
  - Error indicates insufficient permissions
  - No user created

Actual Result:
Status:
Traceability: E2E-NEG-004
```

### TC028_GetUser_ById_WhenExists_ShouldReturnOk
```yaml
Test Case ID: TC028
Module: User Management
Priority: High
Test Type: Positive

HTTP Method: GET
Endpoint: /api/user/{userId}

Preconditions:
  - Admin token exists
  - User exists in database (created via TC021)

Test Steps:
  1. Create user (execute TC021)
  2. Get user by ID using returned userId
  3. Verify all fields returned correctly

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Path: /api/user/{{test_student_id}}

Expected Result:
  - Status Code: 200 OK
  - Response contains complete user data:
    * id (GUID, matches request)
    * email
    * userName
    * firstName
    * lastName
    * role
    * status
    * createdAt
    * updatedAt
  - NO password/passwordHash in response
  - All fields match created user data

Actual Result:
Status:
Traceability: E2E-API-002
```

### TC029_GetUser_ById_WhenNotExists_ShouldReturnNotFound
```yaml
Test Case ID: TC029
Module: User Management
Priority: Medium
Test Type: Negative

HTTP Method: GET
Endpoint: /api/user/{userId}

Preconditions:
  - Admin token exists

Test Steps:
  1. Request user with non-existent GUID
  2. Verify 404 response

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Path: /api/user/00000000-0000-0000-0000-000000000000

Expected Result:
  - Status Code: 404 Not Found
  - Error message: "User not found" or similar
  - Error includes requested userId
  - No partial data leaked

Actual Result:
Status:
Traceability: E2E-NEG-012
```

### TC030_GetCurrentUser_WithValidToken_ShouldReturnOk
```yaml
Test Case ID: TC030
Module: User Management
Priority: High
Test Type: Positive

HTTP Method: GET
Endpoint: /api/user/me

Preconditions:
  - Student token exists

Test Steps:
  1. Get student access token
  2. Request current user info using /me endpoint
  3. Verify returned data matches token subject

Test Data:
  Authorization: Bearer {{student_access_token}}

Expected Result:
  - Status Code: 200 OK
  - Response contains current user data
  - User ID matches token 'sub' claim
  - Email matches token 'email' claim
  - Role matches token 'roles' claim
  - No password/sensitive data exposed

Actual Result:
Status:
Traceability: E2E-API-001
```

### TC031_UpdateUser_WithValidData_ShouldReturnOk
```yaml
Test Case ID: TC031
Module: User Management
Priority: High
Test Type: Positive

HTTP Method: PUT
Endpoint: /api/user/{userId}

Preconditions:
  - Admin token exists
  - User exists (created via TC021)

Test Steps:
  1. Create user (execute TC021)
  2. Update user data (firstName, lastName, phoneNumber)
  3. Get user by ID to verify changes
  4. Verify UpdatedAt timestamp changed

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Path: /api/user/{{test_student_id}}
  Body:
    {
      "firstName": "John Updated",
      "lastName": "Doe Updated",
      "phoneNumber": "+84123456789"
    }

Expected Result:
  - Status Code: 200 OK
  - User data updated in database
  - UpdatedAt timestamp > CreatedAt
  - All other fields unchanged
  - Response contains updated user data

Actual Result:
Status:
Traceability: E2E-API-002
```

### TC032_UpdateUser_WhenNotExists_ShouldReturnNotFound
```yaml
Test Case ID: TC032
Module: User Management
Priority: Medium
Test Type: Negative

HTTP Method: PUT
Endpoint: /api/user/{userId}

Preconditions:
  - Admin token exists

Test Steps:
  1. Attempt to update non-existent user
  2. Verify 404 response

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Path: /api/user/00000000-0000-0000-0000-000000000000
  Body:
    {
      "firstName": "Test"
    }

Expected Result:
  - Status Code: 404 Not Found
  - Error message: "User not found"
  - No data modified

Actual Result:
Status:
Traceability: E2E-NEG-013
```

### TC033_ChangePassword_WithValidData_ShouldReturnOk
```yaml
Test Case ID: TC033
Module: User Management
Priority: High
Test Type: Positive

HTTP Method: PUT
Endpoint: /api/user/{userId}/password

Preconditions:
  - Admin token exists
  - User exists

Test Steps:
  1. Change user password
  2. Verify user can login with new password
  3. Verify old password no longer works

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Path: /api/user/{{test_student_id}}/password
  Body:
    {
      "newPassword": "NewPassword@123",
      "confirmPassword": "NewPassword@123"
    }

Expected Result:
  - Status Code: 200 OK
  - Password hash updated in database
  - User can login with new password (execute TC001 with new password)
  - Old password fails login attempt
  - Success message returned

Actual Result:
Status:
Traceability: E2E-API-002
```

### TC034_ChangePassword_WithMismatchConfirm_ShouldReturnBadRequest
```yaml
Test Case ID: TC034
Module: User Management
Priority: Medium
Test Type: Negative

HTTP Method: PUT
Endpoint: /api/user/{userId}/password

Preconditions:
  - Admin token exists
  - User exists

Test Steps:
  1. Send password change with mismatched confirmation
  2. Verify validation error

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Path: /api/user/{{test_student_id}}/password
  Body:
    {
      "newPassword": "NewPassword@123",
      "confirmPassword": "DifferentPassword@123"
    }

Expected Result:
  - Status Code: 400 Bad Request
  - Validation error: "Passwords do not match"
  - Password not changed in database

Actual Result:
Status:
Traceability: E2E-NEG-018
```

### TC035_ChangePassword_WithWeakPassword_ShouldReturnBadRequest
```yaml
Test Case ID: TC035
Module: User Management
Priority: Medium
Test Type: Negative

HTTP Method: PUT
Endpoint: /api/user/{userId}/password

Preconditions:
  - Admin token exists
  - User exists

Test Steps:
  1. Attempt to set password not meeting policy
  2. Verify validation error with password requirements

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Path: /api/user/{{test_student_id}}/password
  Body:
    {
      "newPassword": "123",
      "confirmPassword": "123"
    }

Expected Result:
  - Status Code: 400 Bad Request
  - Validation errors for password policy:
    * Minimum 6 characters
    * Requires uppercase
    * Requires lowercase
    * Requires digit
  - Password not changed

Actual Result:
Status:
Traceability: E2E-NEG-007
```

### TC036_CheckUserExists_WithExistingEmail_ShouldReturnTrue
```yaml
Test Case ID: TC036
Module: User Management
Priority: Medium
Test Type: Positive

HTTP Method: GET
Endpoint: /api/user/exists

Preconditions:
  - User with email admin@stemify.com exists

Test Steps:
  1. Check if email exists (public endpoint, no auth required)
  2. Verify response indicates existence

Test Data:
  Query: ?email=admin@stemify.com

Expected Result:
  - Status Code: 200 OK
  - Response: { "exists": true }
  - Response format is JSON
  - No additional user data leaked

Actual Result:
Status:
Traceability: E2E-API-009
```

### TC037_CheckUserExists_WithNonExistentEmail_ShouldReturnFalse
```yaml
Test Case ID: TC037
Module: User Management
Priority: Medium
Test Type: Positive

HTTP Method: GET
Endpoint: /api/user/exists

Preconditions: None

Test Steps:
  1. Check non-existent email (with timestamp for uniqueness)
  2. Verify response indicates non-existence

Test Data:
  Query: ?email=nonexistent_{{$timestamp}}@test.com

Expected Result:
  - Status Code: 200 OK
  - Response: { "exists": false }
  - Response format is JSON

Actual Result:
Status:
Traceability: E2E-API-009
```

### TC038_GetUserRoles_ForExistingUser_ShouldReturnOk
```yaml
Test Case ID: TC038
Module: User Management
Priority: Medium
Test Type: Positive

HTTP Method: GET
Endpoint: /api/user/{userId}/roles

Preconditions:
  - Admin token exists
  - User exists with assigned roles

Test Steps:
  1. Get user roles by userId
  2. Verify roles array returned

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Path: /api/user/{{test_student_id}}/roles

Expected Result:
  - Status Code: 200 OK
  - Response contains array of role names
  - Role names: ["Student"] or ["Teacher"] or ["Admin"]
  - Array not empty if user has roles
  - Role names match assigned roles

Actual Result:
Status:
Traceability: E2E-API-002
```

### TC039_DeleteUser_WhenExists_ShouldSoftDelete
```yaml
Test Case ID: TC039
Module: User Management
Priority: High
Test Type: Positive

HTTP Method: DELETE
Endpoint: /api/user/{userId}

Preconditions:
  - Admin token exists
  - User exists (created via TC021)

Test Steps:
  1. Create user (execute TC021)
  2. Delete user via DELETE endpoint
  3. Verify user status changed to Deleted (soft delete)
  4. Verify user data still exists in database
  5. Verify user cannot login

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Path: /api/user/{{test_student_id}}

Expected Result:
  - Status Code: 200 OK or 204 No Content
  - User status changed to "Deleted" in database
  - User data still present (soft delete, not hard delete)
  - User cannot login (login returns error)
  - Success message returned

Actual Result:
Status:
Traceability: E2E-CLEANUP-001
```

### TC040_DeleteUser_WhenNotExists_ShouldReturnNotFound
```yaml
Test Case ID: TC040
Module: User Management
Priority: Medium
Test Type: Negative

HTTP Method: DELETE
Endpoint: /api/user/{userId}

Preconditions:
  - Admin token exists

Test Steps:
  1. Attempt to delete non-existent user
  2. Verify 404 response

Test Data:
  Authorization: Bearer {{admin_access_token}}
  Path: /api/user/00000000-0000-0000-0000-000000000000

Expected Result:
  - Status Code: 404 Not Found
  - Error message: "User not found"
  - No data modified

Actual Result:
Status:
Traceability: E2E-NEG-014
```

---

## PHẦN D - TRACEABILITY MAPPING TABLE

### Overview

This section provides bidirectional traceability between:
- **E2E Scenarios** (Layer 1) - Business-focused integration tests
- **ISTQB Test Cases** (Layer 2) - Detailed technical test cases

### Purpose

- **Coverage Analysis**: Ensure all E2E scenarios have detailed test coverage
- **Impact Assessment**: Identify affected test cases when scenarios change
- **Audit Trail**: Demonstrate comprehensive testing for compliance
- **Test Planning**: Understand which test cases to execute for specific scenarios

---

### Mapping Table Format

| E2E Scenario ID | E2E Scenario Name | Related ISTQB Test Cases | Coverage Notes |
|----------------|-------------------|-------------------------|----------------|
| [Scenario ID] | [Description] | TC001, TC002, ... | [What's covered] |

---

## TRACEABILITY: LAYER 1 ↔ LAYER 2

### FOLDER 10: REGISTER & VERIFY

| E2E Scenario ID | E2E Scenario Name | Related Test Cases | Coverage Notes |
|----------------|-------------------|-------------------|----------------|
| **E2E-REG-001** | Register new student account | TC021, TC023, TC024, TC036, TC037 | Student registration with validation (email, password) |
| **E2E-REG-002** | Register new teacher account | TC021, TC023, TC024 | Teacher registration with specialization |
| **E2E-REG-003** | Verify email with confirmation token | TC004, TC021 | Email confirmation flow and status change |
| **E2E-REG-004** | Resend email confirmation | TC004, TC036 | Resend confirmation for pending users |
| **E2E-REG-005** | Register with duplicate email (negative) | TC022, TC036 | Duplicate email validation |
| **E2E-REG-006** | Register with invalid password (negative) | TC024, TC035 | Password policy enforcement |

---

### FOLDER 20: AUTH (OAUTH2/OIDC + PKCE)

| E2E Scenario ID | E2E Scenario Name | Related Test Cases | Coverage Notes |
|----------------|-------------------|-------------------|----------------|
| **E2E-AUTH-001** | Password grant flow (direct login) | TC001, TC008, TC020 | Traditional username/password authentication |
| **E2E-AUTH-002** | Authorization code flow without PKCE | TC014, TC015 | OAuth2 code flow basics |
| **E2E-AUTH-003** | Authorization code flow with PKCE | TC014, TC015, TC019 | Secure PKCE flow (recommended) |
| **E2E-AUTH-004** | Token refresh flow | TC006 | Refresh token to get new access token |
| **E2E-AUTH-005** | Token introspection | TC011, TC012 | Validate token status and claims |
| **E2E-AUTH-006** | Client credentials flow | TC013 | Service-to-service authentication |
| **E2E-AUTH-007** | Invalid credentials (negative) | TC002, TC003 | Wrong password, non-existent user |
| **E2E-AUTH-008** | Expired token handling (negative) | TC010 | Token expiration scenarios |
| **E2E-AUTH-NEG-001** | Auth code without PKCE (should fail) | TC014 | PKCE enforcement |
| **E2E-AUTH-NEG-002** | Invalid code_verifier (PKCE mismatch) | TC015 | PKCE validation |
| **E2E-AUTH-NEG-003** | Reuse authorization code | TC007, TC012, TC015 | Single-use code enforcement |
| **E2E-AUTH-NEG-004** | Expired authorization code | TC010 | Code expiration handling |
| **E2E-AUTH-NEG-005** | Invalid client credentials | TC013 | Client authentication failure |

---

### FOLDER 30: PROTECTED API

| E2E Scenario ID | E2E Scenario Name | Related Test Cases | Coverage Notes |
|----------------|-------------------|-------------------|----------------|
| **E2E-API-001** | Get current user info (/api/user/me) | TC008, TC016, TC030 | Authenticated user data retrieval |
| **E2E-API-002** | Get user by ID (Admin) | TC021, TC028, TC031, TC033, TC038, TC039 | Admin user management operations |
| **E2E-API-003** | Create student profile | TC021 (with student data) | Student-specific profile creation |
| **E2E-API-004** | Update student profile | TC031 (with student data) | Student profile updates |
| **E2E-API-005** | Get student profile completion | (To be added in TC041-TC060) | Profile completion status |
| **E2E-API-006** | Create teacher profile | TC021 (with teacher data) | Teacher-specific profile creation |
| **E2E-API-007** | Update teacher specialization | TC031 (with teacher data) | Teacher profile updates |
| **E2E-API-008** | Get all users (Admin only) | TC028, TC038 | Admin user listing |
| **E2E-API-009** | Search users by filters | TC036, TC037 | User search and filtering |

---

### FOLDER 40: NEGATIVE & EDGE CASES

#### Authorization & Authentication

| E2E Scenario ID | E2E Scenario Name | Related Test Cases | Coverage Notes |
|----------------|-------------------|-------------------|----------------|
| **E2E-NEG-001** | Access without token → 401 | TC009, TC017, TC026 | Missing authentication |
| **E2E-NEG-002** | Access with expired token → 401 | TC010 | Token expiration |
| **E2E-NEG-003** | Access with invalid token → 401 | TC007, TC012 | Malformed/invalid tokens |
| **E2E-NEG-004** | Admin endpoint with student token → 403 | TC018, TC027 | Insufficient permissions |
| **E2E-NEG-005** | Teacher endpoint with student token → 403 | TC018, TC027 | Role-based access control |

#### Validation

| E2E Scenario ID | E2E Scenario Name | Related Test Cases | Coverage Notes |
|----------------|-------------------|-------------------|----------------|
| **E2E-NEG-006** | Invalid email format → 400 | TC023 | Email validation |
| **E2E-NEG-007** | Weak password → 400 | TC024, TC035 | Password policy |
| **E2E-NEG-008** | Duplicate email → 400 | TC022 | Uniqueness constraint |
| **E2E-NEG-009** | Invalid data → 400 | TC025, TC023 | General validation |
| **E2E-NEG-010** | Student age < 16 → 400 | (To be added in TC041-TC060) | Business rule validation |
| **E2E-NEG-011** | Future birth date → 400 | (To be added in TC041-TC060) | Date validation |

#### Resource Not Found

| E2E Scenario ID | E2E Scenario Name | Related Test Cases | Coverage Notes |
|----------------|-------------------|-------------------|----------------|
| **E2E-NEG-012** | Get non-existent user → 404 | TC029 | User not found |
| **E2E-NEG-013** | Update non-existent user → 404 | TC032 | Update non-existent resource |
| **E2E-NEG-014** | Delete non-existent user → 404 | TC040 | Delete non-existent resource |

#### Business Logic

| E2E Scenario ID | E2E Scenario Name | Related Test Cases | Coverage Notes |
|----------------|-------------------|-------------------|----------------|
| **E2E-NEG-015** | Login with unconfirmed email → 400 | TC004 | Email confirmation required |
| **E2E-NEG-016** | Login with disabled account → 400 | TC005 | Account status check |
| **E2E-NEG-017** | Login with deleted account → 400 | TC039 (verify login fails) | Soft delete validation |
| **E2E-NEG-018** | Mismatched password confirmation → 400 | TC034 | Password confirmation |

---

### FOLDER 90: CLEANUP

| E2E Scenario ID | E2E Scenario Name | Related Test Cases | Coverage Notes |
|----------------|-------------------|-------------------|----------------|
| **E2E-CLEANUP-001** | Delete test users | TC039, TC040 | Idempotent user deletion |
| **E2E-CLEANUP-002** | Revoke test tokens | TC007, TC012 | Token invalidation |
| **E2E-CLEANUP-003** | Clean student profiles | (To be added in TC041-TC060) | Student data cleanup |
| **E2E-CLEANUP-004** | Clean teacher profiles | (To be added in TC061-TC075) | Teacher data cleanup |
| **E2E-CLEANUP-005** | Reset database state | All TCs | Database reset for test isolation |

---

## COVERAGE SUMMARY

### Test Coverage by Module

| Module | E2E Scenarios | ISTQB Test Cases | Coverage % |
|--------|---------------|------------------|------------|
| Authentication & Authorization | 13 | 20 (TC001-TC020) | 100% |
| User Management (Admin) | 10 | 20 (TC021-TC040) | 100% |
| Student Profile Management | 10 | 20 (TC041-TC060) | Pending |
| Teacher Profile Management | 7 | 15 (TC061-TC075) | Pending |
| Bulk Provisioning | 8 | 20 (TC111-TC130) | Pending |
| External Authentication | 3 | 15 (TC131-TC145) | Pending |
| **TOTAL** | **51** | **200+** | **20% Complete** |

---

## REVERSE MAPPING: TC → E2E SCENARIOS

### Quick Reference: Which E2E Scenarios Cover This Test Case?

| Test Case Range | Primary E2E Scenarios | Test Focus |
|----------------|----------------------|------------|
| TC001-TC007 | E2E-AUTH-001, E2E-AUTH-004, E2E-AUTH-007 | Password grant, refresh token |
| TC008-TC012 | E2E-AUTH-001, E2E-AUTH-005, E2E-API-001 | UserInfo, introspection |
| TC013 | E2E-AUTH-006 | Client credentials |
| TC014-TC015 | E2E-AUTH-003 | PKCE authorization flow |
| TC016-TC020 | E2E-API-001, E2E-AUTH-001 | Protected endpoints, scopes |
| TC021-TC027 | E2E-REG-001, E2E-REG-005, E2E-REG-006 | User creation, validation |
| TC028-TC032 | E2E-API-002 | User retrieval, updates |
| TC033-TC035 | E2E-API-002, E2E-NEG-018 | Password changes |
| TC036-TC037 | E2E-API-009 | User existence check |
| TC038-TC040 | E2E-API-002, E2E-CLEANUP-001 | Roles, deletion |

---

## TEST EXECUTION RECOMMENDATIONS

### For Pull Requests (Fast Feedback)
**Execute**: E2E Scenarios (Layer 1 only)
- Folders: 10, 20, 30, 90
- Duration: 5-10 minutes
- Focus: Critical paths

### For Merge to Dev (Comprehensive)
**Execute**: Both Layers
- Layer 1: All E2E scenarios
- Layer 2: TC001-TC040 (completed modules)
- Duration: 30-60 minutes
- Focus: Full coverage of implemented features

### For Release (Full Regression)
**Execute**: Both Layers + Performance + Security
- Layer 1: All folders
- Layer 2: All test cases (TC001-TC200+)
- Additional: Load testing, penetration testing
- Duration: 2-4 hours
- Focus: Complete validation

---

## MAINTENANCE NOTES

### When to Update Traceability

1. **New E2E Scenario Added**:
   - Add row to corresponding folder section
   - Link to related ISTQB test cases
   - Update coverage summary

2. **New ISTQB Test Case Added**:
   - Update "Related Test Cases" column in relevant E2E rows
   - Add to reverse mapping table

3. **API Endpoint Changed**:
   - Review all affected test cases
   - Update both layers
   - Verify traceability still valid

4. **Business Requirement Changed**:
   - Update E2E scenario description
   - Review linked test cases for impact
   - Add/modify test cases as needed

---

## DOCUMENT VERSION HISTORY

| Version | Date | Changes | Author |
|---------|------|---------|--------|
| 1.0 | 2025-11-07 | Initial hybrid test plan created | [Author] |
| | | - Layer 1: E2E Strategy integrated | |
| | | - Layer 2: TC001-TC040 documented | |
| | | - Traceability matrix completed | |

---

## REFERENCES

- **ISTQB Foundation Level Syllabus**: Test case design techniques
- **RFC 6749**: OAuth 2.0 Authorization Framework
- **RFC 7636**: PKCE for OAuth 2.0
- **OpenID Connect Core 1.0**: Authentication layer on OAuth 2.0
- **STEMify Identity Service**: API Documentation

---

## APPENDIX

### A. Test Data Templates

#### Student User Template
```json
{
  "email": "student{{$timestamp}}@test.com",
  "userName": "student{{$timestamp}}",
  "firstName": "Test",
  "lastName": "Student",
  "password": "Student@123",
  "userType": "student",
  "dateOfBirth": "2005-01-15T00:00:00Z",
  "major": "Computer Science"
}
```

#### Teacher User Template
```json
{
  "email": "teacher{{$timestamp}}@test.com",
  "userName": "teacher{{$timestamp}}",
  "firstName": "Test",
  "lastName": "Teacher",
  "password": "Teacher@123",
  "userType": "teacher",
  "specialization": "Mathematics",
  "bio": "Experienced teacher"
}
```

### B. Environment Configuration

#### Local Environment
```json
{
  "client_id": "postman-client",
  "client_secret": "postman-secret",
  "identity_base_url": "https://localhost:5248",
  "protected_api_url": "https://localhost:7131",
  "scopes": "openid profile email roles"
}
```

#### CI Environment
```json
{
  "client_id": "ci-client",
  "client_secret": "ci-secret",
  "identity_base_url": "http://identity-web:5248",
  "protected_api_url": "http://identity-api:7131",
  "scopes": "openid profile email roles"
}
```

### C. Newman Command Reference

```bash
# Run all tests
newman run postman/Identity.postman_collection.json \
  -e postman/environments/local.postman_environment.json \
  -r htmlextra,junit,json \
  --reporter-htmlextra-export reports/report.html \
  --reporter-junit-export reports/junit.xml \
  --reporter-json-export reports/results.json

# Run specific folder
newman run postman/Identity.postman_collection.json \
  -e postman/environments/local.postman_environment.json \
  --folder "20-Auth"

# Run with data file (for data-driven tests)
newman run postman/Identity.postman_collection.json \
  -e postman/environments/local.postman_environment.json \
  -d test-data.csv \
  --iteration-count 10
```

---

**END OF HYBRID TEST PLAN**
