# 🏠 Home Services Platform

![Backend CI](https://github.com/mariamelliithy/home-services-platform/actions/workflows/backend-ci.yml/badge.svg)
![Frontend CI](https://github.com/mariamelliithy/home-services-platform/actions/workflows/frontend-ci.yml/badge.svg)
![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)

A full-stack home services marketplace that connects **service providers** (cleaners, cooks, gardeners, and more) with **homeowners** who need help around the house.

---

## ✨ Features

- **Provider registration** — sign up with your skills, availability, and hourly rate
- **Client requests** — post your address, service type, and preferred date
- **Smart matching** — browse and filter providers by service type and location
- **Booking management** — request, confirm, and track service bookings
- **Reviews & ratings** — leave feedback after each completed job
- **Admin dashboard** — manage users, providers, and platform activity

---

## 🧱 Tech Stack

| Layer | Technology |
|---|---|
| Frontend | Angular 17, TypeScript, Angular Material |
| Backend | .NET 8, ASP.NET Core Web API |
| Database | PostgreSQL + Entity Framework Core |
| Caching | Redis |
| Auth | ASP.NET Identity + JWT |
| Architecture | Clean Architecture + CQRS (MediatR) |
| Containerization | Docker + Docker Compose |
| CI/CD | GitHub Actions |

---

## 📁 Project Structure

```
home-services-platform/
├── .github/workflows/        # CI/CD pipelines
├── frontend/                 # Angular application
├── backend/                  # .NET Clean Architecture solution
├── docker/                   # Dockerfiles
└── docker-compose.yml        # Local development setup
```

---

## 🚀 Getting Started

### Prerequisites

- [Node.js 20+](https://nodejs.org/)
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Run with Docker (recommended)

```bash
# Clone the repository
git clone https://github.com/mariamelliithy/home-services-platform.git
cd home-services-platform

# Start all services
docker-compose up --build
```

The app will be available at:
- Frontend: http://localhost:4200
- Backend API: http://localhost:5000
- Swagger UI: http://localhost:5000/swagger

### Run locally (without Docker)

**Backend:**
```bash
cd backend
dotnet restore
dotnet ef database update --project src/HomeServices.Infrastructure
dotnet run --project src/HomeServices.API
```

**Frontend:**
```bash
cd frontend
npm install
ng serve
```

---

## ⚙️ Environment Variables

Create a `.env` file in the root (never commit this file):

```env
# Database
DB_CONNECTION_STRING=Host=localhost;Database=homeservices;Username=postgres;Password=yourpassword

# JWT
JWT_SECRET=5a560e099ac848e81dbcab086b556cc826e0d8a8578a98e10a599e74517fad05
JWT_ISSUER=HomeServicesAPI
JWT_AUDIENCE=HomeServicesClient
JWT_EXPIRY_MINUTES=60

# Redis
REDIS_CONNECTION=localhost:6379

# Email (optional)
SMTP_HOST=smtp.example.com
SMTP_PORT=587
SMTP_USER=your@email.com
SMTP_PASS=yourpassword
```

---

## 🧪 Running Tests

**Backend:**
```bash
cd backend
dotnet test
```

**Frontend:**
```bash
cd frontend
ng test --watch=false --code-coverage
```

---

## 📖 API Documentation

Once the backend is running, visit:
```
http://localhost:5000/swagger
```

---

## 🌿 Branching Strategy

| Branch | Purpose |
|---|---|
| `main` | Production — protected, deploys automatically |
| `develop` | Staging — merge PRs here first |
| `feature/*` | New features (e.g. `feature/provider-profile`) |
| `fix/*` | Bug fixes (e.g. `fix/booking-status`) |
| `chore/*` | Config, deps, refactoring |

---

## 🤝 Contributing

1. Fork the repository
2. Create your branch from `develop`: `git checkout -b feature/your-feature`
3. Commit your changes: `git commit -m "feat: add provider availability calendar"`
4. Push to the branch: `git push origin feature/your-feature`
5. Open a Pull Request to `develop`

**PR checklist:**
- [ ] Tests pass locally
- [ ] No linting errors
- [ ] Relevant documentation updated
- [ ] Linked to an issue (if applicable)

---

## 📄 License

This project is licensed under the MIT License — see the [LICENSE](LICENSE) file for details.
