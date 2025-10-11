# Identity Service Types

## Enums

- UserRole: `Guest|Student|Teacher|Staff|Admin`
- UserStatus: `Pending|Active|Disabled|Deleted|Locked`

## DTOs

- UserInfoDto
```json
{
  "sub": "string",
  "email": "string|null",
  "emailVerified": true,
  "userName": "string|null",
  "name": "string|null",
  "firstName": "string|null",
  "lastName": "string|null",
  "givenName": "string|null",
  "familyName": "string|null",
  "picture": "string|null",
  "locale": "string|null",
  "status": "Pending|Active|Disabled|Deleted|Locked",
  "userType": "student|teacher|null",
  "specialization": "string|null",
  "major": "string|null",
  "bio": "string|null",
  "age": 0
}
```

- UserSummaryDto
```json
{
  "id": "guid",
  "email": "string",
  "userName": "string",
  "fullName": "string",
  "firstName": "string",
  "lastName": "string",
  "userType": "string",
  "status": "string",
  "createdAt": "ISO8601",
  "lastLoginAt": "ISO8601|null",
  "bio": "string|null",
  "specialization": "string|null",
  "major": "string|null",
  "age": 0
}
```

- TeacherSummaryDto
```json
{
  "id": "guid",
  "email": "string",
  "userName": "string",
  "fullName": "string",
  "firstName": "string",
  "lastName": "string",
  "status": "string",
  "createdAt": "ISO8601",
  "lastLoginAt": "ISO8601|null",
  "bio": "string|null",
  "specialization": "string|null",
  "isProfileComplete": true
}
```

- StudentSummaryDto
```json
{
  "id": "guid",
  "email": "string",
  "userName": "string",
  "fullName": "string",
  "firstName": "string",
  "lastName": "string",
  "status": "string",
  "createdAt": "ISO8601",
  "lastLoginAt": "ISO8601|null",
  "bio": "string|null",
  "major": "string|null",
  "dateOfBirth": "ISO8601",
  "age": 0,
  "isAdult": true,
  "isProfileComplete": true
}
```

- GetStudentProfileResponse
```json
{
  "userId": "guid",
  "email": "string",
  "userName": "string",
  "firstName": "string",
  "lastName": "string",
  "fullName": "string",
  "dateOfBirth": "ISO8601",
  "age": 0,
  "bio": "string|null",
  "major": "string|null",
  "createdAt": "ISO8601",
  "updatedAt": "ISO8601|null",
  "lastLoginAt": "ISO8601|null",
  "isProfileComplete": true,
  "hasMajor": true,
  "isAdult": true
}
```

- GetTeacherProfileResponse
```json
{
  "id": "guid",
  "userId": "guid",
  "email": "string",
  "userName": "string",
  "firstName": "string",
  "lastName": "string",
  "fullName": "string",
  "phoneNumber": "string|null",
  "dateOfBirth": "ISO8601",
  "bio": "string|null",
  "specialization": "string|null",
  "createdAt": "ISO8601",
  "updatedAt": "ISO8601|null",
  "lastLoginAt": "ISO8601|null",
  "isProfileComplete": true,
  "hasSpecialization": true
}
```

- ProfileCompletionDto
```json
{
  "completionPercentage": 0,
  "totalFields": 0,
  "completedFields": 0,
  "missingFields": ["..."]
}
```
