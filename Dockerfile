# Stage 1: Build & Publish (.NET 10 SDK)
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

COPY EnzoAllebrand.csproj ./
RUN dotnet restore EnzoAllebrand.csproj

COPY . .
RUN dotnet publish EnzoAllebrand.csproj -c Release -o /app/publish --no-restore

# Stage 2: Runtime enxuto (Alpine)
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

RUN apk add --no-cache icu-libs tzdata \
    && mkdir -p /app/App_Data \
    && chown -R app:app /app/App_Data

ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false \
    TZ=America/Sao_Paulo \
    ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish ./

USER app
EXPOSE 8080

ENTRYPOINT ["dotnet", "EnzoAllebrand.dll"]
