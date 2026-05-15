FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["TravelProject.csproj", "./"]
RUN dotnet restore "TravelProject.csproj"

COPY . .
RUN dotnet publish "TravelProject.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

# Render expects the app to bind 0.0.0.0 on PORT (default 10000).
CMD ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-10000} dotnet TravelProject.dll"]
