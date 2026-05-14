# Deployment Guide

## Local Development

### Backend
Set the connection string and Stripe/JWT configuration in `backend/appsettings.json` or environment variables.

```bash
cd backend
dotnet restore
dotnet run
```

### Frontend
Install dependencies and point the app to the backend API.

```bash
cd frontend
npm install
npm run dev
```

Set `VITE_API_BASE_URL` to your backend API URL if needed.

## Docker Deployment

This repository includes a `docker-compose.yml` file that starts:
- SQL Server 2022 Developer container
- ASP.NET Core backend container
- React frontend container served by Nginx

### Start all services

```bash
docker compose up --build
```

### Service URLs
- Frontend: `http://localhost:3000`
- Backend API: `http://localhost:5000`
- SQL Server: `localhost,1433`

### Default SQL Server Credentials
- Username: `sa`
- Password: `YourStrong!Passw0rd123`

Update these values before production use.

## Environment Variables

Backend:
- `ConnectionStrings__DefaultConnection`
- `JwtSettings__SecretKey`
- `JwtSettings__Issuer`
- `JwtSettings__Audience`
- `JwtSettings__ExpiryMinutes`
- `Stripe__PublishableKey`
- `Stripe__SecretKey`
- `Stripe__WebhookSecret`

Frontend:
- `VITE_API_BASE_URL`

## Database Setup

The backend uses Entity Framework Core migrations on startup for relational providers. In Docker, the SQL Server container is provided by Compose and the backend migrates automatically when it starts.

If you want to initialize the database manually, run `scripts/init.sql` against the SQL Server instance first.

## Production Notes

- Replace all test JWT and Stripe secrets.
- Use HTTPS behind a reverse proxy.
- Store secrets in Azure App Configuration, Key Vault, or your platform's secret manager.
- Run the backend migrations before exposing the API publicly.
