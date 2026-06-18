# Stage 1: Build & Restore Environment
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project specification files
COPY ["GlobalLogisticsManagementSystem.API/GlobalLogisticsManagementSystem.API.csproj", "GlobalLogisticsManagementSystem.API/"]
COPY ["GlobalLogisticsManagementSystem/GlobalLogisticsManagementSystem.csproj", "GlobalLogisticsManagementSystem/"]

# Run NuGet dependency restores
RUN dotnet restore "GlobalLogisticsManagementSystem.API/GlobalLogisticsManagementSystem.API.csproj"

# Copy remaining source workspace files
COPY . .
WORKDIR "/src/GlobalLogisticsManagementSystem.API"

# Compile and build Release binaries
RUN dotnet build "GlobalLogisticsManagementSystem.API.csproj" -c Release -o /app/build

# Stage 2: Publish Environment
FROM build AS publish
# FIX NETSDK1152: Bypass error check on duplicate publish file paths to allow project references to bundle smoothly
RUN dotnet publish "GlobalLogisticsManagementSystem.API.csproj" -c Release -o /app/publish /p:UseAppHost=false /p:ErrorOnDuplicatePublishOutputFiles=false

# Stage 3: Final Production Runtime Image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080

# Copy compiled production web files directly from the matching publish folder
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "GlobalLogisticsManagementSystem.API.dll"]

