FROM node:26-bookworm-slim AS frontend-build
WORKDIR /src/frontend
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build
WORKDIR /src
COPY backend/Faschang.Api/Faschang.Api.csproj backend/Faschang.Api/
RUN dotnet restore backend/Faschang.Api/Faschang.Api.csproj
COPY backend/Faschang.Api/ backend/Faschang.Api/
RUN dotnet publish backend/Faschang.Api/Faschang.Api.csproj --configuration Release --output /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=backend-build /app/publish ./
COPY --from=frontend-build /src/frontend/dist/frontend/browser ./wwwroot
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "exec dotnet Faschang.Api.dll --urls http://0.0.0.0:${PORT:-8080}"]
