# Ledgerly

Ledgerly is an ASP.NET Core Web API and React/Vite frontend. The API targets .NET 10 and uses PostgreSQL, EF Core migrations, and JWT authentication.

## Prerequisites

- .NET 10 SDK
- Node.js 20.19+ and npm
- PostgreSQL

## Run locally

Set the backend environment in PowerShell (keep secrets private):

```powershell
$env:DATABASE_URL = "postgresql://<username>:<password>@<host>/<database>?sslmode=require"
$env:JWT_SECRET = "<private-random-secret-at-least-32-characters>"
$env:FRONTEND_URL = "http://localhost:5173"
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:PORT = "8080"
dotnet run --no-launch-profile --project backend\src\Ledgerly.Api
```

The API listens at `http://localhost:8080` by default, applies pending EF Core migrations at startup, and requires a database role that can create and alter application tables. `GET /api/v1/health` returns `ok` when the database is reachable and `503` otherwise. Swagger is available only when `ENABLE_SWAGGER=true`.

Run the frontend in a second terminal:

```powershell
Copy-Item frontend\.env.example frontend\.env
Set-Location frontend
npm ci
npm run dev
```

The frontend is served at the URL Vite prints (typically `http://localhost:5173`). Set `VITE_API_URL` in `frontend\.env` to the backend base URL.

## API

- `POST /api/v1/auth/register`
- `POST /api/v1/auth/login`
- `GET /api/v1/auth/me`
- `GET /api/v1/categories`
- `GET /api/v1/expenses`
- `GET /api/v1/reports/monthly-summary?year=2026&month=12`

Categories and expenses are scoped to the authenticated user. Expense listing supports inclusive `from`/`to` dates, `categoryId`, and `page`/`pageSize` (defaults: 1 and 20; maximum page size: 100). Categories with assigned expenses cannot be deleted; the API returns `409 Conflict`.

## Deployment

See [DEPLOYMENT.md](./DEPLOYMENT.md) for the Render and Neon configuration, required environment variables, and Docker instructions.
