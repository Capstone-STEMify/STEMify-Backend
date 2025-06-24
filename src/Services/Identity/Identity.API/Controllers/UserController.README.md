# UserController API Documentation

## Overview
The UserController provides essential user management APIs for the STEMify Identity service. It follows the CQRS pattern using MediatR and implements consistent error handling through global middleware.

## Base Route
```
/api/User
```

## Authentication & Authorization
- Most endpoints require JWT authentication
- Admin-only endpoints require `Admin` role
- Some endpoints allow users to access their own data

## API Endpoints

### 1. Create User
```http
POST /api/User
Authorization: Bearer {token} (Admin role required)
Content-Type: application/json

{
    "email": "user@example.com",
    "userName": "username",
    "password": "SecurePassword123",
    "role": "Student", // or "Teacher"
    "fullName": "Full Name"
}
```

**Response (201):**
```json
{
    "isSucceeded": true,
    "message": "User created successfully",
    "statusCode": 201,
    "data": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

### 2. Get User by ID
```http
GET /api/User/{userId}
Authorization: Bearer {token}
```

**Response (200):**
```json
{
    "isSucceeded": true,
    "message": "Operation completed successfully",
    "statusCode": 200,
    "data": {
        "sub": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "email": "user@example.com",
        "emailVerified": true,
        "name": "Full Name",
        "givenName": "First",
        "familyName": "Last",
        "picture": null,
        "locale": null
    }
}
```

### 3. Get Current User Info
```http
GET /api/User/me
Authorization: Bearer {token}
```

Returns the authenticated user's information.

### 4. Get User Info from Claims (OAuth style)
```http
GET /api/User/userinfo
Authorization: Bearer {token}
```

Returns user information based on OAuth scopes in the JWT token.

### 5. Get Active Users (Admin only)
```http
GET /api/User/active
Authorization: Bearer {token} (Admin role required)
```

**Response (200):**
```json
{
    "isSucceeded": true,
    "message": "Operation completed successfully",
    "statusCode": 200,
    "data": [
        {
            "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
            "email": "user@example.com",
            "userName": "username",
            "role": "Student"
        }
    ]
}
```

### 6. Update User
```http
PUT /api/User/{userId}
Authorization: Bearer {token} (Admin role required)
Content-Type: application/json

{
    "email": "newemail@example.com",
    "userName": "newusername",
    "fullName": "New Full Name"
}
```

### 7. Delete User (Soft Delete)
```http
DELETE /api/User/{userId}
Authorization: Bearer {token} (Admin role required)
```

Performs a soft delete by deactivating the user account.

### 8. Change Password
```http
PUT /api/User/{userId}/password
Authorization: Bearer {token}
Content-Type: application/json

{
    "currentPassword": "OldPassword123",
    "newPassword": "NewPassword456",
    "confirmPassword": "NewPassword456"
}
```

**Authorization Rules:**
- Users can change their own password
- Admins can change any user's password

### 9. Check User Exists
```http
GET /api/User/exists?email=user@example.com
```

No authentication required. Used for registration validation.

### 10. Get User Roles (Admin only)
```http
GET /api/User/{userId}/roles
Authorization: Bearer {token} (Admin role required)
```

## Building Blocks Used

### 1. ApiResult Pattern
All endpoints return consistent responses using the `ApiResult<T>` pattern from `Shared.SeedWork`:

```csharp
public class ApiResult<T>
{
    public bool IsSucceeded { get; set; }
    public string? Message { get; set; }
    public int StatusCode { get; set; }
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
}
```

### 2. CQRS with MediatR
- **Queries**: `GetUserInfoQuery`, `GetActiveUsersQuery`, `GetUserInfoFromClaimsQuery`
- **Commands**: `CreateUserCommand`, `UpdateUserCommand`, `DeleteUserCommand`, `ChangePasswordCommand`

### 3. Global Exception Middleware
Consistent error handling through `GlobalExceptionMiddleware`:
- Maps domain exceptions to appropriate HTTP status codes
- Logs errors appropriately
- Returns structured error responses

### 4. Specification Pattern
Uses the Repository + Specification pattern for data access:
- `UserByIdSpecification`
- `UserByEmailSpecification`  
- `UserByUserNameSpecification`
- `ActiveUsersSpecification`

## Error Handling

### Common Error Responses

**400 Bad Request:**
```json
{
    "isSucceeded": false,
    "message": "Validation error message",
    "statusCode": 400,
    "data": null
}
```

**401 Unauthorized:**
```json
{
    "isSucceeded": false,
    "message": "User not authenticated",
    "statusCode": 401,
    "data": null
}
```

**403 Forbidden:**
```json
{
    "isSucceeded": false,
    "message": "Access denied",
    "statusCode": 403,
    "data": null
}
```

**404 Not Found:**
```json
{
    "isSucceeded": false,
    "message": "User not found",
    "statusCode": 404,
    "data": null
}
```

## Future Enhancements

### Planned Features
1. **User roles management** - Add/remove roles from users
2. **User existence check** - Complete implementation for email validation
3. **Password reset** - Forgot password functionality
4. **Account verification** - Email verification workflow
5. **User search and filtering** - Advanced user queries with pagination

### Implementation Notes
- Some endpoints return placeholder responses for functionality not yet fully implemented
- Password change requires additional integration with ASP.NET Identity UserManager
- Global exception middleware provides consistent error handling across all endpoints

## Integration with Other Services

The UserController is designed to be used by:
- **Identity.Web** - OAuth/OpenID Connect server
- **ApiGateway** - For user management in admin panels
- **Other microservices** - For user validation and information retrieval

## Security Considerations

1. **JWT Authentication** - All sensitive endpoints require valid JWT tokens
2. **Role-based Authorization** - Admin functions protected by role checks
3. **Input Validation** - MediatR pipeline includes validation behaviors
4. **Soft Delete** - Users are deactivated rather than permanently deleted
5. **Password Security** - Integrated with ASP.NET Identity password policies 