FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["SugarCreamly.Orders.API/SugarCreamly.Orders.API.csproj", "SugarCreamly.Orders.API/"]
COPY ["SugarCreamly.Domain/SugarCreamly.Domain.csproj", "SugarCreamly.Domain/"]
COPY ["SugarCreamly.Infrastructure/SugarCreamly.Infrastructure.csproj", "SugarCreamly.Infrastructure/"]
RUN dotnet restore "SugarCreamly.Orders.API/SugarCreamly.Orders.API.csproj"

COPY . .
WORKDIR "/src/SugarCreamly.Orders.API"
RUN dotnet build "SugarCreamly.Orders.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SugarCreamly.Orders.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SugarCreamly.Orders.API.dll"]