# Resource API - AIController (SSE streaming)

Base route: `/api/ai`

All endpoints stream Server-Sent Events (`text/event-stream`). Responses are a sequence of `data: ...` chunks and a final `event: done`.

## Endpoints

- POST `/api/ai/general-question`
  - Summary: Answer general STEM questions with streaming response
  - Body: `GeneralQuestionRequest`
  - SSE stream of text chunks; ends with `event: done`

- POST `/api/ai/course-recommendations`
  - Summary: Generate course recommendations with streaming response
  - Body: `CourseRecommendationRequest`
  - SSE stream of text chunks; ends with `event: done`

- POST `/api/ai/lesson-summary`
  - Summary: Summarize lesson content with streaming response
  - Body: `LessonSummaryRequest`
  - SSE stream of text chunks; ends with `event: done`

## Example (curl)

```bash
curl -N -X POST "$BASE_URL/api/ai/general-question" \
  -H "Content-Type: application/json" \
  -d '{"userPrompt":"Explain Newton\'s laws"}'
```

## Schemas

- GeneralQuestionRequest
```json
{ "userPrompt": "string" }
```

- CourseRecommendationRequest
```json
{ "userPrompt": "string" }
```

- LessonSummaryRequest
```json
{ "lessonId": 0 }
```
