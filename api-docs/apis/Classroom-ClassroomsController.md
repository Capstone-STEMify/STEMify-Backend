# Classroom API - ClassroomsController

Base route: `/api/Classrooms`

## Endpoints

- GET `/api/Classrooms`
  - Summary: List classrooms with paging and filters
  - Query: `pageNumber`, `pageSize`, `orderBy`, `sortDirection`, `search`, `teacherId`, `status`
  - 200: `ApiSuccessResult<PageList<ClassroomModel>>`

- GET `/api/Classrooms/{id}`
  - Summary: Get classroom by ID
  - 200: `ApiSuccessResult<ClassroomModel>`

- POST `/api/Classrooms`
  - Summary: Create a classroom
  - Body: multipart/form-data `CreateClassroomCommand`
  - 201: `ApiSuccessResult<ClassroomModel>` (with Location header via `CreatedAtAction`)

## Example requests

- List
```bash
curl "$BASE_URL/api/Classrooms?pageNumber=1&pageSize=10&search=physics"
```

- Create
```bash
curl -X POST "$BASE_URL/api/Classrooms" \
  -F "name=Physics 101" \
  -F "grade=10" \
  -F "description=Introductory class" \
  -F "startDate=2025-09-01" \
  -F "endDate=2026-05-30" \
  -F "teacherId=00000000-0000-0000-0000-000000000001"
```

## Schemas

- ClassroomParams (query)
```json
{
  "pageNumber": 1,
  "pageSize": 10,
  "orderBy": "string|null",
  "sortDirection": "Asc|Desc",
  "search": "string|null",
  "teacherId": "guid|null",
  "status": "Active|Inactive|Archived|Deleted|null"
}
```

- CreateClassroomCommand (form fields)
```json
{
  "name": "string",
  "grade": "string",
  "description": "string|null",
  "startDate": "YYYY-MM-DD",
  "endDate": "YYYY-MM-DD",
  "teacherId": "guid",
  "coverImageUrl": "string|null"
}
```

- ClassroomModel (subset)
```json
{
  "id": 0,
  "name": "string",
  "grade": "string",
  "description": "string|null",
  "startDate": "YYYY-MM-DD",
  "endDate": "YYYY-MM-DD",
  "teacher": {"id":"guid","fullName":"string"},
  "classCode": "string",
  "coverImageUrl": "string|null",
  "status": "string",
  "numberOfStudents": 0,
  "students": [{"id":"guid","fullName":"string"}]
}
```
