# Secure Invitation Acceptance Flow (gRPC with Backend-Driven OAuth)

## Overview

This document describes the secure, backend-driven Google OAuth flow for accepting invitations, implemented using **gRPC with HTTP transcoding**. The key security principle is that **ID tokens never touch the frontend**, eliminating many attack vectors.

**Architecture:**
- gRPC service with HTTP annotations (`google.api.http`)
- API Gateway routes HTTP requests to gRPC endpoints
- gRPC methods return redirect URLs
- Gateway/client handles HTTP 302 redirects based on response

## Why gRPC Instead of REST Controller?

1. **Unified Architecture:** All services communicate via gRPC
2. **API Gateway Integration:** Gateway routes requests to gRPC services
3. **Type Safety:** Proto definitions ensure contract consistency
4. **HTTP Transcoding:** `google.api.http` annotations expose REST endpoints
5. **Flexibility:** Same service supports both gRPC and HTTP/REST clients

## Security Improvements

### Old Flow (Insecure - Frontend-driven)
1. ❌ Frontend receives invitation token
2. ❌ Frontend initiates Google OAuth
3. ❌ Google redirects to frontend with code
4. ❌ Frontend calls backend with code + ID token
5. ❌ **Security Issues:**
   - ID token exposed to JavaScript
   - Token spoofing possible
   - State tampering possible
   - No PKCE protection
   - Large attack surface

### New Flow (Secure - Backend-driven via gRPC)
1. ✅ Backend gRPC service receives invitation token directly
2. ✅ Backend creates signed, encrypted state with PKCE
3. ✅ Backend returns Google OAuth URL
4. ✅ Gateway/Client redirects user to Google
5. ✅ Google redirects back to backend callback endpoint
6. ✅ Backend verifies everything, creates user
7. ✅ Backend returns frontend redirect URL
8. ✅ Gateway/Client redirects to frontend with result
9. ✅ **Security Features:**
   - ID token never leaves backend
   - State is signed and encrypted (Data Protection API)
   - PKCE prevents authorization code interception
   - Time-limited state (5 minutes)
   - Minimal frontend exposure
   - gRPC type safety

## Flow Diagram

```
┌─────────┐         ┌────────────┐         ┌──────────────┐         ┌────────┐         ┌──────────┐
│  User   │         │ API Gateway│         │ gRPC Service │         │ Google │         │ Frontend │
└────┬────┘         └──────┬─────┘         └──────┬───────┘         └───┬────┘         └────┬─────┘
     │                     │                       │                     │                   │
     │ 1. Click link       │                       │                     │                   │
     │ (from email)        │                       │                     │                   │
     ├────────────────────>│                       │                     │                   │
     │                     │                       │                     │                   │
     │                     │ 2. gRPC call          │                     │                   │
     │                     │ InitiateInvitation... │                     │                   │
     │                     ├──────────────────────>│                     │                   │
     │                     │                       │                     │                   │
     │                     │                       │ 3. Validate token   │                   │
     │                     │                       │    Generate PKCE    │                   │
     │                     │                       │    Create state     │                   │
     │                     │                       │                     │                   │
     │                     │ 4. Return OAuth URL   │                     │                   │
     │                     │<──────────────────────┤                     │                   │
     │                     │                       │                     │                   │
     │ 5. 302 Redirect     │                       │                     │                   │
     │ (to Google)         │                       │                     │                   │
     │<────────────────────┤                       │                     │                   │
     │                     │                       │                     │                   │
     │ 6. User auth        │                       │                     │                   │
     ├─────────────────────┼───────────────────────┼────────────────────>│                   │
     │                     │                       │                     │                   │
     │ 7. 302 w/ code      │                       │                     │                   │
     │<────────────────────┼───────────────────────┼─────────────────────┤                   │
     │                     │                       │                     │                   │
     │ 8. Callback         │                       │                     │                   │
     ├────────────────────>│                       │                     │                   │
     │                     │                       │                     │                   │
     │                     │ 9. gRPC call          │                     │                   │
     │                     │ HandleOAuthCallback   │                     │                   │
     │                     ├──────────────────────>│                     │                   │
     │                     │                       │                     │                   │
     │                     │                       │ 10. Verify state    │                   │
     │                     │                       │     Exchange code   │                   │
     │                     │                       ├────────────────────>│                   │
     │                     │                       │                     │                   │
     │                     │                       │ 11. ID + access token                   │
     │                     │                       │<────────────────────┤                   │
     │                     │                       │                     │                   │
     │                     │                       │ 12. Verify ID token │                   │
     │                     │                       │     Extract claims  │                   │
     │                     │                       │     Accept invite   │                   │
     │                     │                       │     Create user     │                   │
     │                     │                       │                     │                   │
     │                     │ 13. Return redirect URL                     │                   │
     │                     │<──────────────────────┤                     │                   │
     │                     │                       │                     │                   │
     │ 14. 302 to frontend │                       │                     │                   │
     │<────────────────────┤                     │                     │                   │
     │                     │                       │                     │                   │
     │ 15. Success page    │                       │                     │                   │
     ├─────────────────────┼───────────────────────┼─────────────────────┼──────────────────>│
     │                     │                       │                     │                   │
```

## gRPC Service Definition

### Proto Definition (invitation.proto)

```protobuf
service GrpcInvitation {
    // Initiate invitation acceptance via backend-driven Google OAuth
    rpc InitiateInvitationAcceptance (InitiateInvitationAcceptanceRequest) returns (InitiateInvitationAcceptanceResponse) {
        option (google.api.http) = {
            get: "/api/invitations/accept-oauth"
        };
    }

    // Handle OAuth callback from Google
    rpc HandleOAuthCallback (HandleOAuthCallbackRequest) returns (HandleOAuthCallbackResponse) {
        option (google.api.http) = {
            get: "/api/auth/google/callback"
        };
    }
}

message InitiateInvitationAcceptanceRequest {
    string token = 1;
}

message InitiateInvitationAcceptanceResponse {
    string redirect_url = 1;
}

message HandleOAuthCallbackRequest {
    string code = 1;
    string state = 2;
    string error = 3;
}

message HandleOAuthCallbackResponse {
    string redirect_url = 1;
    bool is_success = 2;
    string message = 3;
}
```

### HTTP Endpoint Mapping

Via `google.api.http` annotations, gRPC methods are exposed as:

1. **GET /api/invitations/accept-oauth?token=xxx**
   - Maps to `InitiateInvitationAcceptance`
   - Returns `{ "redirect_url": "https://accounts.google.com/..." }`
   - Gateway performs HTTP 302 redirect

2. **GET /api/auth/google/callback?code=xxx&state=yyy**
   - Maps to `HandleOAuthCallback`
   - Returns `{ "redirect_url": "https://frontend.com/invitation/success?user_id=...", "is_success": true }`
   - Gateway performs HTTP 302 redirect

## Implementation Details

### 1. Email Link Format

```
https://api.example.com/api/invitations/accept-oauth?token=<INVITATION_TOKEN>
```

**Note:**
- Link points to API Gateway
- Gateway routes to gRPC service
- Query parameter mapped to proto field

### 2. OAuth State Structure

Same as REST implementation - encrypted and signed:

```json
{
  "InvitationToken": "abc123...",
  "CodeVerifier": "pkce_verifier_string",
  "Nonce": "random_guid",
  "ExpiresAt": "2025-01-01T12:05:00Z"
}
```

**Security:**
- Encrypted using ASP.NET Core Data Protection API
- Purpose string: `"Identity.OAuth.State.v1"`
- Base64URL encoded for URL safety
- Time-limited (5 minutes)
- Tamper-proof (MAC signature)

### 3. PKCE Implementation

**Code Verifier:** Random 128-character string
**Code Challenge:** `BASE64URL(SHA256(code_verifier))`
**Method:** `S256`

### 4. gRPC Service Implementation

```csharp
public class InvitationGrpcService : GrpcInvitation.GrpcInvitationBase
{
    public override async Task<InitiateInvitationAcceptanceResponse> InitiateInvitationAcceptance(
        InitiateInvitationAcceptanceRequest request,
        ServerCallContext context)
    {
        // 1. Validate invitation token
        var validationResult = await _mediator.Send(new ValidateInvitationTokenQuery { Token = request.Token });

        if (!validationResult.IsValid)
        {
            return new InitiateInvitationAcceptanceResponse {
                RedirectUrl = BuildErrorUrl(validationResult.ErrorMessage)
            };
        }

        // 2. Generate PKCE
        var (codeVerifier, codeChallenge) = _googleOAuthService.GeneratePKCEChallenge();

        // 3. Create signed state
        var state = _oAuthStateService.CreateState(request.Token, codeVerifier);

        // 4. Build OAuth URL
        var authUrl = _googleOAuthService.BuildAuthorizationUrl(state, codeChallenge);

        // 5. Return URL for redirect
        return new InitiateInvitationAcceptanceResponse { RedirectUrl = authUrl };
    }

    public override async Task<HandleOAuthCallbackResponse> HandleOAuthCallback(
        HandleOAuthCallbackRequest request,
        ServerCallContext context)
    {
        // 1. Validate state
        if (!_oAuthStateService.ValidateState(request.State, out var token, out var verifier))
        {
            return CreateErrorResponse("Invalid or expired invitation");
        }

        // 2. Exchange code for tokens
        var (idToken, accessToken) = await _googleOAuthService.ExchangeCodeForTokensAsync(
            request.Code, verifier);

        // 3. Verify ID token
        var claims = await _googleOAuthService.VerifyIdTokenAsync(idToken);

        // 4. Extract user info
        var (googleId, email, firstName, lastName, picture) =
            _googleOAuthService.ExtractUserInfo(claims);

        // 5. Accept invitation
        var user = await _mediator.Send(new AcceptInvitationCommand { ... });

        // 6. Return success URL
        return new HandleOAuthCallbackResponse {
            RedirectUrl = $"{frontendUrl}/invitation/success?user_id={user.Id}",
            IsSuccess = true,
            Message = "Invitation accepted successfully"
        };
    }
}
```

### 5. API Gateway Configuration

The API Gateway should:
1. Route `/api/invitations/accept-oauth` to gRPC service
2. Route `/api/auth/google/callback` to gRPC service
3. Check response `redirect_url` field
4. Perform HTTP 302 redirect to the URL

**Example Gateway Logic:**
```csharp
if (grpcResponse.RedirectUrl != null)
{
    return Redirect(grpcResponse.RedirectUrl); // HTTP 302
}
```

## Configuration

Add to `appsettings.Development.json`:

```json
{
  "Authentication": {
    "Google": {
      "ClientId": "YOUR_GOOGLE_CLIENT_ID",
      "ClientSecret": "YOUR_GOOGLE_CLIENT_SECRET",
      "RedirectUri": "https://localhost:5248/api/auth/google/callback"
    }
  },
  "ClientApp": "https://localhost:3000"
}
```

**Important:** Configure redirect URI in Google Cloud Console:
1. Go to Google Cloud Console → APIs & Services → Credentials
2. Select your OAuth 2.0 Client ID
3. Add `https://localhost:5248/api/auth/google/callback` to Authorized redirect URIs
4. Save changes

## Services

### IOAuthStateService

**Implementation:** `OAuthStateService`
**Location:** `Identity.Infrastructure/Services/OAuthStateService.cs`

**Methods:**
- `CreateState(invitationToken, codeVerifier)`: Creates encrypted state
- `ValidateState(encryptedState, out invitationToken, out codeVerifier)`: Validates and decrypts state

**Security:** Uses ASP.NET Core Data Protection API with purpose string isolation

### IGoogleOAuthService

**Implementation:** `GoogleOAuthService`
**Location:** `Identity.Infrastructure/Services/GoogleOAuthService.cs`

**Methods:**
- `GeneratePKCEChallenge()`: Generates code verifier and challenge
- `BuildAuthorizationUrl(state, codeChallenge)`: Builds OAuth URL
- `ExchangeCodeForTokensAsync(code, codeVerifier)`: Exchanges code for tokens
- `VerifyIdTokenAsync(idToken)`: Verifies ID token signature and claims
- `ExtractUserInfo(claims)`: Extracts user information from claims

**Security:** Implements RFC 7636 (PKCE) and verifies JWT signatures

## Frontend Changes Required

The frontend should create two pages:

### 1. Success Page (`/invitation/success`)

```tsx
function InvitationSuccess() {
  const searchParams = new URLSearchParams(window.location.search);
  const userId = searchParams.get('user_id');

  return (
    <div>
      <h1>Welcome! Your account has been created.</h1>
      <p>User ID: {userId}</p>
      <button onClick={() => window.location.href = '/login'}>
        Go to Login
      </button>
    </div>
  );
}
```

### 2. Error Page (`/invitation/error`)

```tsx
function InvitationError() {
  const searchParams = new URLSearchParams(window.location.search);
  const errorMessage = searchParams.get('message');

  return (
    <div>
      <h1>Invitation Error</h1>
      <p>{errorMessage}</p>
      <button onClick={() => window.location.href = '/'}>
        Go Home
      </button>
    </div>
  );
}
```

**Important:** Frontend does NOT need to:
- ❌ Handle OAuth flow
- ❌ Store or process ID tokens
- ❌ Call Google APIs
- ❌ Validate tokens
- ❌ Make gRPC calls (API Gateway handles everything)

Everything is handled by the backend gRPC service!

## Security Checklist

- [x] ID tokens never exposed to frontend
- [x] PKCE prevents authorization code interception
- [x] State is signed and encrypted (tamper-proof)
- [x] State has 5-minute expiration
- [x] ID token signature verified
- [x] Issuer and audience validated
- [x] Token expiration checked
- [x] HTTPS enforced in production
- [x] Minimal information leaked to frontend
- [x] gRPC type safety via proto contracts
- [x] API Gateway handles all HTTP concerns

## Testing

### Manual Testing Steps

1. **Setup:**
   - Configure Google OAuth credentials
   - Update `appsettings.Development.json`
   - Configure API Gateway routes
   - Run Identity.API gRPC service

2. **Create Test Invitation:**
   ```bash
   # Use bulk provisioning API to create invitation
   ```

3. **Test Flow:**
   - Access: `https://apigateway/api/invitations/accept-oauth?token=<TOKEN>`
   - Should get redirect to Google login
   - Login with Google account
   - Should redirect back to callback endpoint
   - Should redirect to frontend success page

4. **Verify:**
   - User created in database
   - Invitation marked as accepted
   - License assigned
   - OrganizationUser created

### Testing with gRPC Client

```csharp
// Direct gRPC call
var client = new GrpcInvitation.GrpcInvitationClient(channel);

var response = await client.InitiateInvitationAcceptanceAsync(
    new InitiateInvitationAcceptanceRequest { Token = "..." });

Console.WriteLine($"Redirect to: {response.RedirectUrl}");
```

### Testing via HTTP (Gateway)

```bash
# Initiate flow
curl -i "https://apigateway/api/invitations/accept-oauth?token=abc123"
# Should return redirect URL or HTTP 302

# Callback
curl -i "https://apigateway/api/auth/google/callback?code=xxx&state=yyy"
# Should return redirect URL or HTTP 302
```

## Error Scenarios to Test

- ❌ Invalid invitation token
- ❌ Expired invitation token
- ❌ Tampered OAuth state
- ❌ Expired OAuth state (after 5 minutes)
- ❌ OAuth error from Google
- ❌ Invalid authorization code
- ❌ Token verification failure
- ❌ gRPC service unavailable

## Advantages of gRPC Approach

1. **Unified Architecture:** All services use gRPC
2. **Type Safety:** Proto contracts prevent errors
3. **Performance:** Protobuf binary format
4. **Backward Compatibility:** Proto versioning
5. **Multi-Client:** Same service for gRPC and HTTP
6. **Gateway Integration:** Seamless routing
7. **Code Generation:** Auto-generated clients
8. **Streaming Support:** Can add streaming later if needed

## Migration from REST Controller

If you had a REST controller:

1. **Remove Controller:** Delete `InvitationController.cs`
2. **Proto Already Updated:** `invitation.proto` has new methods
3. **gRPC Service Implemented:** `InvitationGrpcService` has methods
4. **Update Gateway:** Route to gRPC service
5. **Update Email Templates:** Links remain same (Gateway handles routing)

## Troubleshooting

### "gRPC method not found"
- Rebuild Shared project to regenerate proto code
- Verify method name matches proto definition
- Check service registration in Program.cs

### "Invalid OAuth callback parameters"
- State or code missing from callback
- Check Google Cloud Console redirect URI configuration
- Verify Gateway correctly forwards query parameters

### "Invalid or expired OAuth state"
- State expired (>5 minutes)
- State was tampered with
- Data Protection keys changed (app restart with ephemeral keys)

### "Failed to exchange authorization code"
- Invalid client credentials
- Redirect URI mismatch
- PKCE verification failed

## Performance Considerations

- gRPC is faster than REST (binary protocol)
- OAuth state encryption/decryption: <1ms
- PKCE generation: <1ms
- ID token verification: ~50-100ms (JWKS call, cached)
- Overall flow: ~200-300ms overhead vs direct token exchange

## References

- [RFC 6749: OAuth 2.0](https://datatracker.ietf.org/doc/html/rfc6749)
- [RFC 7636: PKCE](https://datatracker.ietf.org/doc/html/rfc7636)
- [Google OAuth 2.0 Documentation](https://developers.google.com/identity/protocols/oauth2)
- [ASP.NET Core Data Protection](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/)
- [gRPC for .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/)
- [gRPC HTTP Transcoding](https://learn.microsoft.com/en-us/aspnet/core/grpc/httpapi)
