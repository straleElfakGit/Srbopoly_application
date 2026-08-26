# 1. faza: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Kopiramo .csproj i radimo restore paketa
COPY ["Contracts/Contracts/SrbopolyContracts/SrbopolyContracts.csproj", "Contracts/Contracts/SrbopolyContracts/"]
COPY ["Game/GameService/GameService/GameService.csproj", "Game/GameService/GameService/"]
RUN dotnet restore "Game/GameService/GameService/GameService.csproj"

# Kopiramo ostatak koda i pravimo objavljenu verziju
COPY ["Contracts/Contracts/SrbopolyContracts/", "Contracts/Contracts/SrbopolyContracts/"]
COPY ["Game/GameService/GameService/", "Game/GameService/GameService/"]

WORKDIR "/src/Game/GameService/GameService"
RUN dotnet publish "GameService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 2. faza: Runtime (Finalna slika)
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

# Railway ce sam dodeliti port, .NET 8 to slusa automatski na portu 8080
ENV ASPNETCORE_URLS=http://+:8083
EXPOSE 8083

ENTRYPOINT ["dotnet", "GameService.dll"]