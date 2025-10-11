# Identity API - StudentController

Base route: `/api/Student`

Authentication: Bearer JWT. Inherits `[Authorize]` from `BaseApiController`.

## Endpoints

- POST `/api/Student/profile`
  - Summary: Create current user's student profile
  - Body: `CreateStudentProfileCommand`
  - 200: `ApiResult<Guid>`

- PUT `/api/Student/profile`
  - Summary: Update current user's student profile
  - Body: `UpdateStudentProfileCommand`
  - 200: `ApiResult<string>`

- GET `/api/Student/profile/{userId}`
  - Summary: Get student profile by user ID
  - 200: `ApiResult<GetStudentProfileResponse>`

- GET `/api/Student/profile/me`
  - Summary: Get current user's student profile
  - 200: `ApiResult<GetStudentProfileResponse>`

- GET `/api/Student` (Admin,Teacher)
  - Summary: Get all students with pagination and filters
  - Query: `pageNumber`, `pageSize`, `orderBy`, `sortDirection`, `isProfileComplete`, `hasMajor`, `isAdult`
  - 200: `ApiResult<GetAllStudentsResponse>`

- GET `/api/Student/search` (Admin,Teacher)
  - Summary: Search students by `major` and `searchTerm`
  - Query: `pageNumber`, `pageSize`, `major`, `searchTerm`
  - 200: `ApiResult<PageList<StudentSummaryDto>>`

- GET `/api/Student/age-range` (Admin,Teacher)
  - Summary: List students filtered by age range
  - Query: `pageNumber`, `pageSize`, `minAge`, `maxAge`
  - 200: `ApiResult<PageList<StudentSummaryDto>>`

- PUT `/api/Student/major`
  - Summary: Update current user's major
  - Body: `UpdateStudentMajorRequest`
  - 200: `ApiResult<string>`

- GET `/api/Student/profile/completion-status`
  - Summary: Get current student's profile completion status
  - 200: `ApiResult<ProfileCompletionDto>`

- GET `/api/Student/age`
  - Summary: Get current student's age
  - 200: `ApiResult<int>`

## Example requests

- Create profile
```bash
curl -X POST "$BASE_URL/api/Student/profile" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d '{
    "firstName": "Jane",
    "lastName": "Doe",
    "dateOfBirth": "2007-05-01T00:00:00Z",
    "bio": "...",
    "major": "STEM"
  }'
```

- Update major
```bash
curl -X PUT "$BASE_URL/api/Student/major" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d '{ "major": "Computer Science" }'
```

## Schemas

- CreateStudentProfileCommand
```json
{
  "firstName": "string",
  "lastName": "string",
  "dateOfBirth": "ISO8601",
  "bio": "string|null",
  "major": "string|null"
}
```

- UpdateStudentProfileCommand
```json
{
  "firstName": "string|null",
  "lastName": "string|null",
  "dateOfBirth": "ISO8601|null",
  "bio": "string|null",
  "major": "string|null"
}
```

- UpdateStudentMajorRequest
```json
{ "major": "string|null" }
```

- GetStudentProfileResponse (subset)
```json
{
  "userId": "guid",
  "email": "string",
  "userName": "string",
  "fullName": "string",
  "dateOfBirth": "ISO8601",
  "age": 18,
  "bio": "string|null",
  "major": "string|null",
  "isProfileComplete": true
}
```
