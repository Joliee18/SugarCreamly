FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["SugarCreamly.Inventory.API/SugarCreamly.Inventory.API.csproj", "SugarCreamly.Inventory.API/"]
COPY ["SugarCreamly.Domain/SugarCreamly.Domain.csproj", "SugarCreamly.Domain/"]
COPY ["SugarCreamly.Infrastructure/SugarCreamly.Infrastructure.csproj", "SugarCreamly.Infrastructure/"]
RUN dotnet restore "SugarCreamly.Inventory.API/SugarCreamly.Inventory.API.csproj"

COPY . .
WORKDIR "/src/SugarCreamly.Inventory.API"
RUN dotnet build "SugarCreamly.Inventory.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SugarCreamly.Inventory.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SugarCreamly.Inventory.API.dll"]