# Invoicing Service - Local Setup Guide

This guide walks through everything required to run the Invoicing Service API from a clean machine. It assumes no .NET SDK or database tooling is installed yet.

## 1. Prerequisites

- **.NET SDK 9.0**  
  - Windows: `winget install Microsoft.DotNet.SDK.9`  
  - macOS (Homebrew): `brew install --cask dotnet-sdk` (ensure the installed version is 9.x)  
  - Linux: follow the [official instructions](https://learn.microsoft.com/dotnet/core/install/linux) for your distribution.  
  Verify the install with `dotnet --info` (should report `SDK Version: 9.0.x`).
- **SQL Server 2022 or later** (for example via Docker) plus the `sqlcmd` utility or another SQL client to run scripts.
- (Optional) **Docker Desktop** to host SQL Server in a container - recommended for consistent local environments.

## 2. Clone the repository

```powershell
git clone https://github.com/<your-org>/InvoicingService.git
cd InvoicingService
```

## 3. Provision SQL Server

Any SQL Server 2022+ instance will work. If you already have a local or remote server available, feel free to use it and skip the Docker instructions entirely; the container is purely optional.

### Option A - Use an existing/local SQL Server (default path)

Install SQL Server Developer Edition or SQL Server Express (if it is not already available) and ensure it accepts TCP connections on `localhost,1433`. Create an administrator login (for example `sa`) and note the password for the next steps.

### Option B - Start a disposable SQL Server in Docker (optional)

```powershell
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=Your_password123" `
  -p 1433:1433 --name invoicing-sql `
  -d mcr.microsoft.com/mssql/server:2022-latest
```

Wait until `docker logs invoicing-sql` shows `SQL Server is now ready for client connections.`  
The container exposes SQL Server on `localhost,1433` with the `sa` login.

## 4. Create the schema and sample data

Run the script at `docs/database/initial-schema.sql` against your SQL Server instance. It creates the `InvoicingDb` database, configures all tables, constraints, triggers, and helper functions, and aligns with what the application expects. The script does not seed sample data, so new endpoints will return empty collections until you create records via the API.

Examples:

- **Using `sqlcmd` (installed with SQL Server tools):**
  ```powershell
  sqlcmd -S localhost,1433 -U sa -P Your_password123 -i .\docs\database\initial-schema.sql
  ```
- **Using Docker container utilities:**
  ```powershell
  docker cp .\docs\database\initial-schema.sql invoicing-sql:/tmp/initial-schema.sql
  docker exec -it invoicing-sql /opt/mssql-tools18/bin/sqlcmd `
    -S localhost -U sa -P Your_password123 -C -i /tmp/initial-schema.sql
  ```
- **Using GUI tools** (SQL Server Management Studio, Azure Data Studio): open the script, connect to the instance, and execute it.

## 5. Configure the application connection string

The API reads connection strings from .NET user secrets (to keep credentials out of source control).

```powershell
cd InvoicingService.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=InvoicingDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True;MultipleActiveResultSets=True;"
cd ..
```

The `TrustServerCertificate=True` flag is useful for local or containerized SQL Server instances. Adjust the credentials if you changed them in earlier steps.

## 6. Restore dependencies and build

```powershell
dotnet restore
dotnet build
```

Both commands should complete without errors.

## 7. Run the API

```powershell
dotnet run --project InvoicingService.API
```

The API listens on:

- HTTP: `http://localhost:5008`
- HTTPS: `https://localhost:7263`

When running in `Development` (default), Swagger UI is available at `https://localhost:7263/swagger`.  
Endpoint documentation is also available in `docs/API.md`.

For hot reload during development you can use:

```powershell
dotnet watch --project InvoicingService.API run
```

## 8. Smoke-test the service

After the API starts, try hitting the health endpoint:

```powershell
curl http://localhost:5008/health
```

You should receive `Healthy`. You can also call one of the sample endpoints, for example:

```powershell
curl http://localhost:5008/api/v1/products
```

If you have not added any products yet, this will return an empty array.

## 9. Troubleshooting

- **`dotnet` commands not found** - confirm the .NET SDK installation path is in your `PATH`. Re-open the terminal after installing.
- **Cannot connect to SQL Server** - ensure the container or service is running and the firewall allows TCP 1433. For Docker on macOS/Windows, use `localhost` as the host name.
- **Login failed for user 'sa'** - double-check the password and that SQL Server is configured for SQL authentication.
- **`A network-related or instance-specific error occurred`** - the connection string is wrong or SQL Server is not reachable. Verify with `sqlcmd -S localhost,1433 -U sa -P ...`.
- **Swagger shows but endpoints return 500** - make sure the schema script was executed and that the connection string points to the correct database.

## 10. Next steps

- Run `dotnet format` or your preferred linter before committing changes.
- Update `docs/API.md` if you add or change endpoints.