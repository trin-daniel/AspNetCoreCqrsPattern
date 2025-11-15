# Stage 1: Base image for the final runtime environment
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Use the non-root "app" user
USER app

# Stage 2: Build environment with the .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy solution and project files first to leverage Docker layer caching
COPY ["AspNetCoreCqrsPattern.sln", "."]
COPY ["src/AspNetCoreCqrsPattern.Application/AspNetCoreCqrsPattern.Application.csproj", "src/AspNetCoreCqrsPattern.Application/"]
COPY ["src/AspNetCoreCqrsPattern.CrossCutting/AspNetCoreCqrsPattern.CrossCutting.csproj", "src/AspNetCoreCqrsPattern.CrossCutting/"]
COPY ["src/AspNetCoreCqrsPattern.Domain/AspNetCoreCqrsPattern.Domain.csproj", "src/AspNetCoreCqrsPattern.Domain/"]
COPY ["src/AspNetCoreCqrsPattern.Infrastructure/AspNetCoreCqrsPattern.Infrastructure.csproj", "src/AspNetCoreCqrsPattern.Infrastructure/"]
COPY ["src/AspNetCoreCqrsPattern.WebApi/AspNetCoreCqrsPattern.WebApi.csproj", "src/AspNetCoreCqrsPattern.WebApi/"]

# Restore dependencies for the entire solution
RUN dotnet restore "AspNetCoreCqrsPattern.sln"

# Copy the rest of the source code
COPY . .

# Build the project
WORKDIR "/src/src/AspNetCoreCqrsPattern.WebApi"
RUN dotnet build "AspNetCoreCqrsPattern.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Stage 3: Publish the application
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "AspNetCoreCqrsPattern.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Stage 4: Final image with the published application
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AspNetCoreCqrsPattern.WebApi.dll"]