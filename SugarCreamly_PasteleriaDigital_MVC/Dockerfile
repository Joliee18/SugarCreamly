FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["SugarCreamly_PasteleriaDigital_MVC/SugarCreamly_PasteleriaDigital_MVC.csproj", "SugarCreamly_PasteleriaDigital_MVC/"]
COPY ["SugarCreamly.Domain/SugarCreamly.Domain.csproj", "SugarCreamly.Domain/"]
COPY ["SugarCreamly.Infrastructure/SugarCreamly.Infrastructure.csproj", "SugarCreamly.Infrastructure/"]
RUN dotnet restore "SugarCreamly_PasteleriaDigital_MVC/SugarCreamly_PasteleriaDigital_MVC.csproj"

COPY . .
WORKDIR "/src/SugarCreamly_PasteleriaDigital_MVC"
RUN dotnet build "SugarCreamly_PasteleriaDigital_MVC.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SugarCreamly_PasteleriaDigital_MVC.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SugarCreamly_PasteleriaDigital_MVC.dll"]