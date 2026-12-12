FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY nutrieat.dir/nutrieat.dir.csproj nutrieat.dir/
RUN dotnet restore nutrieat.dir/nutrieat.dir.csproj

COPY nutrieat.dir/ nutrieat.dir/
RUN dotnet publish nutrieat.dir/nutrieat.dir.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .
USER app

ENTRYPOINT ["dotnet", "nutrieat.dir.dll"]
