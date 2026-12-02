FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/Ledgerly.Api/Ledgerly.Api.csproj", "src/Ledgerly.Api/"]
RUN dotnet restore "src/Ledgerly.Api/Ledgerly.Api.csproj"
COPY src/ src/
WORKDIR /src/src/Ledgerly.Api
RUN dotnet publish "Ledgerly.Api.csproj" --configuration Release --output /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "dotnet Ledgerly.Api.dll --urls http://0.0.0.0:${PORT:-8080}"]
