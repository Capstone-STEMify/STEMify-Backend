# STEMify Backend
[![Dynamic CI for Services](https://github.com/Capstone-STEMify/STEMify-Backend/actions/workflows/ci-script.yml/badge.svg)](https://github.com/Capstone-STEMify/STEMify-Backend/actions/workflows/ci-script.yml)
![MIT License](https://img.shields.io/badge/License-MIT-yellow.svg)

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-5C2D91?style=for-the-badge&logo=dot-net&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![Identity](https://img.shields.io/badge/Identity-0078D4?style=for-the-badge&logo=asp.net&logoColor=white)
![Redis](https://img.shields.io/badge/Redis-DC382D?style=for-the-badge&logo=redis&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-5C2D91?style=for-the-badge&logo=signalr&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-black?style=for-the-badge&logo=JSON%20web%20tokens)
![Hangfire](https://img.shields.io/badge/Hangfire-FF5722?style=for-the-badge&logo=hangfire&logoColor=white)

> A comprehensive STEM education platform backend built with .NET 8 microservices architecture
## 🎯 Overview

STEMify is a modern educational platform designed to enhance STEM (Science, Technology, Engineering, and Mathematics) learning experiences. This backend provides a robust, scalable microservices architecture that powers interactive classrooms, user management, and educational content delivery.

## 🏗️ Architecture

### Microservices Design
- **Domain-Driven Design (DDD)** with Clean Architecture
- **CQRS Pattern** for command/query separation
- **Event-Driven Architecture** with Saga orchestration
- **Layered Architecture** (API → Application → Domain → Infrastructure)

### Technology Stack
- **.NET 8** - Latest LTS framework
- **Entity Framework Core** - ORM for data access
- **Hangfire** - Background job processing
- **Saga Pattern** - Distributed transaction management
- **Identity Framework** - Authentication & Authorization
- **MediatR** - CQRS implementation
- **NUnit** - Unit testing framework
- **GitHub Actions** - CI/CD pipeline

## 🔧 Services

### Core Services

#### 🔐 Identity Service
- User authentication and authorization
- Teacher and Student profile management
- Role-based access control
- **Architecture**: Clean Architecture compliant (recently refactored)
- **Layers**: Domain, Application, Infrastructure, Web
- **Pattern**: Application-centric repositories with Specification pattern
- **Tests**: 262 comprehensive unit tests

#### 📚 Classroom Service  
- Virtual classroom management
- Course and lesson organization
- Student enrollment and progress tracking
- **Layers**: Domain, Application, Infrastructure, API

#### 🔄 Saga Orchestrator
- Manages distributed transactions across services
- Ensures data consistency in complex workflows
- Handles compensation logic for failed operations

#### ⚡ Hangfire API
- Background job scheduling
- Task queue management
- Performance monitoring and analytics

### Building Blocks

#### 📦 Shared Components
- **Common.Logging** - Centralized logging infrastructure
- **Contracts** - Shared domain contracts and interfaces
- **EventBus.Messages** - Event messaging contracts
- **Infrastructure** - Common infrastructure services
- **Shared** - DTOs, exceptions, and utilities

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server) or SQL Server LocalDB
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd STEMify-Backend
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build --configuration Release
   ```

4. **Run database migrations**
   ```bash
   # Identity Service
   cd src/Services/Identity/Identity.Web
   dotnet ef database update
   
   # Classroom Service (if applicable)
   cd src/Services/ClassroomService/Classroom.Infrastructure
   dotnet ef database update
   ```

5. **Start the services**
   ```bash
   # Identity Service
   cd src/Services/Identity/Identity.Web
   dotnet run
   
   # Classroom Service
   cd src/Services/ClassroomService/Classroom.API
   dotnet run
   
   # Saga Orchestrator
   cd src/Saga.Orchestrator/Saga.Orchestrator
   dotnet run
   
   # Hangfire API
   cd src/Services/Hangfire.API
   dotnet run
   ```

## 🧪 Testing

### Run All Tests
```bash
# Run all unit tests
dotnet test

# Run specific service tests
cd tests/Identity/Domain.UnitTests
dotnet test --logger trx --results-directory ./test-results
```

### Test Coverage
- **Identity Domain**: 51 unit tests covering all entities and business logic
- **Integration Tests**: Cross-service validation
- **Performance Tests**: Load testing for critical workflows

## 🔄 CI/CD Pipeline

### GitHub Actions Workflow
- **Automated builds** on push/PR to `develop` and `main` branches
- **Smart change detection** - only builds affected services
- **Parallel execution** for optimal performance
- **Test result artifacts** with detailed reporting
- **Cross-platform compatibility** (Ubuntu runners)

### Pipeline Features
- ✅ **Build validation** for all services
- ✅ **Unit test execution** with coverage reporting  
- ✅ **Artifact management** for test results
- ✅ **Summary reports** with emoji status indicators

## 📁 Project Structure

```
STEMify-Backend/
├── src/
│   ├── BuildingBlocks/           # Shared components
│   │   ├── Common.Logging/       # Logging infrastructure
│   │   ├── Contracts/            # Domain contracts
│   │   ├── EventBus.Messages/    # Event messaging
│   │   ├── Infrastructure/       # Common infrastructure
│   │   └── Shared/               # DTOs and utilities
│   │
│   ├── Services/
│   │   ├── Identity/             # Authentication service
│   │   ├── ClassroomService/     # Education management
│   │   └── Hangfire.API/         # Background jobs
│   │
│   └── Saga.Orchestrator/        # Transaction orchestration
│
├── tests/                        # Test projects
├── docs/                         # Documentation
└── .github/workflows/            # CI/CD pipelines
```

## 🔐 Security

- **JWT Authentication** with refresh tokens
- **Role-based authorization** (Teacher, Student, Admin)
- **Input validation** and sanitization
- **SQL injection protection** via Entity Framework
- **CORS configuration** for cross-origin requests

## 📚 Documentation

- [Development Guide](DEVELOPMENT_GUIDE.md) - Detailed setup and coding guidelines
- [API Documentation](docs/) - Service endpoints and contracts
- [Architecture Decision Records](docs/adr/) - Design decisions and rationale

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

### Development Guidelines
- Follow **Clean Code** principles
- Write **comprehensive unit tests**
- Use **conventional commit** messages
- Update documentation for new features

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👥 Team

**STEMify Development Team**
- Backend Architecture & Development
- Educational Technology Innovation
- STEM Learning Experience Design

## 🎓 Educational Impact

STEMify aims to revolutionize STEM education by providing:
- **Interactive Learning** environments
- **Real-time Collaboration** tools
- **Progress Tracking** and analytics
- **Scalable Infrastructure** for educational institutions

---

*Built with ❤️ for STEM education innovation*
