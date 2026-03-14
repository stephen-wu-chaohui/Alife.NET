# alife-church-app

Monorepo for Alife church MVP.

## Structure

- `backend/src/Alife.Domain`
- `backend/src/Alife.Application`
- `backend/src/Alife.Infrastructure`
- `backend/src/Alife.Api`
- `backend/src/Alife.DbMigrator`
- `backend/tests/Alife.Tests.Unit`
- `frontend/alife-web`
- `docs`

## Prerequisites

- .NET 8 SDK
- Node.js 20+
- Docker Desktop

## 1) Start SQL Server

```bash
cd backend
docker compose up -d
```

SQL Server runs on `localhost,14333`.

## 2) Apply migrations + seed

```bash
cd backend
dotnet run --project src/Alife.DbMigrator
```

Seed includes:
- Church group (`AccessType=Protected`, open)
- Example groups under church
- Global pages in EN + ZH
- Admin member and sample leader/co-leader members

## 3) Run API

```bash
cd backend
dotnet run --project src/Alife.Api --urls http://localhost:5000
```

## 4) Run frontend

```bash
cd frontend/alife-web
npm install
npm run dev
```

Frontend default API target is `http://localhost:5000` and uses cookie auth with `withCredentials=true`.

## Auth model

- JWT is stored in HttpOnly cookie `alife_auth`.
- No localStorage token usage.
- API reads JWT from cookie via JwtBearer `OnMessageReceived`.
- Identity for "current member" always comes from JWT `sub`.

## Guest -> register flow

1. Frontend calls `GET /api/me`.
2. If 401: frontend calls `POST /api/auth/guest`, then retries `GET /api/me`.
3. User verifies phone:
   - `POST /api/members/phone/start`
   - `POST /api/members/phone/confirm` (stub valid code: `000000`)
4. User completes profile: `POST /api/members/register`.
5. API issues longer-lived JWT cookie.

## Seed admin info

- Seed admin email: `admin@alife.local`
- Seed admin phone: `+10000000001`
- Development convenience login: `POST /api/auth/dev/admin` (development only)

## Notes

- Group/role authorization is DB checked per request.
- JWT intentionally contains minimal claims and does not carry group roles.
- EF migrations are in `backend/src/Alife.Infrastructure/Persistence/Migrations`.
