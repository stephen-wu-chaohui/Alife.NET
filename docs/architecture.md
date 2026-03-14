# Alife MVP Architecture

## Backend

- Clean Architecture project references:
  - Domain: no dependencies
  - Application -> Domain
  - Infrastructure -> Application + Domain
  - Api -> Application + Infrastructure
  - DbMigrator -> Infrastructure + Application

## Security

- Cookie-based JWT (`alife_auth`, HttpOnly)
- JWT read from cookie in JwtBearer middleware
- Current identity from JWT `sub` only
- Membership/role checks query DB on each request

## Domain highlights

- Group hierarchy with Church root
- Membership lifecycle: invited/requested/approved/rejected/removed
- Page lifecycle: draft -> visible to group/public
- Section link replacement with ownership checks

## Frontend

- Vue 3 SPA (Vite + Tailwind + Pinia + Router + Axios)
- Axios always sends cookies (`withCredentials=true`)
- Bootstrap flow ensures guest identity exists before app usage
