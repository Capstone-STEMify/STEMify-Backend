# Building Blocks and Common Types

## ApiResult and Variants

- ApiResult
```json
{ "isSucceeded": true, "message": "string", "statusCode": 200 }
```

- ApiResult<T>
```json
{ "isSucceeded": true, "message": "string", "statusCode": 200, "data": {} }
```

- ApiSuccessResult<T>
```json
{ "isSucceeded": true, "message": "success", "statusCode": 200, "data": {} }
```

- ApiErrorResult
```json
{ "isSucceeded": false, "message": "string", "statusCode": 400, "errors": ["..."], "details": "string|null" }
```

## PagingRequestParam

Common query parameters inherited by paging queries:
- `pageNumber` (default 1)
- `pageSize` (default 10, max 50)
- `orderBy` (optional)
- `sortDirection` (Asc|Desc)

## PagedResult<T>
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

## PageList<T>

Pagination envelope used by Classroom and list endpoints:
```json
{
  "items": ["T"],
  "pageNumber": 1,
  "pageSize": 10,
  "totalCount": 0,
  "currentPageSize": 0,
  "currentStartIndex": 0,
  "currentEndIndex": 0,
  "totalPages": 0,
  "hasPrevious": false,
  "hasNext": false
}
```
