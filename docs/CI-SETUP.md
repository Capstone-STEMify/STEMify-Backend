# CI/CD Setup for STEMify Backend

## 📋 Overview

CI/CD pipeline được thiết kế để tự động build và test các service khi có thay đổi, với khả năng phát hiện service nào thay đổi và chỉ build/test những service đó.

## 🏗️ Pipeline Structure

### 1. **Dynamic Change Detection**
- Sử dụng `dorny/paths-filter` để phát hiện thay đổi
- Chỉ build/test service có thay đổi để tiết kiệm thời gian
- Build tất cả nếu có thay đổi trong `BuildingBlocks`

### 2. **Multi-Job Architecture**
- **`changes`**: Phát hiện service nào thay đổi
- **`build_and_test`**: Build và test các service thông thường
- **`identity_build_and_test`**: Build và test Identity service (có cấu trúc đặc biệt)
- **`test_summary`**: Tổng hợp kết quả

## 🎯 Supported Services

### Standard Services
- `Saga.Orchestrator`
- `Hangfire.API`

### Identity Service (Special Structure)
- `Identity.Domain`
- `Identity.Application`
- `Identity.Infrastructure`
- `Identity.Web`

## 🧪 Test Integration

### Identity Domain Tests
- **Location**: `tests/Identity/Domain.UnitTests/`
- **Framework**: NUnit + FluentAssertions
- **Test Count**: 51 unit tests
- **Coverage**: TeacherProfile, StudentProfile, Integration tests

### Test Execution
```yaml
# CI Environment
dotnet test --no-build --verbosity normal --logger trx --results-directory ./test-results

# Local Development
dotnet test --no-build --verbosity normal --logger "console;verbosity=detailed"
```

## 🚀 Trigger Conditions

### Push/PR to branches:
- `develop`
- `main`

### Automatic Triggering:
```yaml
# BuildingBlocks changes -> Build ALL services
build_all:
  - 'src/BuildingBlocks/**'

# Specific service changes -> Build only that service
services:
  - 'src/Saga.Orchestrator/**'
  - 'src/Services/Hangfire.API/**'

# Identity changes -> Build Identity only
identity:
  - 'src/Services/Identity/**'
  - 'tests/Identity/**'
```

## 📊 Test Results

### Output Artifacts
- **Test Results**: `./test-results/*.trx`
- **Artifacts**: Uploaded for failed runs
- **Summary**: GitHub Step Summary với emoji status

### Result Format
```
## 🧪 Test Results Summary

✅ **Services Tests**: PASSED
✅ **Identity Domain Tests**: PASSED

📊 **Total Tests Run**: 51 Domain Unit Tests
```

## 🔧 Local Development

### Run Identity Tests Locally
```bash
# Sử dụng script
cd tests/Identity/Domain.UnitTests
./run-tests.ps1

# Hoặc manual
dotnet test tests/Identity/Domain.UnitTests --verbosity normal
```

### Add New Service to CI

1. **Update path filters**:
```yaml
filters: |
  services:
    - 'src/Saga.Orchestrator/**'
    - 'src/Services/Hangfire.API/**'
    - 'src/Services/YourNewService/**'  # Add this
```

2. **Update matrix**:
```yaml
matrix:
  service: ${{ fromJson(needs.changes.outputs.build_all == 'true' && '["Saga.Orchestrator", "Hangfire.API", "YourNewService"]' || needs.changes.outputs.services) }}
```

3. **Ensure test structure**:
```
tests/YourNewService.Tests/
```

## 🏷️ Best Practices

### Test Structure
- Mỗi service có thư mục test riêng
- Test naming: `ServiceName.Tests`
- Sử dụng NUnit framework
- FluentAssertions cho readable tests

### CI Configuration
- Fail-fast: `false` để chạy tất cả tests
- Separate jobs cho các service có cấu trúc khác
- Upload artifacts cho debugging
- Rich summary với emoji

### Performance
- Chỉ build service thay đổi
- Parallel job execution
- Cache dependencies
- Skip unchanged services

## 📈 Monitoring

### Success Metrics
- All tests pass: ✅
- Build time < 5 minutes
- Test execution < 2 seconds
- Zero flaky tests

### Failure Handling
- Artifact upload for debugging
- Clear error messages
- GitHub Step Summary
- Email notifications (configured separately)

## 🔮 Future Enhancements

### Planned
- [ ] Code coverage reports
- [ ] Performance benchmarks
- [ ] Integration tests
- [ ] Database tests
- [ ] End-to-end tests

### Considerations
- Docker containerization
- Multi-environment testing
- Security scanning
- Dependency vulnerability checks 