# syntax=docker/dockerfile:1
# The one backend image (DOCKER_DEPLOYMENT, M04 blueprint §9): the Api hosting the Blazor WebAssembly app, plus the
# local commands (migrate, acquire, import, rights, probe). Build context: the repository root, so the build reaches
# backend/ and frontend/. Backend/Dockerfile.dockerignore keeps data/, secrets and build output out of the context.
#
# Base images pinned by digest (checked 2026-12-24): SDK 10.0.405 and ASP.NET Core runtime 10.0.16.

FROM mcr.microsoft.com/dotnet/sdk:10.0@sha256:20ea3ff66cb468380b277c332b64cf816a385e44179a11f43fbd9385de4b0f60 AS build
WORKDIR /src

COPY nuget.config Directory.Build.props Directory.Packages.props ./
COPY backend/ReligiousTexts.Domain/ReligiousTexts.Domain.csproj backend/ReligiousTexts.Domain/
COPY backend/ReligiousTexts.Application/ReligiousTexts.Application.csproj backend/ReligiousTexts.Application/
COPY backend/ReligiousTexts.Infrastructure/ReligiousTexts.Infrastructure.csproj backend/ReligiousTexts.Infrastructure/
COPY backend/ReligiousTexts.Api/ReligiousTexts.Api.csproj backend/ReligiousTexts.Api/
COPY frontend/ReligiousTexts.Web/ReligiousTexts.Web.csproj frontend/ReligiousTexts.Web/
RUN dotnet restore backend/ReligiousTexts.Api/ReligiousTexts.Api.csproj

COPY backend/ backend/
COPY frontend/ frontend/
RUN dotnet publish backend/ReligiousTexts.Api/ReligiousTexts.Api.csproj --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0@sha256:482bca7e7729e4a3231f67968b91a9ae167943e8d9f1c9b3e8f4ec0216c3afeb AS runtime
WORKDIR /app
COPY --from=build /app ./

# Source files live on a bind mount (data/source-files), never in the image (D-034, D-082).
ENV ASPNETCORE_HTTP_PORTS=8080 \
    SourceFiles__Root=/data/source-files
EXPOSE 8080
USER $APP_UID

HEALTHCHECK --interval=10s --timeout=5s --start-period=20s --retries=5 \
    CMD ["dotnet", "ReligiousTexts.Api.dll", "probe", "http://127.0.0.1:8080/health/live"]
ENTRYPOINT ["dotnet", "ReligiousTexts.Api.dll"]
