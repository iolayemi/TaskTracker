# syntax=docker/dockerfile:1.7
# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj/slnx first for layer caching
COPY TaskTracker.slnx global.json Directory.Build.props ./
COPY src/TaskTracker.Domain/TaskTracker.Domain.csproj            src/TaskTracker.Domain/
COPY src/TaskTracker.Application/TaskTracker.Application.csproj  src/TaskTracker.Application/
COPY src/TaskTracker.Infrastructure/TaskTracker.Infrastructure.csproj src/TaskTracker.Infrastructure/
COPY src/TaskTracker.Api/TaskTracker.Api.csproj                  src/TaskTracker.Api/
RUN dotnet restore src/TaskTracker.Api/TaskTracker.Api.csproj

# Copy source and publish
COPY src/ ./src/
RUN dotnet publish src/TaskTracker.Api/TaskTracker.Api.csproj \
    -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---- runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Non-root user
RUN groupadd --system --gid 1000 app \
 && useradd  --system --uid 1000 --gid app --no-create-home --shell /usr/sbin/nologin app \
 && mkdir -p /data && chown app:app /data

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    ConnectionStrings__Default="Data Source=/data/tasktracker.db"

COPY --from=build --chown=app:app /app/publish ./
USER app
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
  CMD wget -qO- http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "TaskTracker.Api.dll"]
