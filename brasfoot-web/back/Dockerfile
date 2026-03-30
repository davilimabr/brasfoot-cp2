# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY BrasFoot.sln .
COPY BrasFoot.Domain/BrasFoot.Domain.csproj BrasFoot.Domain/
COPY BrasFoot.Infrastructure/BrasFoot.Infrastructure.csproj BrasFoot.Infrastructure/
COPY BrasFoot.API/BrasFoot.API.csproj BrasFoot.API/
RUN dotnet restore
COPY . .
RUN dotnet publish BrasFoot.API/BrasFoot.API.csproj -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .
# Install EF tools for migration on startup
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
ENTRYPOINT ["dotnet", "BrasFoot.API.dll"]
