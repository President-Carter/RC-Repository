# Stage 1: Build & Restore Environment
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy core framework specification parameters
COPY ["GlobalLogisticsManagementSystem/GlobalLogisticsManagementSystem.csproj", "GlobalLogisticsManagementSystem/"]

# Run standard NuGet restores
RUN dotnet restore "GlobalLogisticsManagementSystem/GlobalLogisticsManagementSystem.csproj"

# Copy remaining client presentation files
COPY . .
WORKDIR "/src/GlobalLogisticsManagementSystem"

# Build the front-end user interface application
RUN dotnet build "GlobalLogisticsManagementSystem.csproj" -c Release -o /app/build

# Stage 2: Publish Environment
FROM build AS publish
RUN dotnet publish "GlobalLogisticsManagementSystem.csproj" -c Release -o /app/publish /p:UseAppHost=false /p:ErrorOnDuplicatePublishOutputFiles=false

# Stage 3: Final Production Runtime Image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080

# Pull compiled production web files directly from the matching /app/publish folder
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "GlobalLogisticsManagementSystem.dll"]

