# Identity API - UserController

Base route: `/api/User`

Authentication: Bearer JWT. Global `[Authorize]` with role-based restrictions per endpoint.

## Endpoints

- POST `/api/User` (Admin)
  - Summary: Create a new user
  - Body: `CreateUserCommand`
  - 201: `ApiResult<Guid>`
  - curl:
    ```bash
    curl -X POST "$BASE_URL/api/User" \
      -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
      -d '{
        "email":"user@example.com",
        "userName":"username",
        "firstName":"First","lastName":"Last",
        "password":"Secure123!",
        "role":"Student",
        "bio":"...",
        "specialization":"...",
        "dateOfBirth":"2005-01-01T00:00:00Z",
        "major":"STEM"
      }'
    ```

- GET `/api/User/{userId}`
  - Summary: Get user information by ID
  - 200: `ApiResult<UserInfoDto>`
  - curl:
    ```bash
    curl -H "Authorization: Bearer $TOKEN" "$BASE_URL/api/User/$USER_ID"
    ```

- GET `/api/User/me`
  - Summary: Get current user's information
  - 200: `ApiResult<UserInfoDto>`

- GET `/api/User/userinfo`
  - Summary: OAuth-style userinfo from claims and scopes
  - 200: `ApiResult<UserInfoResponseDto>`

- GET `/api/User/active` (Admin)
  - Summary: List active users, filter by `userType`
  - Query: `userType` (optional)
  - 200: `ApiResult<IEnumerable<ActiveUserDto>>`

- PUT `/api/User/{userId}` (Admin)
  - Summary: Update user
  - Body: `UpdateUserRequest`
  - 200: `ApiResult<bool>`

- DELETE `/api/User/{userId}` (Admin)
  - Summary: Soft delete user
  - 200: `ApiResult<bool>`

- PUT `/api/User/{userId}/password`
  - Summary: Change password (self or Admin)
  - Body: `ChangePasswordRequest`
  - 200: `ApiResult<bool>`

- GET `/api/User/exists`
  - Summary: Check if user exists by email
  - Query: `email` (required)
  - 200: `ApiResult<bool>` (currently placeholder)

- GET `/api/User/{userId}/roles` (Admin)
  - Summary: Get user roles
  - 200: `ApiResult<IEnumerable<string>>` (placeholder)

- GET `/api/User/by-type/{userType}` (Admin)
  - Summary: Get users by type with pagination
  - Query: `page`, `pageSize`
  - 200: `ApiResult<PagedResult<UserSummaryDto>>`

- GET `/api/User/teachers/by-specialization` (Admin)
  - Summary: Get teachers by specialization with pagination
  - Query: `specialization` (required), `page`, `pageSize`
  - 200: `ApiResult<PagedResult<TeacherSummaryDto>>`

- GET `/api/User/students/by-major` (Admin,Teacher)
  - Summary: Get students by major with pagination
  - Query: `major` (required), `page`, `pageSize`
  - 200: `ApiResult<PagedResult<StudentSummaryDto>>`

- GET `/api/User/students/by-age-range` (Admin,Teacher)
  - Summary: Get students by age range with pagination
  - Query: `minAge`, `maxAge`, `page`, `pageSize`
  - 200: `ApiResult<PagedResult<StudentSummaryDto>>`

## Schemas

- CreateUserCommand
```json
{
  "email": "string",
  "userName": "string",
  "firstName": "string",
  "lastName": "string",
  "password": "string",
  "role": "Guest|Student|Teacher|Staff|Admin",
  "bio": "string",
  "specialization": "string",
  "dateOfBirth": "ISO8601",
  "major": "string"
}
```

- UpdateUserRequest
```json
{
  "email": "string|null",
  "userName": "string|null",
  "fullName": "string|null"
}
```

- ChangePasswordRequest
```json
{
  "currentPassword": "string",
  "newPassword": "string",
  "confirmPassword": "string"
}
```

- UserInfoDto (subset)
```json
{
  "sub": "string",
  "email": "string",
  "emailVerified": true,
  "userName": "string",
  "name": "string",
  "firstName": "string",
  "lastName": "string",
  "userType": "student|teacher",
  "specialization": "string",
  "major": "string",
  "bio": "string",
  "age": 18
}
```

- PagedResult<T>
```json
{
  "items": ["T"],
  "totalCount": 0,
  "page": 1,
  "pageSize": 10,
  "totalPages": 1,
  "hasNextPage": false,
  "hasPreviousPage": false
}
```

- ApiResult<T>
```json
{
  "isSucceeded": true,
  "message": "string",
  "statusCode": 200,
  "data": {}
}
```
