FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["OpenResearch.Api/OpenResearch.Api.csproj", "OpenResearch.Api/"]
RUN dotnet restore "OpenResearch.Api/OpenResearch.Api.csproj"
COPY . .
WORKDIR "/src/OpenResearch.Api"
RUN dotnet build "OpenResearch.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OpenResearch.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OpenResearch.Api.dll"]
