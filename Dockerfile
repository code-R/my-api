# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files
COPY *.sln ./
COPY Directory.Build.props ./
COPY Directory.Packages.props ./
COPY src/My.Api.Domain/*.csproj src/My.Api.Domain/
COPY src/My.Api.Application/*.csproj src/My.Api.Application/
COPY src/My.Api.Infrastructure/*.csproj src/My.Api.Infrastructure/
COPY src/My.Api.Presentation/*.csproj src/My.Api.Presentation/

# Restore dependencies
RUN dotnet restore

# Copy source code
COPY src/ src/

# Build
RUN dotnet build -c Release --no-restore

# Publish
RUN dotnet publish src/My.Api.Presentation/My.Api.Presentation.csproj -c Release -o /app/publish --no-build

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Create non-root user for security
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

# Copy published app
COPY --from=build /app/publish .

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/api/health/live || exit 1

# Expose port
EXPOSE 8080

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "My.Api.Presentation.dll"]
