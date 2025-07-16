# Implementation Plan

- [x] 1. Fix Classroom API port binding conflicts








  - Remove conflicting ASPNETCORE_URLS and Kestrel endpoint configurations from classroom-api.tmpl.yaml
  - Update Program.cs to use dynamic port allocation instead of hardcoded port 8080
  - Test that Classroom API starts without port binding errors
  - _Requirements: 1.1, 1.3, 1.4_

- [x] 2. Update API Gateway service discovery URLs





  - Fix internal gRPC service URLs to use proper Azure Container Apps service names
  - Remove hardcoded port numbers from internal service communication
  - Update GrpcClassroomUrl, GrpcResourceUrl, and IdentityServiceUrl configurations
  - _Requirements: 2.1, 2.2, 2.3_

- [x] 3. Standardize Azure Container Apps template configurations





  - Remove redundant environment variables from all service templates
  - Ensure consistent port configuration across all services
  - Update ingress configurations to use dynamic port allocation
  - _Requirements: 1.1, 1.4, 3.1_

- [ ] 4. Update other backend service configurations
  - Apply same port binding fixes to identity-api.tmpl.yaml and resource-api.tmpl.yaml
  - Ensure all services use consistent internal communication patterns
  - Remove conflicting Kestrel configurations from other service Program.cs files
  - _Requirements: 1.1, 1.4, 3.1_

- [ ] 5. Add comprehensive logging for debugging
  - Implement detailed logging for service startup and port binding
  - Add logging for internal service communication attempts
  - Create clear error messages for troubleshooting Azure Container Apps issues
  - _Requirements: 4.1, 4.3_

- [ ] 6. Create health check endpoints
  - Implement proper health checks that work with dynamic port allocation
  - Update health check configurations in Azure Container Apps templates
  - Ensure health checks validate both HTTP and gRPC endpoints
  - _Requirements: 4.1, 4.2_

- [ ] 7. Write integration tests for service communication
  - Create tests that verify API Gateway can communicate with backend services
  - Test gRPC communication works with new service discovery configuration
  - Add tests for Azure Container Apps specific networking scenarios
  - _Requirements: 2.1, 2.2, 3.2_

- [ ] 8. Update configuration documentation
  - Document the new service discovery patterns
  - Create troubleshooting guide for Azure Container Apps networking issues
  - Update deployment documentation with new configuration requirements
  - _Requirements: 3.3, 4.3_