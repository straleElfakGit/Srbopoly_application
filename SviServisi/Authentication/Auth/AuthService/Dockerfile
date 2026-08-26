# 1. faza: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Kopiramo .csproj i radimo restore paketa
COPY ["Authentication/Auth/AuthService/AuthService.csproj", "Authentication/Auth/AuthService/"]
RUN dotnet restore "Authentication/Auth/AuthService/AuthService.csproj"

# Kopiramo ostatak koda i pravimo objavljenu verziju
COPY ["Authentication/Auth/AuthService/", "Authentication/Auth/AuthService/"]

WORKDIR "/src/Authentication/Auth/AuthService"
RUN dotnet publish "AuthService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 2. faza: Runtime (Finalna slika)
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

# Railway ce sam dodeliti port, .NET 8 to slusa automatski na portu 8080
ENV ASPNETCORE_URLS=http://+:8084
EXPOSE 8084

ENTRYPOINT ["dotnet", "AuthService.dll"]