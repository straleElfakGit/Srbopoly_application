# 1. faza: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Kopiramo .csproj i radimo restore paketa
COPY ["Contracts/Contracts/SrbopolyContracts/SrbopolyContracts.csproj", "Contracts/Contracts/SrbopolyContracts/"]
COPY ["Perzistencija/Perzistencija/Backend/Srbopoly_backend.csproj", "Perzistencija/Perzistencija/Backend/"]
RUN dotnet restore "Perzistencija/Perzistencija/Backend/Srbopoly_backend.csproj"

# Kopiramo ostatak koda i pravimo objavljenu verziju
COPY ["Contracts/Contracts/SrbopolyContracts/", "Contracts/Contracts/SrbopolyContracts/"]
COPY ["Perzistencija/Perzistencija/Backend/", "Perzistencija/Perzistencija/Backend/"]

WORKDIR "/src/Perzistencija/Perzistencija/Backend"
RUN dotnet publish "Srbopoly_backend.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 2. faza: Runtime (Finalna slika)
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

# Railway ce sam dodeliti port, .NET 8 to slusa automatski na portu 8080
ENV ASPNETCORE_URLS=http://+:8081
EXPOSE 8081

ENTRYPOINT ["dotnet", "Srbopoly_backend.dll"]