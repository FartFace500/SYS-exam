FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["services/programme/Programme.csproj", "services/programme/"]
RUN dotnet restore "services/programme/Programme.csproj"
COPY ["services/programme/", "services/programme/"]
WORKDIR "/src/services/programme"
RUN dotnet publish "Programme.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EventApp.Programme.dll"]
