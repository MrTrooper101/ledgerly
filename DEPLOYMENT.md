# Ledgerly deployment

This repository deploys the API as a Docker web service and the frontend as a Render static site. Configure the API in Singapore to be close to the existing Ledgerly Neon project.

## Render settings

1. Connect the repository to Render and create a Blueprint from the root `render.yaml`.
2. The API service uses the Docker runtime, Dockerfile path `backend/Dockerfile`, Docker build context `backend`, Singapore region, and `/api/v1/health` as its health-check path. These Docker paths are relative to the repository root. The API build filter limits automatic deploys to changes under `backend/`. Do not set `PORT` manually; Render provides it. The API listens on `0.0.0.0` and defaults to port `8080` outside Render.
3. The frontend is a static site with root directory `frontend`, build command `npm ci && npm run build`, and publish directory `dist`. The `public/_redirects` file supports React Router direct navigation and refreshes.
4. After Render assigns the service URLs, set the environment values in the service's **Environment** page. Do not commit production values.
5. Redeploy the frontend after changing `VITE_API_URL`, because Vite embeds it at build time.

Use the HTTPS URLs shown by Render, with no trailing slash. If you add custom domains, set the matching custom origin/base URL.

## Environment variables

| Variable | Required | Where to set it | Value |
| --- | --- | --- | --- |
| `DATABASE_URL` | Yes | Render API service | Neon direct PostgreSQL URI for the production branch. Use `postgresql://...` or `postgres://...` with the non-pooled hostname. Keep this secret. API startup applies migrations, which require a direct connection. SSL mode is forced to `Require`. |
| `JWT_SECRET` | Yes | Render API service | Private secret at least 32 characters long. `render.yaml` generates a random value; keep it private and stable across deploys. |
| `FRONTEND_URL` | Yes | Render API service | Exact frontend origin, e.g. `https://ledgerly-frontend.onrender.com`, without a trailing slash. This is the only allowed CORS origin. |
| `ASPNETCORE_ENVIRONMENT` | Yes | Render API service | `Production`; set by the Blueprint. |
| `PORT` | Render-managed | Render API service | Render supplies this. Do not override it in the dashboard. For local Docker, set `8080`; the API default is `8080`. |
| `ENABLE_SWAGGER` | Optional | Render API service | `false` in the Blueprint. Set to `true` only when intentionally exposing Swagger. |
| `VITE_API_URL` | Yes | Render frontend static site | API base URL, e.g. `https://ledgerly-api.onrender.com`, without `/api/v1`. This is a build-time variable. For local development, copy `frontend/.env.example` to `frontend/.env`. |

Set `DATABASE_URL`, `JWT_SECRET`, `FRONTEND_URL`, and `ASPNETCORE_ENVIRONMENT` on the API service. Set `VITE_API_URL` on the frontend service.

## Neon settings

Use the existing Neon project named `ledgerly` in `aws-ap-southeast-1` (Singapore), on its `production` default branch. Do not create another project for deployment. In the Neon Console's **Connect** dialog, select the direct connection (pooling disabled) and place its URI in the Render API service's `DATABASE_URL`. The hostname must not contain `-pooler`; startup migrations need a direct connection. The API accepts both `postgres://` and `postgresql://` URIs, converts them to Npgsql format, and enforces SSL.

The role in `DATABASE_URL` must be allowed to create and alter application tables. The API logs whether migrations are pending and whether they completed. Protect the production branch and configure backups/restore retention appropriate to your data. Use a separate Neon branch for local validation; local startup automatically applies migrations and must not point at production.

## Build and run the Docker image locally

From the repository root:

```powershell
docker build -t ledgerly-api -f backend\Dockerfile backend
```

For validation, use a temporary Neon test branch and keep its URI and JWT secret private:

```powershell
$env:DATABASE_URL = "<direct Neon test-branch connection URI>"
$env:JWT_SECRET = "<private secret at least 32 characters>"
$env:FRONTEND_URL = "http://localhost:5173"
$env:ASPNETCORE_ENVIRONMENT = "Production"
$env:PORT = "8080"
docker run --rm -p 8080:8080 --env DATABASE_URL --env JWT_SECRET --env FRONTEND_URL --env ASPNETCORE_ENVIRONMENT --env PORT ledgerly-api
```

In another terminal, request `http://localhost:8080/api/v1/health`. A healthy API and reachable database return `200` with `ok`; an unavailable database returns `503`.
