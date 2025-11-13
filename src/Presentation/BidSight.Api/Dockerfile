FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Presentation/BidSight.Api/BidSight.Api.csproj", "src/Presentation/BidSight.Api/"]
COPY ["src/Core/BidSight.Application/BidSight.Application.csproj", "src/Core/BidSight.Application/"]
COPY ["src/Core/BidSight.Domain/BidSight.Domain.csproj", "src/Core/BidSight.Domain/"]
COPY ["src/Infrastructure/BidSight.Infrastructure/BidSight.Infrastructure.csproj", "src/Infrastructure/BidSight.Infrastructure/"]
COPY ["src/Infrastructure/BidSight.Persistence/BidSight.Persistence.csproj", "src/Infrastructure/BidSight.Persistence/"]
RUN dotnet restore "src/Presentation/BidSight.Api/BidSight.Api.csproj"
COPY . .
WORKDIR "/src/src/Presentation/BidSight.Api"
RUN dotnet build "./BidSight.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BidSight.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BidSight.Api.dll"]
