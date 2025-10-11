# Classroom Service Types

## Enums

- ClassroomStatus: `Active|Inactive|Archived|Deleted`

## Queries and Params

- ClassroomParams (query)
```json
{
  "pageNumber": 1,
  "pageSize": 10,
  "orderBy": "string|null",
  "sortDirection": "Asc|Desc",
  "search": "string|null",
  "teacherId": "guid|null",
  "status": "ClassroomStatus|null"
}
```

## Models

- ClassroomModel
```json
{
  "id": 0,
  "name": "string",
  "grade": "string",
  "description": "string|null",
  "createdAt": "ISO8601",
  "updatedAt": "ISO8601",
  "startDate": "YYYY-MM-DD",
  "endDate": "YYYY-MM-DD",
  "teacher": { "id": "guid", "fullName": "string" },
  "classCode": "string",
  "coverImageUrl": "string|null",
  "status": "string",
  "numberOfStudents": 0,
  "students": [{ "id": "guid", "fullName": "string" }]
}
```

## Commands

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
