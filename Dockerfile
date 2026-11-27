FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY WaslOrders.sln ./
COPY src/WaslOrders.Domain/WaslOrders.Domain.csproj src/WaslOrders.Domain/
COPY src/WaslOrders.Application/WaslOrders.Application.csproj src/WaslOrders.Application/
COPY src/WaslOrders.Infrastructure/WaslOrders.Infrastructure.csproj src/WaslOrders.Infrastructure/
COPY src/WaslOrders.Web/WaslOrders.Web.csproj src/WaslOrders.Web/

RUN dotnet restore src/WaslOrders.Web/WaslOrders.Web.csproj

COPY src/ src/
RUN dotnet publish src/WaslOrders.Web/WaslOrders.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "WaslOrders.Web.dll"]
