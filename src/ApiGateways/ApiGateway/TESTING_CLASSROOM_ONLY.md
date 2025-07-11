# 🧪 Testing Configuration: Classroom Service Only

## Overview
This configuration temporarily limits the API Gateway to handle only Classroom-related functionality for testing purposes.

## Changes Made

### 1. Classroom API - TLS Configuration
**File:** `src/Services/ClassroomService/Classroom.API/Program.cs`
```csharp
// Added HTTPS endpoint for Azure deployment
options.ListenAnyIP(8081, listenOptions =>
{
    listenOptions.UseHttps(); // Enable TLS/HTTPS
    listenOptions.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http1AndHttp2;
    listenOptions.UseConnectionLogging();
});
```

### 2. API Gateway - Service Registration
**File:** `src/ApiGateways/ApiGateway/Program.cs`
```csharp
// BEFORE (Full configuration)
builder.Services.AddGrpcClients(builder.Configuration);
builder.Services.AddBusinessServices(builder.Configuration);

// AFTER (Testing configuration)
builder.Services.AddClassroomGrpcClients(builder.Configuration);
builder.Services.AddClassroomBusinessServices(builder.Configuration);
```

### 3. Business Services - Classroom Only
**File:** `src/ApiGateways/Business/Extensions/DependencyInjection.cs`

Added new method `AddClassroomBusinessServices()` that only registers:
- `IClassroomBusiness`
- `IEnrollmentBusiness` 
- `IClassroomResourceBusiness`
- `IStudentProgressBusiness`
- Redis cache services

### 4. Proxy Services - Classroom Only
**File:** `src/ApiGateways/ProxyService/Extensions/DependencyInjection.cs`

Added new method `AddClassroomGrpcClients()` that only registers:
- `GrpcClassroom.GrpcClassroomClient`
- `GrpcEnrollment.GrpcEnrollmentClient`
- `GrpcStudentProgress.GrpcStudentProgressClient`
- `GrpcClassroomResource.GrpcClassroomResourceClient`

### 5. Controllers - Commented Out
The following controllers are temporarily commented out:
- `CourseController.cs`
- `CategoryController.cs`
- `AgeRangeController.cs`
- `SkillController.cs`
- `StandardController.cs`
- `LessonController.cs`
- `SectionController.cs`
- `ContentController.cs`
- `QuizController.cs`
- `QuestionController.cs`
- `AnswerController.cs`
- `NotificationController.cs`

## Active Functionality
✅ **Working Controllers:**
- `/api/classrooms` - ClassroomController
- `/api/classrooms/{id}/classroom-resources` - ClassroomResourcesController
- `/api/enrollments` - EnrollmentsController
- `/api/enrollments/{id}/lesson-progress` - StudentProgressController

## Endpoints for Testing

### Classroom Management
```http
GET /api/classrooms
GET /api/classrooms/{id}
POST /api/classrooms
PATCH /api/classrooms/{id}
DELETE /api/classrooms/{id}
```

### Classroom Resources
```http
GET /api/classrooms/{classroomId}/classroom-resources
POST /api/classrooms/{classroomId}/classroom-resources
DELETE /api/classrooms/{classroomId}/classroom-resources/{id}
```

### Enrollments
```http
GET /api/enrollments
POST /api/enrollments
DELETE /api/enrollments/{id}
```

### Student Progress
```http
PATCH /api/enrollments/{enrollmentId}/lesson-progress/{lessonId}
PATCH /api/enrollments/{enrollmentId}/lesson-progress/{lessonId}/section-progress/{sectionId}
```

## How to Restore Full Configuration

### 1. Restore API Gateway Program.cs
```csharp
// Change back to full configuration
builder.Services.AddGrpcClients(builder.Configuration);
builder.Services.AddBusinessServices(builder.Configuration);
```

### 2. Uncomment All Controllers
Remove the comment blocks `/* */` from all controller files:
- CourseController.cs
- CategoryController.cs
- AgeRangeController.cs
- SkillController.cs
- StandardController.cs
- LessonController.cs
- SectionController.cs
- ContentController.cs
- QuizController.cs
- QuestionController.cs
- AnswerController.cs
- NotificationController.cs

### 3. Remove Testing Comments
Remove the testing configuration logging from `Program.cs`:
```csharp
// Remove the 🧪 TESTING CONFIGURATION section
```

## Azure Deployment Notes
- **Port 8080:** HTTP for internal gRPC communication
- **Port 8081:** HTTPS for external API access (Azure requirement)
- TLS is now enabled to prevent Azure deployment issues

## Benefits of This Configuration
1. **Faster Startup:** Only loads necessary services
2. **Cleaner Testing:** Isolates Classroom functionality
3. **Azure Ready:** TLS enabled for cloud deployment
4. **Easy Restoration:** Clear documentation for reverting changes

---
**⚠️ Remember:** This is a temporary testing configuration. Restore full functionality before production deployment! 