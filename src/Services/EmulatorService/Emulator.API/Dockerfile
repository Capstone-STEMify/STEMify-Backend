FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
EXPOSE 8080

# Copy EmulatorService project files
COPY src/Services/EmulatorService/Emulator.API/Emulator.API.csproj src/Services/EmulatorService/Emulator.API/
COPY src/Services/EmulatorService/Emulator.Service/Emulator.Service.csproj src/Services/EmulatorService/Emulator.Service/
COPY src/Services/EmulatorService/Emulator.Repository/Emulator.Repository.csproj src/Services/EmulatorService/Emulator.Repository/

# Copy BuildingBlocks dependencies
COPY src/BuildingBlocks/Shared/Shared.csproj src/BuildingBlocks/Shared/
COPY src/BuildingBlocks/Caching/Caching.csproj src/BuildingBlocks/Caching/
COPY src/BuildingBlocks/Contracts/Contracts.csproj src/BuildingBlocks/Contracts/
COPY src/BuildingBlocks/Common.Logging/Common.Logging.csproj src/BuildingBlocks/Common.Logging/
COPY src/BuildingBlocks/EventBus.Messages/EventBus.Messages.csproj src/BuildingBlocks/EventBus.Messages/
COPY src/BuildingBlocks/Infrastructure/Infrastructure.csproj src/BuildingBlocks/Infrastructure/

# Copy ServiceDefaults
COPY src/Services/STEMify-Backend/STEMify-Backend.ServiceDefaults/STEMify-Backend.ServiceDefaults.csproj src/Services/STEMify-Backend/STEMify-Backend.ServiceDefaults/

# Restore dependencies for EmulatorService only
WORKDIR /app/src/Services/EmulatorService/Emulator.API
RUN dotnet restore

# Copy source code
COPY src/Services/EmulatorService/Emulator.API/ src/Services/EmulatorService/Emulator.API/
COPY src/Services/EmulatorService/Emulator.Service/ src/Services/EmulatorService/Emulator.Service/
COPY src/Services/EmulatorService/Emulator.Repository/ src/Services/EmulatorService/Emulator.Repository/

# Copy BuildingBlocks source 
COPY src/BuildingBlocks/Shared/ src/BuildingBlocks/Shared/
COPY src/BuildingBlocks/Caching/ src/BuildingBlocks/Caching/
COPY src/BuildingBlocks/Contracts/ src/BuildingBlocks/Contracts/
COPY src/BuildingBlocks/Common.Logging/ src/BuildingBlocks/Common.Logging/
COPY src/BuildingBlocks/EventBus.Messages/ src/BuildingBlocks/EventBus.Messages/
COPY src/BuildingBlocks/Infrastructure/ src/BuildingBlocks/Infrastructure/

# Copy ServiceDefaults source
COPY src/Services/STEMify-Backend/STEMify-Backend.ServiceDefaults/ src/Services/STEMify-Backend/STEMify-Backend.ServiceDefaults/

# Build and publish
RUN dotnet publish -c Release -o /app/out

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Copy the published app
COPY --from=build /app/src/Services/EmulatorService/out .

# Create directory for octahedron.json if needed
RUN mkdir -p /app/docs

# Set environment variables for gRPC
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check for gRPC service
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT [ "dotnet", "Emulator.API.dll" ]
