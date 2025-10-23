FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["InvoicingService.API/InvoicingService.API.csproj", "InvoicingService.API/"]
COPY ["InvoicingService.Infrastructure/InvoicingService.Infrastructure.csproj", "InvoicingService.Infrastructure/"]
COPY ["InvoicingService.Application/InvoicingService.Application.csproj", "InvoicingService.Application/"]
COPY ["InvoicingService.Domain/InvoicingService.Domain.csproj", "InvoicingService.Domain/"]
RUN dotnet restore "InvoicingService.API/InvoicingService.API.csproj"
COPY . .
WORKDIR "/src/InvoicingService.API"
RUN dotnet build "./InvoicingService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./InvoicingService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "InvoicingService.API.dll"]
