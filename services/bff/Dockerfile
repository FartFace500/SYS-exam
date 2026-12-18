FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["services/bff/Bff.csproj", "services/bff/"]
RUN dotnet restore "services/bff/Bff.csproj"
COPY ["services/bff/", "services/bff/"]
WORKDIR "/src/services/bff"
RUN dotnet publish "Bff.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EventApp.Bff.dll"]
