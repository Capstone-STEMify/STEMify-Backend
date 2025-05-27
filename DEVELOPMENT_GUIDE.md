# STEMify Backend - Hướng Dẫn Phát Triển Microservices

## 📋 Tổng Quan Cấu Trúc Dự Án

Dự án STEMify Backend được xây dựng theo kiến trúc microservices với cấu trúc Clean Architecture và DDD (Domain-Driven Design).

## 🏗️ Cấu Trúc Thư Mục Chính

```
STEMify-Backend/
├── src/
│   ├── BuildingBlocks/          # Shared components cho tất cả services
│   └── Services/                # Các microservices
└── .github/workflows/           # CI/CD pipelines
```

## 🧱 BuildingBlocks - Shared Components

### 📂 `src/BuildingBlocks/`

Chứa các thành phần dùng chung cho tất cả microservices:

#### 📁 `Shared/`
**Mục đích**: Chứa DTOs, models và utilities dùng chung

**Cấu trúc**:
```
Shared/
├── DTOs/
│   ├── Product/              # DTOs cho Product Service
│   │   ├── CreateProductDto.cs
│   │   ├── UpdateProductDto.cs
│   │   └── ProductResponseDto.cs
│   ├── User/                 # DTOs cho User Service
│   │   ├── CreateUserDto.cs
│   │   ├── UpdateUserDto.cs
│   │   └── UserResponseDto.cs
│   └── Common/               # DTOs dùng chung
│       ├── PagedResultDto.cs
│       └── BaseResponseDto.cs
├── SeedWork/                 # Base classes, extensions
└── Services/                 # Shared service interfaces
```

**Quy tắc đặt tên**:
- Mỗi service sẽ có 1 folder riêng trong `DTOs/`
- Tên folder theo PascalCase (VD: `Product`, `User`, `Order`)
- DTOs theo pattern: `{Action}{Entity}Dto.cs`

#### 📁 `Contracts/`
**Mục đích**: Chứa interfaces, contracts cho services

**Cấu trúc**:
```
Contracts/
├── Common/
│   └── Interfaces/           # Common interfaces
├── Domains/
│   └── Interfaces/           # Domain interfaces
├── Services/                 # Service contracts
├── Configurations/           # Configuration contracts
```

#### 📁 `Infrastructure/`
**Mục đích**: Infrastructure concerns (Database, External APIs, etc.)

**Cấu trúc**:
```
Infrastructure/
├── Common/                   # Common infrastructure
├── Configurations/           # Infrastructure configurations
├── Mappings/                # AutoMapper profiles
├── Middlewares/             # Custom middlewares
└── Services/
    └── Email/               # Email service implementation
```

#### 📁 `EventBus.Messages/`
**Mục đích**: Event-driven communication messages

#### 📁 `Common.Logging/`
**Mục đích**: Logging configurations và utilities

## 🚀 Services - Microservices

### 📂 `src/Services/`

Chứa các microservices độc lập:

#### Cấu trúc cho mỗi Service (Chưa chuẩn, sẽ cập nhật lại):
```
{ServiceName}/
├── Controllers/              # API Controllers
├── Domain/                   # Domain entities, value objects
│   ├── Entities/
│   ├── ValueObjects/
│   └── Interfaces/
├── Application/              # Application layer (CQRS, Handlers)
│   ├── Commands/
│   ├── Queries/
│   ├── Handlers/
│   └── Services/
├── Infrastructure/           # Data access, external services
│   ├── Data/
│   ├── Repositories/
│   └── Services/
├── Properties/
└── Program.cs
```

## 📝 Hướng Dẫn Thêm Service Mới

### Bước 1: Tạo thư mục service
```bash
mkdir src/Services/{ServiceName}
```

### Bước 2: Tạo DTOs cho service
```bash
mkdir src/BuildingBlocks/Shared/DTOs/{ServiceName}
```

### Bước 3: Tạo các DTOs cần thiết
Trong `src/BuildingBlocks/Shared/DTOs/{ServiceName}/`:
- `Create{Entity}Dto.cs` - Cho create operations
- `Update{Entity}Dto.cs` - Cho update operations  
- `{Entity}ResponseDto.cs` - Cho response data
- `Get{Entity}QueryDto.cs` - Cho query parameters

### Bước 4: Implement Service
Tạo cấu trúc Clean Architecture trong service folder

## 🎯 Quy Tắc Đặt Tên

### Services:
- **PascalCase**: `ProductService`, `UserService`, `OrderService`
- **Suffix**: Luôn có suffix "Service"

### DTOs:
- **Create**: `CreateProductDto`, `CreateUserDto`
- **Update**: `UpdateProductDto`, `UpdateUserDto`  
- **Response**: `ProductResponseDto`, `UserResponseDto`
- **Query**: `GetProductsQueryDto`, `SearchUsersQueryDto`

### Entities:
- **PascalCase**: `Product`, `User`, `Order`
- **Singular**: Luôn dùng số ít

### Controllers:
- **PascalCase**: `ProductsController`, `UsersController`
- **Suffix**: Luôn có suffix "Controller"
- **Plural**: Tên controller dùng số nhiều

## 📊 Ví Dụ Cụ Thể - Product Service

### 1. DTOs Structure:
```
src/BuildingBlocks/Shared/DTOs/Product/
├── CreateProductDto.cs
├── UpdateProductDto.cs
├── ProductResponseDto.cs
├── GetProductsQueryDto.cs
└── ProductSummaryDto.cs
```

### 2. Service Structure:
```
src/Services/ProductService/
├── Controllers/
│   └── ProductsController.cs
├── Domain/
│   ├── Entities/
│   │   └── Product.cs
│   └── Interfaces/
│       └── IProductRepository.cs
├── Application/
│   ├── Commands/
│   │   ├── CreateProductCommand.cs
│   │   └── UpdateProductCommand.cs
│   ├── Queries/
│   │   └── GetProductsQuery.cs
│   └── Handlers/
│       ├── CreateProductHandler.cs
│       └── GetProductsHandler.cs
└── Infrastructure/
    └── Repositories/
        └── ProductRepository.cs
```

## 🔧 Dependencies

### BuildingBlocks Dependencies:
- `Shared` → Không depend vào project nào khác
- `Contracts` → Reference `Shared`
- `Infrastructure` → Reference `Contracts`, `Shared`

### Services Dependencies:
- Mỗi service có thể reference tất cả `BuildingBlocks`
- Services **KHÔNG** được reference lẫn nhau
- Communication giữa services qua EventBus hoặc HTTP calls

## 🚨 Lưu Ý Quan Trọng

1. **Separation of Concerns**: Mỗi layer chỉ quan tâm đến responsibility của mình
2. **No Circular Dependencies**: Tuyệt đối không tạo circular reference
3. **Consistent Naming**: Tuân thủ naming conventions
4. **Shared DTOs**: Tất cả DTOs phải ở trong `BuildingBlocks/Shared/DTOs`
5. **Service Independence**: Mỗi service phải có thể deploy độc lập

## 📚 Getting Started

1. Clone repository
2. Restore packages: `dotnet restore`
3. Build solution: `dotnet build`
4. Chọn service muốn phát triển
5. Tạo DTOs trong `Shared/DTOs/{ServiceName}/`
6. Implement business logic trong service
7. Test thoroughly
8. Create PR

## 🤝 Code Review Guidelines

- [ ] DTOs được tạo đúng folder
- [ ] Naming conventions được tuân thủ
- [ ] Không có circular dependencies
- [ ] Unit tests được viết
- [ ] Documentation được cập nhật

## 🛠️ Development Tools & Commands

### Useful Commands:
```bash
# Restore all packages
dotnet restore

# Build entire solution
dotnet build

# Run specific service
dotnet run --project src/Services/{ServiceName}

# Run tests
dotnet test

# Add package to specific project
dotnet add src/Services/{ServiceName} package {PackageName}
```

### Recommended Extensions:
- C# for Visual Studio Code
- GitLens
- Auto Rename Tag
- Bracket Pair Colorizer

## 📖 Additional Resources

### Architecture Patterns:
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Domain-Driven Design](https://martinfowler.com/tags/domain%20driven%20design.html)
- [CQRS Pattern](https://docs.microsoft.com/en-us/azure/architecture/patterns/cqrs)

### .NET Best Practices:
- [Microsoft .NET Application Architecture Guides](https://docs.microsoft.com/en-us/dotnet/architecture/)
- [ASP.NET Core Best Practices](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/best-practices)

---

**Lưu ý**: Document này sẽ được cập nhật theo tiến độ dự án. Vui lòng check regularly để có thông tin mới nhất.

**Liên hệ**: Nếu có thắc mắc về cấu trúc dự án, vui lòng tạo issue trong repository hoặc liên hệ team lead. 