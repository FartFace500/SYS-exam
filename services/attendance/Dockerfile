FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["services/attendance/Attendance.csproj", "services/attendance/"]
RUN dotnet restore "services/attendance/Attendance.csproj"
COPY ["services/attendance/", "services/attendance/"]
WORKDIR "/src/services/attendance"
RUN dotnet publish "Attendance.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EventApp.Attendance.dll"]
