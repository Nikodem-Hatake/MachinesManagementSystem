# Zobacz https://aka.ms/customizecontainer, aby dowiedzieć się, jak dostosować kontener debugowania i jak program Visual Studio używa tego pliku Dockerfile do kompilowania obrazów w celu szybszego debugowania.

# Ten etap jest używany podczas uruchamiania z programu VS w trybie szybkim (domyślnie dla konfiguracji debugowania)
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 5126
EXPOSE 7275


# Ten etap służy do kompilowania projektu usługi
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/MachinesManagementSystem.WebAPI/MachinesManagementSystem.WebAPI.csproj","src/MachinesManagementSystem.WebAPI/"]
COPY ["src/MachinesManagementSystem.Core/MachinesManagementSystem.Core.csproj","src/MachinesManagementSystem.Core/"]
COPY ["src/MachinesManagementSystem.Domain/MachinesManagementSystem.Domain.csproj","src/MachinesManagementSystem.Domain/"]
COPY ["src/MachinesManagementSystem.Shared/MachinesManagementSystem.Shared.csproj","src/MachinesManagementSystem.Shared/"]
COPY ["src/MachinesManagementSystem.Infrastructure/MachinesManagementSystem.Infrastructure.csproj","src/MachinesManagementSystem.Infrastructure/"]
RUN dotnet restore "./src/MachinesManagementSystem.WebAPI/MachinesManagementSystem.WebAPI.csproj"
COPY . .
WORKDIR "/src/src/MachinesManagementSystem.WebAPI"
RUN dotnet build "./MachinesManagementSystem.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Ten etap służy do publikowania projektu usługi do skopiowania do etapu końcowego
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MachinesManagementSystem.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Ten etap jest używany w środowisku produkcyjnym lub w przypadku uruchamiania z programu VS w trybie regularnym (domyślnie, gdy nie jest używana konfiguracja debugowania)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MachinesManagementSystem.WebAPI.dll"]