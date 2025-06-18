# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy AppHost project file
COPY ["src/Services/STEMify-Backend/STEMify-Backend.AppHost/STEMify-Backend.AppHost.csproj", "src/Services/STEMify-Backend/STEMify-Backend.AppHost/"]

# Copy referenced service project files (for project references)
COPY ["src/ApiGateways/ApiGateway/ApiGateway.csproj", "src/ApiGateways/ApiGateway/"]
COPY ["src/Saga.Orchestrator/Saga.Orchestrator/Saga.Orchestrator.csproj", "src/Saga.Orchestrator/Saga.Orchestrator/"]
COPY ["src/Services/Identity/Identity.API/Identity.API.csproj", "src/Services/Identity/Identity.API/"]
COPY ["src/Services/Identity/Identity.Web/Identity.Web.csproj", "src/Services/Identity/Identity.Web/"]
COPY ["src/Services/Resource/Resource.API/Resource.API.csproj", "src/Services/Resource/Resource.API/"]
COPY ["src/Services/ClassroomService/Classroom.API/Classroom.API.csproj", "src/Services/ClassroomService/Classroom.API/"]

# Restore dependencies
RUN dotnet restore "./src/Services/STEMify-Backend/STEMify-Backend.AppHost/STEMify-Backend.AppHost.csproj"

# Copy all source code
COPY . .

# Build AppHost
WORKDIR "/src/src/Services/STEMify-Backend/STEMify-Backend.AppHost"
RUN dotnet build "./STEMify-Backend.AppHost.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./STEMify-Backend.AppHost.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "STEMify-Backend.AppHost.dll"]