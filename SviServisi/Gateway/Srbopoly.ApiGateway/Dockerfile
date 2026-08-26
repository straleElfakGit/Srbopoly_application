# 1. faza: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Kopiramo .csproj i radimo restore paketa
COPY ["Gateway/Srbopoly.ApiGateway/Srbopoly.ApiGateway.csproj", "Gateway/Srbopoly.ApiGateway/"]
RUN dotnet restore "Gateway/Srbopoly.ApiGateway/Srbopoly.ApiGateway.csproj"

# Kopiramo ostatak koda i pravimo objavljenu verziju
COPY ["Gateway/Srbopoly.ApiGateway/", "Gateway/Srbopoly.ApiGateway/"]

WORKDIR "/src/Gateway/Srbopoly.ApiGateway"
RUN dotnet publish "Srbopoly.ApiGateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 2. faza: Runtime (Finalna slika)
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

# Railway ce sam dodeliti port, .NET 8 to slusa automatski na portu 8080
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Srbopoly.ApiGateway.dll"]