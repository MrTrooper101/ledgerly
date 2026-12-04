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
dotnet ef database update --project backend/src/Ledgerly.Api
dotnet run --project backend/src/Ledgerly.Api --urls http://localhost:5000
```

The health endpoint is available at `http://localhost:5000/api/v1/health` and returns `ok`. Swagger is available at `/swagger` in Development.

Authentication is available at `POST /api/v1/auth/register`, `POST /api/v1/auth/login`, and `GET /api/v1/auth/me`. Use the login token with Swagger's **Authorize** button for authenticated requests. Categories with assigned expenses cannot be deleted; the API returns `409 Conflict`.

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
