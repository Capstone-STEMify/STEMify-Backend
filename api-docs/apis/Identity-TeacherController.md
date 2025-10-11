# Identity API - TeacherController

Base route: `/api/Teacher`

Authentication: Bearer JWT. Inherits `[Authorize]` from `BaseApiController`.

## Endpoints

- POST `/api/Teacher/profile`
  - Summary: Create current user's teacher profile
  - Body: `CreateTeacherProfileCommand`
  - 200: `ApiResult<Guid>`

- PUT `/api/Teacher/profile`
  - Summary: Update current user's teacher profile
  - Body: `UpdateTeacherProfileCommand`
  - 200: `ApiResult<string>`

- GET `/api/Teacher/profile/{userId}`
  - Summary: Get teacher profile by user ID
  - 200: `ApiResult<GetTeacherProfileResponse>`

- GET `/api/Teacher/profile/me`
  - Summary: Get current user's teacher profile
  - 200: `ApiResult<GetTeacherProfileResponse>`

- GET `/api/Teacher` (Admin)
  - Summary: Get all teachers with pagination and filters
  - Query: `pageNumber`, `pageSize`, `orderBy`, `sortDirection`, `isProfileComplete`, `hasSpecialization`
  - 200: `ApiResult<GetAllTeachersResponse>`

- GET `/api/Teacher/search` (Admin)
  - Summary: Search teachers by specialization
  - Query: `pageNumber`, `pageSize`, `specialization`, `searchTerm`
  - 200: `ApiResult<PageList<TeacherSummaryDto>>`

- PUT `/api/Teacher/specialization`
  - Summary: Update current user's specialization
  - Body: `UpdateTeacherSpecializationRequest`
  - 200: `ApiResult<string>`

- GET `/api/Teacher/profile/completion-status`
  - Summary: Get current teacher's profile completion status
  - 200: `ApiResult<ProfileCompletionDto>`

## Example requests

- Create profile
```bash
curl -X POST "$BASE_URL/api/Teacher/profile" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Smith",
    "bio": "...",
    "specialization": "Physics"
  }'
```

- Update specialization
```bash
curl -X PUT "$BASE_URL/api/Teacher/specialization" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d '{ "specialization": "Mathematics" }'
```

## Schemas

- CreateTeacherProfileCommand
```json
{
  "firstName": "string",
  "lastName": "string",
  "bio": "string|null",
  "specialization": "string|null"
}
```

- UpdateTeacherProfileCommand
```json
{
  "firstName": "string|null",
  "lastName": "string|null",
  "bio": "string|null",
  "specialization": "string|null"
}
```

- UpdateTeacherSpecializationRequest
```json
{ "specialization": "string|null" }
```

- GetTeacherProfileResponse (subset)
```json
{
  "id": "guid",
  "userId": "guid",
  "email": "string",
  "userName": "string",
  "fullName": "string",
  "dateOfBirth": "ISO8601",
  "bio": "string|null",
  "specialization": "string|null",
  "isProfileComplete": true
}
```
