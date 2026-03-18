FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY SeveranceAdviceBureau.Api/SeveranceAdviceBureau.Api.csproj SeveranceAdviceBureau.Api/
RUN dotnet restore SeveranceAdviceBureau.Api/SeveranceAdviceBureau.Api.csproj
COPY SeveranceAdviceBureau.Api/ SeveranceAdviceBureau.Api/
RUN dotnet publish SeveranceAdviceBureau.Api/SeveranceAdviceBureau.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "SeveranceAdviceBureau.Api.dll"]
