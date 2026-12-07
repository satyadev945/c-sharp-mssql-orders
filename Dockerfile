FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Orders.sln .
COPY src/Orders.Api/Orders.Api.csproj src/Orders.Api/
RUN dotnet restore src/Orders.Api/Orders.Api.csproj
COPY src/Orders.Api/ src/Orders.Api/
RUN dotnet publish src/Orders.Api/Orders.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
ENV DB_HOST=localhost
ENV DB_PORT=1433
ENV DB_NAME=ordersdb
ENV DB_USER=sa
ENV DB_PASSWORD=ChangeMe_123
ENV ConnectionStrings__OrdersDb="Server=localhost,1433;Database=ordersdb;User Id=sa;Password=ChangeMe_123;TrustServerCertificate=True;Encrypt=False;Pooling=True"
EXPOSE 8080
ENTRYPOINT ["dotnet", "Orders.Api.dll"]
