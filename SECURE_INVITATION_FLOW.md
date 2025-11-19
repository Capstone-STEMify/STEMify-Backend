# Secure Invitation Acceptance Flow (Backend-Driven OAuth)

## Overview

This document describes the secure, backend-driven Google OAuth flow for accepting invitations. The key security principle is that **ID tokens never touch the frontend**, eliminating many attack vectors.

## Security Improvements

### Old Flow (Insecure)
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

### New Flow (Secure)
1. ✅ Backend receives invitation token directly
2. ✅ Backend creates signed, encrypted state with PKCE
3. ✅ Backend redirects to Google OAuth
4. ✅ Google redirects to backend with code
5. ✅ Backend verifies everything, creates user
6. ✅ Backend redirects to frontend with minimal context
7. ✅ **Security Features:**
   - ID token never leaves backend
   - State is signed and encrypted (Data Protection API)
   - PKCE prevents authorization code interception
   - Time-limited state (5 minutes)
   - Minimal frontend exposure

## Flow Diagram

```
┌─────────┐                ┌─────────┐                ┌────────┐                ┌──────────┐
│  User   │                │ Backend │                │ Google │                │ Frontend │
└────┬────┘                └────┬────┘                └───┬────┘                └────┬─────┘
     │                          │                         │                          │
     │ 1. Click invitation link │                         │                          │
     │ (in email with token)    │                         │                          │
     ├─────────────────────────>│                         │                          │
     │                          │                         │                          │
     │                          │ 2. Validate token       │                          │
     │                          │    Generate PKCE        │                          │
     │                          │    Create signed state  │                          │
     │                          │                         │                          │
     │ 3. 302 Redirect          │                         │                          │
     │<─────────────────────────┤                         │                          │
     │                          │                         │                          │
     │ 4. User authenticates    │                         │                          │
     ├──────────────────────────┼────────────────────────>│                          │
     │                          │                         │                          │
     │ 5. 302 Redirect with code│                         │                          │
     │<─────────────────────────┼─────────────────────────┤                          │
     │                          │                         │                          │
     │ 6. Callback with code    │                         │                          │
     ├─────────────────────────>│                         │                          │
     │                          │                         │                          │
     │                          │ 7. Verify state (decrypt)                          │
     │                          │    Exchange code for tokens                        │
     │                          │    (with PKCE verifier) │                          │
     │                          ├────────────────────────>│                          │
     │                          │                         │                          │
     │                          │ 8. ID token + access token                         │
     │                          │<────────────────────────┤                          │
     │                          │                         │                          │
     │                          │ 9. Verify ID token      │                          │
     │                          │    Extract user claims  │                          │
     │                          │    Accept invitation    │                          │
     │                          │    Create user account  │                          │
     │                          │                         │                          │
     │ 10. 302 to frontend      │                         │                          │
     │<─────────────────────────┤                         │                          │
     │                          │                         │                          │
     │ 11. Success page         │                         │                          │
     ├──────────────────────────┼─────────────────────────┼─────────────────────────>│
     │                          │                         │                          │
```

## Implementation Details

### 1. Email Link Format

```
https://api.example.com/api/invitations/accept?token=<INVITATION_TOKEN>
```

**Note:** Link points directly to backend, not frontend!

### 2. OAuth State Structure

The state parameter contains encrypted and signed data:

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

This prevents authorization code interception attacks.

### 4. ID Token Verification

The backend verifies:
- ✅ Signature (JWS verification)
- ✅ Issuer (`https://accounts.google.com`)
- ✅ Audience (matches configured Client ID)
- ✅ Expiration time
- ✅ Required claims present

### 5. Frontend Redirect URLs

**Success:**
```
https://localhost:3000/invitation/success?user_id=<USER_ID>
```

**Error:**
```
https://localhost:3000/invitation/error?message=<ERROR_MESSAGE>
```

Frontend receives minimal context - just success/failure and user ID.

## API Endpoints

### GET /api/invitations/accept

**Description:** Initiates the invitation acceptance flow

**Parameters:**
- `token` (query): Invitation token from email

**Response:** 302 Redirect to Google OAuth

**Example:**
```
GET /api/invitations/accept?token=abc123...
→ 302 Redirect to https://accounts.google.com/o/oauth2/v2/auth?...
```

### GET /api/auth/google/callback

**Description:** Handles OAuth callback from Google

**Parameters:**
- `code` (query): Authorization code from Google
- `state` (query): Encrypted state containing invitation token
- `error` (query, optional): OAuth error

**Response:** 302 Redirect to frontend

**Example:**
```
GET /api/auth/google/callback?code=xyz789...&state=encrypted_state
→ 302 Redirect to https://localhost:3000/invitation/success?user_id=<USER_ID>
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

**Important:** You must configure the redirect URI in Google Cloud Console:
1. Go to Google Cloud Console → APIs & Services → Credentials
2. Select your OAuth 2.0 Client ID
3. Add `https://localhost:5248/api/auth/google/callback` to Authorized redirect URIs
4. Save changes

## Services

### IOAuthStateService

**Purpose:** Create and validate signed, encrypted OAuth state

**Methods:**
- `CreateState(invitationToken, codeVerifier)`: Creates encrypted state
- `ValidateState(encryptedState, out invitationToken, out codeVerifier)`: Validates and decrypts state

**Security:** Uses ASP.NET Core Data Protection API with purpose string isolation

### IGoogleOAuthService

**Purpose:** Handle Google OAuth 2.0 flow with PKCE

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
// Example React component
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

Everything is handled by the backend!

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
- [x] No sensitive data in URL parameters (except minimal context)

## Testing

### Manual Testing Steps

1. **Setup:**
   - Configure Google OAuth credentials
   - Update `appsettings.Development.json`
   - Run Identity.API service

2. **Create Test Invitation:**
   ```bash
   # Use bulk provisioning API to create invitation
   # or insert directly into database
   ```

3. **Test Flow:**
   - Click invitation link: `https://localhost:5248/api/invitations/accept?token=<TOKEN>`
   - Should redirect to Google login
   - Login with Google account
   - Should redirect back to callback endpoint
   - Should redirect to frontend success page

4. **Verify:**
   - User created in database
   - Invitation marked as accepted
   - License assigned
   - OrganizationUser created

### Error Scenarios to Test

- ❌ Invalid invitation token
- ❌ Expired invitation token
- ❌ Tampered OAuth state
- ❌ Expired OAuth state (after 5 minutes)
- ❌ OAuth error from Google
- ❌ Invalid authorization code
- ❌ Token verification failure

## Migration from Old Flow

If you have existing frontend code using the old flow:

1. **Update Email Templates:**
   - Change links from frontend URL to backend URL
   - Old: `https://app.example.com/accept-invitation?token=...`
   - New: `https://api.example.com/api/invitations/accept?token=...`

2. **Remove Frontend OAuth Logic:**
   - Delete Google OAuth SDK initialization
   - Remove ID token handling code
   - Remove AcceptInvitation API calls

3. **Create Frontend Pages:**
   - Add `/invitation/success` page
   - Add `/invitation/error` page

4. **Test Thoroughly:**
   - Test complete flow end-to-end
   - Test all error scenarios
   - Verify no frontend errors in console

## Performance Considerations

- OAuth state encryption/decryption is fast (<1ms)
- PKCE challenge generation is fast (<1ms)
- ID token verification requires HTTP call to Google JWKS endpoint (cached)
- Overall flow adds ~200-300ms compared to direct token exchange

## Troubleshooting

### "Invalid OAuth callback parameters"
- State or code missing from callback
- Check Google Cloud Console redirect URI configuration

### "Invalid or expired OAuth state"
- State expired (>5 minutes)
- State was tampered with
- Data Protection keys changed (app restart with ephemeral keys)

### "Failed to exchange authorization code"
- Invalid client credentials
- Redirect URI mismatch
- PKCE verification failed

### "ID token verification failed"
- Token signature invalid
- Token expired
- Issuer or audience mismatch
- Check system clock synchronization

## References

- [RFC 6749: OAuth 2.0](https://datatracker.ietf.org/doc/html/rfc6749)
- [RFC 7636: PKCE](https://datatracker.ietf.org/doc/html/rfc7636)
- [Google OAuth 2.0 Documentation](https://developers.google.com/identity/protocols/oauth2)
- [ASP.NET Core Data Protection](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/)
- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
