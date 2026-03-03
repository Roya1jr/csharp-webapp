# C# Svelte Webapp

A full-stack web application with a Svelte 5 SPA frontend, ASP.NET backend, and PostgreSQL database running in a single container.

## Stack

- **Frontend**: Svelte 5 + Vite + Bun + DaisyUI / Tailwind
- **Backend**: ASP.NET  + Npgsql + BCrypt + JWT
- **Database**: PostgreSQL 16
- **Server**: nginx for reverse proxy & static file serving
- **Container**: Podman / Docker

Everything runs inside a single container. nginx serves the pre-built static frontend and proxies all `/api/` requests to the .NET backend.

## Prerequisites

- Podman + podman-compose (or Docker + docker compose) sub podman-compose for docker compose in commands if docker installed instead of podman and vica versa
- ASP.NET
- Node
- Bun

## Getting Started

### 1. Clone the repo

```bash
git clone https://github.com/Roya1jr/csharp-webapp.git
cd csharp-webapp
```

### 2. Configure environment

Edit `start.sh` to set your secrets:

JWT_SECRET must be at least 32 characters (256 bits) for HS256.

### 3. Build the container

Using compose (recommended):
```bash
podman-compose build
```

Or build the image directly:

```bash
podman build -t myapp .
```

To force a clean rebuild with no cache:
```bash
podman-compose build --no-cache
```

Or directly:
```bash
podman build --no-cache -t myapp .
```

### 4. Run

```bash
podman-compose up
```

App is available at **http://localhost:8080**.

To run in the background:

```bash
podman-compose up -d
podman-compose logs -f
```

### 4. Rebuild after changes

```bash
podman-compose down
podman-compose build --no-cache
podman-compose up
```

## API Endpoints

| Method | Path | Auth | Description |
|--------|------|------|-------------|
| POST | `/api/register` | No | Register a new user |
| POST | `/api/login` | No | Login, returns JWT |
| GET | `/api/user` | Yes | Get current user details |
| PATCH | `/api/user` | Yes | Update name and surname |

Authenticated requests require the header:
```
Authorization: Bearer <token>
```

## Project Structure

```
.
├── backend
│   ├── appsettings.Development.json
│   ├── appsettings.json
│   ├── backend.csproj
│   ├── bin
│   ├── obj
│   ├── Program.cs
│   └── Properties
├── bun.lock
├── compose.yaml
├── Containerfile
├── db
│   └── init.sql
├── frontend
│   ├── bun.lock
│   ├── dist
│   ├── index.html
│   ├── node_modules
│   ├── package.json
│   ├── public
│   ├── src
│   ├── svelte.config.js
│   ├── tsconfig.app.json
│   ├── tsconfig.json
│   ├── tsconfig.node.json
│   └── vite.config.ts
├── package.json
├── README.md
└── start.sh
```


## Notes

- The frontend is compiled at **build time** and baked into the image — it is not rebuilt at runtime.
- JWT tokens expire after 2 hours.
- Database credentials and JWT secret are set via environment variables in `start.sh`.
