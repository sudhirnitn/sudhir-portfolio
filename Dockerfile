# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore dependencies first for better layer caching
COPY PortfolioWebApp.csproj ./
RUN dotnet restore PortfolioWebApp.csproj

# Copy source and publish Release build
COPY . .
RUN dotnet publish PortfolioWebApp.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

# Respect platform-injected PORT (Render, Railway, etc.) or default to 8080
ENV PORT=8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

ENTRYPOINT ["sh", "-c", "exec env ASPNETCORE_URLS=http://0.0.0.0:${PORT} dotnet PortfolioWebApp.dll"]
