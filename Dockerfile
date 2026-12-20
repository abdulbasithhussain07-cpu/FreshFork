FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY FreshFork.Web/FreshFork.Web.csproj FreshFork.Web/
RUN dotnet restore FreshFork.Web/FreshFork.Web.csproj

COPY FreshFork.Web/ FreshFork.Web/
RUN dotnet publish FreshFork.Web/FreshFork.Web.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish/ ./

ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80

ENTRYPOINT ["dotnet", "FreshFork.Web.dll"]
