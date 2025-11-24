FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]

COPY ["src/Presentation/BidSight.Web/BidSight.Web.csproj", "src/Presentation/BidSight.Web/"]
RUN dotnet restore "src/Presentation/BidSight.Web/BidSight.Web.csproj"
COPY . .
WORKDIR "/src/src/Presentation/BidSight.Web"
RUN dotnet build "./BidSight.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BidSight.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM nginx:alpine AS final
WORKDIR /usr/share/nginx/html

COPY --from=publish /app/publish/wwwroot .

COPY src/Presentation/BidSight.Web/nginx.conf /etc/nginx/nginx.conf