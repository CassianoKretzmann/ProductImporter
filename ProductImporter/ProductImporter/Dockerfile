FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["ProductImporter/ProductImporter.API.csproj", "ProductImporter/"]
COPY ["ProductImporter.Application/ProductImporter.Application.csproj", "ProductImporter.Application/"]
COPY ["ProductImporter.Infrastructure/ProductImporter.Infrastructure.csproj", "ProductImporter.Infrastructure/"]
COPY ["ProductImporter.Domain/ProductImporter.Domain.csproj", "ProductImporter.Domain/"]

RUN dotnet restore "./ProductImporter/ProductImporter.API.csproj"

COPY . .
WORKDIR "/src/ProductImporter"
RUN dotnet build "./ProductImporter.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ProductImporter.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "ProductImporter.API.dll"]
