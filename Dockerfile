FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["OpenResearch.Api/OpenResearch.Api.csproj", "OpenResearch.Api/"]
COPY ["Persistence.Sql/Persistence.Sql.csproj", "Persistence.Sql/"]
COPY ["Persistence/Persistence.csproj", "Persistence/"]
COPY ["Common/Common.csproj", "Common/"]
RUN dotnet restore "OpenResearch.Api/OpenResearch.Api.csproj"
COPY . .
RUN dotnet build "OpenResearch.Api/OpenResearch.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OpenResearch.Api/OpenResearch.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OpenResearch.Api.dll"]