FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish Server -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled
COPY --from=build /app /app
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "/app/Server.dll"]
