# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["IdentityService.sln", "./"]
COPY ["src/IdentityService.Api/IdentityService.Api.csproj", "src/IdentityService.Api/"]
COPY ["src/IdentityService.Application/IdentityService.Application.csproj", "src/IdentityService.Application/"]
COPY ["src/IdentityService.Domain/IdentityService.Domain.csproj", "src/IdentityService.Domain/"]
COPY ["src/IdentityService.Infrastructure/IdentityService.Infrastructure.csproj", "src/IdentityService.Infrastructure/"]
COPY ["src/IdentityService.Contracts/IdentityService.Contracts.csproj", "src/IdentityService.Contracts/"]
RUN dotnet restore "src/IdentityService.Api/IdentityService.Api.csproj"

COPY src/ src/
WORKDIR /src/src/IdentityService.Api
RUN dotnet publish "IdentityService.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_HTTPS_PORTS=8081
EXPOSE 8080 8081

USER app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "IdentityService.Api.dll"]
