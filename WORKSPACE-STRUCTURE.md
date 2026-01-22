# Clinic Management System - Unified Workspace Structure

## 📁 Project Layout

```
ClinicManagementSystem/
├── src/
│   ├── ClinicManagementSystem.API/           # REST API Layer (.NET 8)
│   │   ├── Controllers/                      # 10 REST API Controllers
│   │   ├── Program.cs                        # Startup & Middleware Configuration
│   │   ├── appsettings.json                  # Configuration (JWT, CORS, DB)
│   │   ├── ClinicManagementSystem.API.csproj
│   │   └── Properties/launchSettings.json    # Launch profiles (Port 5025)
│   │
│   ├── ClinicManagementSystem.Application/   # Application Layer (CQRS)
│   │   ├── Features/                         # 50+ CQRS Handlers
│   │   │   ├── Appointment/
│   │   │   ├── Consultation/
│   │   │   ├── Prescription/
│   │   │   ├── Billing/
│   │   │   ├── Attendance/
│   │   │   ├── Auth/
│   │   │   ├── User/
│   │   │   ├── Patient/
│   │   │   └── Doctor/
│   │   ├── DTOs/                             # 35+ Data Transfer Objects
│   │   ├── Services/                         # Business Logic Services
│   │   ├── DependencyInjection.cs            # MediatR & Service Registration
│   │   └── ClinicManagementSystem.Application.csproj
│   │
│   ├── ClinicManagementSystem.Domain/        # Domain Layer (DDD)
│   │   ├── Entities/                         # 17 Domain Entities
│   │   │   ├── Appointment.cs
│   │   │   ├── Consultation.cs
│   │   │   ├── Prescription.cs
│   │   │   ├── Invoice/Billing entities
│   │   │   ├── Attendance.cs
│   │   │   ├── Doctor.cs
│   │   │   ├── Patient.cs
│   │   │   └── ...
│   │   ├── Common/                           # Base Classes & Interfaces
│   │   └── ClinicManagementSystem.Domain.csproj
│   │
│   ├── ClinicManagementSystem.Infrastructure/ # Infrastructure Layer
│   │   ├── Persistence/                      # EF Core & Database Config
│   │   │   ├── Configurations/               # 18 Entity Configurations
│   │   │   ├── ApplicationDbContext.cs       # EF Core DbContext
│   │   │   └── Seeders/                      # Data Seeding
│   │   ├── Services/                         # Infrastructure Services
│   │   ├── DependencyInjection.cs
│   │   └── ClinicManagementSystem.Infrastructure.csproj
│   │
│   └── ClinicManagementSystem.UI/            # React Frontend (NEW - UNIFIED)
│       ├── src/
│       │   ├── api/                          # Axios API Client
│       │   │   └── client.ts                 # 20+ API Methods
│       │   ├── components/                   # React Components
│       │   ├── pages/                        # Page Components
│       │   ├── store/                        # Zustand Store
│       │   ├── types/                        # TypeScript Types
│       │   ├── layouts/                      # Layout Components
│       │   └── App.tsx
│       ├── public/                           # Static Assets
│       ├── package.json                      # React Dependencies
│       ├── vite.config.ts                    # Vite Config (Port 5173)
│       ├── tsconfig.json                     # TypeScript Config
│       ├── .env.local                        # Environment Variables (Dev)
│       ├── .env.example                      # Environment Template
│       ├── index.html                        # HTML Entry Point
│       ├── eslint.config.js                  # ESLint Configuration
│       └── README.md                         # Frontend Documentation
│
├── tests/                                     # Test Projects (Future)
│
├── docs/                                      # Documentation
│   ├── 01-database-schema.md                 # Database Design
│   ├── 02-api-contracts.md                   # API Specifications
│   ├── 03-aws-deployment-architecture.md    # Deployment Guide
│   └── 04-rbac-system.md                     # RBAC Configuration
│
├── ClinicManagementSystem.sln                # Visual Studio Solution
├── INTEGRATION-SUMMARY.md                    # Integration Overview
├── UI-BACKEND-INTEGRATION.md                 # Setup & Testing Guide
├── QUICK-START.md                            # Quick Reference
├── WORKSPACE-STRUCTURE.md                    # This file
├── README.md                                 # Project Overview
└── GETTING-STARTED.md                        # Getting Started Guide
```

---

## 🎯 Key Changes (Workspace Consolidation)

### Before
```
/Projects/
├── ClinicManagementSystem/          (Backend)
│   └── src/
│       ├── ClinicManagementSystem.API/
│       ├── ClinicManagementSystem.Application/
│       ├── ClinicManagementSystem.Domain/
│       ├── ClinicManagementSystem.Infrastructure/
│       └── ClinicManagementSystem.UI/        (EMPTY)
│
└── ClinicManagementSystem-UI/       (Frontend - SEPARATE WORKSPACE)
    ├── src/
    ├── package.json
    ├── vite.config.ts
    └── .env.local
```

### After (Current)
```
/Projects/
└── ClinicManagementSystem/          (UNIFIED WORKSPACE)
    └── src/
        ├── ClinicManagementSystem.API/       (Backend API)
        ├── ClinicManagementSystem.Application/ (CQRS)
        ├── ClinicManagementSystem.Domain/    (Domain)
        ├── ClinicManagementSystem.Infrastructure/ (Infrastructure)
        └── ClinicManagementSystem.UI/        (React Frontend - NOW UNIFIED ✅)
            ├── src/
            ├── package.json
            ├── vite.config.ts
            └── .env.local
```

---

## 🚀 Running the Unified Project

### Terminal 1 - Start Backend
```bash
cd /Users/harveydevakumar/projects/ClinicManagementSystem
dotnet run --project src/ClinicManagementSystem.API
# Backend runs on: http://localhost:5025
```

### Terminal 2 - Start Frontend
```bash
cd /Users/harveydevakumar/projects/ClinicManagementSystem/src/ClinicManagementSystem.UI
npm run dev
# Frontend runs on: http://localhost:5173
```

### Terminal 3 - Optional: Watch Tests
```bash
cd /Users/harveydevakumar/projects/ClinicManagementSystem
dotnet test --watch
```

---

## 📦 Development Stack

### Backend (.NET 8)
- **API Framework**: ASP.NET Core 8
- **Architecture**: Clean Architecture + CQRS
- **ORM**: Entity Framework Core
- **Database**: PostgreSQL
- **Authentication**: JWT with Refresh Tokens
- **Validation**: FluentValidation
- **Mapping**: AutoMapper
- **Patterns**: MediatR for CQRS

### Frontend (React 19)
- **Framework**: React 19 with TypeScript
- **Build Tool**: Vite
- **HTTP Client**: Axios
- **State Management**: Zustand
- **Routing**: React Router v6
- **Styling**: Tailwind CSS (optional)
- **Package Manager**: npm

---

## 🔌 API Communication

- **Backend URL**: `http://localhost:5025/api`
- **Frontend URL**: `http://localhost:5173`
- **API Client**: Axios with JWT injection
- **Authentication**: Cookies-based JWT tokens
- **CORS**: Enabled for localhost:5173

---

## 📝 Environment Configuration

### Backend (.NET)
File: `src/ClinicManagementSystem.API/appsettings.json`

Key settings:
- `ConnectionStrings.DefaultConnection` - PostgreSQL connection
- `JwtSettings` - JWT token configuration
- `Cors.AllowedOrigins` - CORS policy

### Frontend (React)
File: `src/ClinicManagementSystem.UI/.env.local`

```env
VITE_API_URL=http://localhost:5025/api
VITE_APP_NAME=Clinic Management System
VITE_APP_VERSION=1.0.0
VITE_ENABLE_NOTIFICATIONS=true
VITE_ENABLE_ANALYTICS=false
```

---

## ✅ Benefits of Unified Workspace

1. **Single Repository**: Everything in one place
2. **Easier Deployment**: Both backend and frontend in one folder
3. **Shared Documentation**: Centralized docs, guides, and configuration
4. **Simplified Development**: No need to switch between workspaces
5. **Better Version Control**: Backend and frontend versioned together
6. **Team Collaboration**: Single git repository with clear structure
7. **CI/CD Simplification**: One build pipeline for entire project

---

## 📚 Related Documentation

- `INTEGRATION-SUMMARY.md` - Complete integration overview
- `UI-BACKEND-INTEGRATION.md` - Detailed setup & testing guide
- `QUICK-START.md` - Quick reference commands
- `docs/01-database-schema.md` - Database design
- `docs/02-api-contracts.md` - API specifications

---

## 🔄 Next Steps

1. ✅ Workspace unified
2. ⏳ Run database migrations: `dotnet ef database update`
3. ⏳ Seed initial data for RBAC and users
4. ⏳ Start backend and frontend in parallel
5. ⏳ Test end-to-end workflows through React UI
6. ⏳ Build out UI components for all features

---

**Status**: Unified workspace is ready! Both backend and frontend are now in the same project structure for streamlined development.
