# Identity.Web - AuthorizationController (OpenID Connect)

Base route: `/connect`

## Endpoints

- GET/POST `/connect/authorize`
  - Summary: OAuth2/OIDC Authorization Endpoint (authorization code flow)
  - Auth: App cookie via ASP.NET Identity
  - Behavior: Handles consent; supports implicit consent; redirects for login or consent as needed.
  - Notes: Scopes in `scope` param; supports `prompt=none` handling.

- POST `/connect/token`
  - Summary: OAuth2 Token Endpoint
  - Body (x-www-form-urlencoded): per grant type
    - authorization_code: `grant_type`, `code`, `redirect_uri`, `client_id`
    - refresh_token: `grant_type`, `refresh_token`, `client_id`
  - Response: Tokens via OpenIddict

- GET/POST `/connect/userinfo`
  - Summary: OIDC UserInfo Endpoint
  - Auth: Bearer token (OpenIddict)
  - Response: Claims payload including TPT-specific fields like `user_type`, `specialization`, `major`, `bio`, `age` based on scopes

## Example flows

- Authorization Code
```text
1) Browser -> GET /connect/authorize?client_id=...&redirect_uri=...&response_type=code&scope=openid profile email&state=...
2) If unauthenticated -> redirect to /Account/Login; else consent if required
3) On success -> redirect to redirect_uri?code=...&state=...
4) Exchange code at /connect/token for access/refresh/id tokens
```

- Token exchange (curl)
```bash
curl -X POST "$IDP_BASE/connect/token" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "grant_type=authorization_code&code=$CODE&redirect_uri=$REDIRECT_URI&client_id=$CLIENT_ID"
```
