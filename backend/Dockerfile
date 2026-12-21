# syntax=docker/dockerfile:1
# Build context: backend/. Targets: "api" (runtime) and "migrator" (EF Core migrations bundle).

FROM mcr.microsoft.com/dotnet/sdk:10.0.405 AS build
WORKDIR /src

# Restore first so the package layer is cached until a project file or pinned version changes.
COPY global.json Directory.Build.props Directory.Packages.props dotnet-tools.json ./
COPY src/PocketStore.Domain/PocketStore.Domain.csproj src/PocketStore.Domain/
COPY src/PocketStore.Application/PocketStore.Application.csproj src/PocketStore.Application/
COPY src/PocketStore.Infrastructure/PocketStore.Infrastructure.csproj src/PocketStore.Infrastructure/
COPY src/PocketStore.WebApi/PocketStore.WebApi.csproj src/PocketStore.WebApi/
RUN dotnet restore src/PocketStore.WebApi/PocketStore.WebApi.csproj && dotnet tool restore

COPY src/ src/
RUN dotnet publish src/PocketStore.WebApi/PocketStore.WebApi.csproj -c Release --no-restore -o /app/publish /p:UseAppHost=false

FROM build AS bundle
RUN dotnet ef migrations bundle -p src/PocketStore.Infrastructure -s src/PocketStore.WebApi \
    --configuration Release -o /app/bundle/efbundle

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16 AS migrator
WORKDIR /app
COPY --from=bundle /app/bundle/efbundle ./efbundle
USER $APP_UID
# The design-time factory has no real connection (D-026), so the environment's string is passed explicitly;
# it must be a login allowed to change the schema.
ENTRYPOINT ["/bin/sh", "-c", "exec ./efbundle --connection \"$ConnectionStrings__Default\" \"$@\"", "efbundle"]

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16 AS api
WORKDIR /app
COPY --from=build /app/publish ./
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "PocketStore.WebApi.dll"]
