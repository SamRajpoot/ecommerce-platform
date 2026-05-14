# Ecommerce Platform

This workspace contains a production-oriented full-stack ecommerce application:

- `backend/` - ASP.NET Core (.NET 8) Web API with Identity, JWT, Stripe, invoices, and admin APIs
- `frontend/` - React + Vite + Tailwind app with checkout and admin pages
- `tests/` - admin and payment flow tests
- `docker-compose.yml` - SQL Server, backend, and frontend orchestration
- `postman/` - API collection and environment
- `DEPLOYMENT.md` - environment and deployment instructions

Quick start:

```bash
docker compose up --build
```

For local development and deployment details, see [DEPLOYMENT.md](DEPLOYMENT.md).
