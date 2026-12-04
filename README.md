# Ledgerly

Ledgerly is scaffolded as an ASP.NET Core Web API and a React/Vite frontend. The API targets .NET 10 (LTS); PostgreSQL is configured through environment variables. The initial EF Core migration defines Users, Categories, and Expenses, and the API includes registration, login, and authenticated user endpoints.

## Prerequisites

- .NET 10 SDK
- Node.js 20.19+ and npm
- PostgreSQL for the API's configured database connection

## Run the backend

From the repository root, set the connection string and a private JWT signing key (at least 32 bytes). Keep these values in your environment; do not commit them.

PowerShell:

```powershell
$env:DATABASE_URL = "postgresql://<username>:<password>@<host>/<database>?sslmode=require"
$env:JWT_SIGNING_KEY = "<your-private-random-key-at-least-32-bytes>"
dotnet run --project backend\src\Ledgerly.Api --urls http://localhost:5000
```

The API applies pending EF Core migrations during startup, so the configured database must be reachable and the database user must have permission to create or alter tables. The health endpoint is available at `http://localhost:5000/api/v1/health` and returns `ok`. Swagger is available at `/swagger` in Development.

Authentication is available at `POST /api/v1/auth/register`, `POST /api/v1/auth/login`, and `GET /api/v1/auth/me`. Use the login token with Swagger's **Authorize** button for authenticated requests. Categories with assigned expenses cannot be deleted; the API returns `409 Conflict`.

Categories and expenses are scoped to the authenticated user. Expense listing supports inclusive `from`/`to` dates, `categoryId`, and `page`/`pageSize` (defaults: 1 and 20; maximum page size: 100). The monthly report is available at `GET /api/v1/reports/monthly-summary?year=2026&month=12`.

To build or run the API in Docker for Render, configure `DATABASE_URL` and `JWT_SIGNING_KEY` in the service's environment. Set the Docker build context to `backend` and the Dockerfile path to `backend/Dockerfile`.

## Run the frontend

In a second terminal:

```powershell
Copy-Item frontend/.env.example frontend/.env
Set-Location frontend
npm install
npm run dev
```

Set `VITE_API_URL` in `frontend/.env` to the backend base URL (the default is `http://localhost:5000`). Vite serves the frontend at the URL printed in the terminal, typically `http://localhost:5173`.

Build the frontend with `npm run build` from `frontend`.

## Deploy to Render

The root `render.yaml` defines the API Docker service and the frontend static site, including the rewrite needed for frontend routes. To deploy:

1. Connect this repository to Render and create a Blueprint from `render.yaml`.
2. Provide `DATABASE_URL` for a production PostgreSQL database, `FRONTEND_URL` for the frontend's exact HTTPS origin (no trailing slash), and `VITE_API_URL` for the API's HTTPS base URL. These are entered in Render and are not stored in the repository. Use the service URLs shown in the Render dashboard.
3. If you change either service URL or add a custom domain, update the corresponding environment variable. `VITE_API_URL` is a build-time setting, so redeploy the frontend after changing it.
4. Confirm the API health check succeeds, then test registration, login, and a direct refresh of `/dashboard`.

Render generates `JWT_SIGNING_KEY` for the API. The database is intentionally not provisioned by this Blueprint; the API applies EF Core migrations at startup, so the database account must have permission to create and alter tables. Use a production database with backups enabled, and review Render's service plan and costs before deploying.
