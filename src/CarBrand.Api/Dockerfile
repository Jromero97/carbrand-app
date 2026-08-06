FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Packages.props", "."]
COPY ["src/CarBrand.Api/CarBrand.Api.csproj", "src/CarBrand.Api/"]
COPY ["src/CarBrand.Application/CarBrand.Application.csproj", "src/CarBrand.Application/"]
COPY ["src/CarBrand.Infrastructure/CarBrand.Infrastructure.csproj", "src/CarBrand.Infrastructure/"]
COPY ["src/CarBrand.Domain/CarBrand.Domain.csproj", "src/CarBrand.Domain/"]
RUN dotnet restore "src/CarBrand.Api/CarBrand.Api.csproj"
COPY . .
WORKDIR "/src/src/CarBrand.Api"
RUN dotnet build "./CarBrand.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CarBrand.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CarBrand.Api.dll"]
