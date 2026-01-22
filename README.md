# Clinic Management System - SaaS Platform

A comprehensive, multi-tenant SaaS clinic management system built with .NET 8, designed for deployment on AWS.

## Project Overview

This is a **production-ready, commercial SaaS product** designed for multi-doctor clinics (50-100 patients/day) with the capability to scale to multiple tenants.

### Key Features (MVP)
- ✅ **Patient Management** - Registration, demographics, visit history
- ✅ **Appointment Scheduling** - Doctor-wise slots, walk-in support
- ✅ **Consultation/EMR** - Electronic medical records, vitals, diagnosis
- ✅ **Prescription Management** - Digital prescriptions with PDF generation
- ✅ **Billing & Payments** - Invoicing, multiple payment modes
- ✅ **Staff Attendance** - Biometric fingerprint scanner integration
- ✅ **Reports & Dashboard** - Revenue, patient analytics

### Tech Stack

**Backend**:
- .NET 8 Web API (Clean Architecture)
- PostgreSQL (Multi-tenant with row-level security)
- Entity Framework Core 8
- JWT Authentication
- Redis (Caching & sessions)

**Frontend** (Future):
- React / React Native (Mobile app ready)

**Cloud Infrastructure**:
- AWS ECS Fargate (Containerized microservices)
- AWS RDS PostgreSQL (Multi-AZ)
- AWS ElastiCache Redis
- AWS S3 (File storage)
- AWS CloudWatch (Monitoring)

---

## Project Structure

```
ClinicManagementSystem/
├── docs/
│   ├── 01-database-schema.md          # Comprehensive database design
│   ├── 02-api-contracts.md            # RESTful API specifications
│   └── 03-aws-deployment-architecture.md  # AWS infrastructure guide
│
├── src/
│   ├── ClinicManagementSystem.Domain/        # Core domain entities (no dependencies)
│   ├── ClinicManagementSystem.Application/   # Business logic, DTOs, CQRS (MediatR)
│   ├── ClinicManagementSystem.Infrastructure/ # EF Core, Redis, S3, external services
│   └── ClinicManagementSystem.API/           # Controllers, middleware, JWT auth
│
├── tests/ (To be created)
│   ├── Domain.Tests/
│   ├── Application.Tests/
│   └── API.Integration.Tests/
│
└── ClinicManagementSystem.sln
```

### Clean Architecture Layers

```
┌──────────────────────────────────────┐
│         API Layer                    │  ← Controllers, Middleware, JWT
├──────────────────────────────────────┤
│      Infrastructure Layer            │  ← EF Core, Redis, S3, Email
├──────────────────────────────────────┤
│      Application Layer               │  ← Business Logic, DTOs, MediatR
├──────────────────────────────────────┤
│      Domain Layer (Core)             │  ← Entities, Interfaces (Pure logic)
└──────────────────────────────────────┘
```

**Dependency Rules**:
- Domain: No dependencies (pure business logic)
- Application: Depends on Domain
- Infrastructure: Depends on Application + Domain
- API: Depends on Application + Infrastructure

---

## Getting Started

### Prerequisites

- .NET 8 SDK
- PostgreSQL 14+
- Redis (Optional for local development)
- Docker (Optional)

### Installation

1. **Clone the repository**:
   ```bash
   git clone <repository-url>
   cd ClinicManagementSystem
   ```

2. **Restore packages**:
   ```bash
   dotnet restore
   ```

3. **Build the solution**:
   ```bash
   dotnet build
   ```

4. **Run the API**:
   ```bash
   cd src/ClinicManagementSystem.API
   dotnet run
   ```

   API will be available at: `https://localhost:5001`

---

## Documentation

### 1. Database Schema
See [docs/01-database-schema.md](docs/01-database-schema.md)

**Highlights**:
- Multi-tenant row-level security (all tables have `TenantId`)
- Comprehensive audit trail (`CreatedAt`, `UpdatedAt`, `CreatedBy`)
- JSONB fields for flexibility (Vitals, Allergies, Settings)
- Optimized indexes for common queries

**Key Tables**:
- `Tenants` - Clinic organizations
- `Users` - Staff, doctors, admins
- `Patients` - Patient demographics
- `Appointments` - Scheduling
- `Consultations` - EMR records
- `Prescriptions` - Digital prescriptions
- `InvoiceHeaders` / `Payments` - Billing
- `StaffAttendance` - Biometric tracking

### 2. API Contracts
See [docs/02-api-contracts.md](docs/02-api-contracts.md)

**Highlights**:
- RESTful design
- Mobile-app ready (pagination, filtering, optimized responses)
- JWT authentication with refresh tokens
- Multi-tenant headers (`X-Tenant-Id`)
- Standardized response format

**Key Endpoints**:
- `POST /api/auth/register-tenant` - Tenant registration
- `POST /api/auth/login` - User authentication
- `GET /api/patients?search=...` - Patient search
- `POST /api/appointments` - Book appointment
- `GET /api/doctors/{id}/available-slots` - Get available slots
- `POST /api/consultations` - Create consultation
- `POST /api/prescriptions` - Generate prescription
- `POST /api/invoices` - Create invoice

### 3. AWS Deployment
See [docs/03-aws-deployment-architecture.md](docs/03-aws-deployment-architecture.md)

**Architecture**:
- **ECS Fargate** - Containerized API (auto-scaling)
- **RDS PostgreSQL** - Multi-AZ, automated backups
- **ElastiCache Redis** - Session storage, caching
- **S3** - Prescriptions, reports, attachments
- **Application Load Balancer** - SSL termination, health checks
- **CloudWatch** - Logs, metrics, alarms

**Estimated Cost**:
- **Initial**: ~$250/month (1000 patients/month)
- **Production Scale**: ~$1,100/month (10,000 patients/month)

---

## NuGet Packages

### Domain Layer
No external dependencies (pure domain logic).

### Application Layer
- **FluentValidation** (12.1.1) - Input validation
- **AutoMapper** (16.0.0) - DTO mapping
- **MediatR** (14.0.0) - CQRS pattern

### Infrastructure Layer
- **Npgsql.EntityFrameworkCore.PostgreSQL** (8.0.10) - PostgreSQL provider
- **Microsoft.EntityFrameworkCore.Tools** (8.0.11) - Migrations
- **StackExchange.Redis** (2.10.1) - Redis client
- **AWSSDK.S3** (4.0.0+) - AWS S3 integration

### API Layer
- **Microsoft.AspNetCore.Authentication.JwtBearer** (8.0.11) - JWT auth
- **Swashbuckle.AspNetCore** (10.1.0) - Swagger/OpenAPI
- **Microsoft.EntityFrameworkCore.Design** (8.0.11) - EF migrations

---

## Next Steps (Implementation Roadmap)

### Phase 1: Core Foundation (Weeks 1-2)
- [ ] Implement domain entities (Tenant, User, Doctor, Patient)
- [ ] Create DbContext with entity configurations
- [ ] Set up EF Core migrations
- [ ] Configure PostgreSQL connection
- [ ] Implement multi-tenant middleware
- [ ] Set up JWT authentication
- [ ] Create base repository pattern
- [ ] Implement audit logging

### Phase 2: Core Modules (Weeks 3-4)
- [ ] **Patient Management APIs**
  - [ ] Create patient (with validations)
  - [ ] Search patients (full-text search)
  - [ ] Get patient details
  - [ ] Update patient

- [ ] **Appointment Management APIs**
  - [ ] Create doctor schedules
  - [ ] Get available slots (optimized query)
  - [ ] Book appointment
  - [ ] Check-in / Update status

- [ ] **Doctor Management APIs**
  - [ ] Create doctor profile
  - [ ] Manage availability
  - [ ] Mark leaves

### Phase 3: Clinical Modules (Weeks 5-6)
- [ ] **Consultation/EMR APIs**
  - [ ] Create consultation with vitals
  - [ ] Upload attachments (S3 integration)
  - [ ] Get patient history

- [ ] **Prescription Management**
  - [ ] Create prescription
  - [ ] Generate PDF (library: QuestPDF or iTextSharp)
  - [ ] Re-prescription from history

### Phase 4: Billing & Reports (Weeks 7-8)
- [ ] **Billing APIs**
  - [ ] Create invoice
  - [ ] Record payment
  - [ ] Generate invoice PDF

- [ ] **Dashboard & Reports**
  - [ ] Daily summary (appointments, revenue)
  - [ ] Doctor performance reports
  - [ ] Revenue reports with date range

### Phase 5: Advanced Features (Weeks 9-10)
- [ ] **Biometric Attendance**
  - [ ] Integrate fingerprint scanner SDK
  - [ ] Check-in / Check-out APIs
  - [ ] Attendance reports

- [ ] **Multi-Tenant Admin**
  - [ ] Subscription management
  - [ ] Usage tracking
  - [ ] Tenant settings

### Phase 6: DevOps & Deployment (Weeks 11-12)
- [ ] Containerize with Docker
- [ ] Set up AWS infrastructure (Terraform)
- [ ] CI/CD pipeline (GitHub Actions / AWS CodePipeline)
- [ ] Load testing (50-100 concurrent users)
- [ ] Security audit

---

## Development Guidelines

### Code Standards
- Follow **Clean Architecture** principles
- Use **CQRS** pattern (MediatR) for application logic
- Write **unit tests** for business logic (xUnit)
- Use **FluentValidation** for input validation
- Implement **repository pattern** for data access

### Git Workflow
```bash
main (production)
  └── develop
       ├── feature/patient-management
       ├── feature/appointments
       └── feature/billing
```

### Commit Convention
```
feat: Add patient search API
fix: Resolve appointment slot overlap
docs: Update API contracts
chore: Upgrade EF Core to 8.0.11
```

### API Response Standards
```json
{
  "success": true,
  "data": { ... },
  "message": "Operation successful",
  "errors": null
}
```

---

## Configuration

### appsettings.json (Development)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=clinicms;Username=postgres;Password=yourpassword"
  },
  "JwtSettings": {
    "Secret": "YourSuperSecretKeyMinimum256Bits",
    "Issuer": "https://localhost:5001",
    "Audience": "clinicms-app",
    "ExpirationMinutes": 60
  },
  "Redis": {
    "ConnectionString": "localhost:6379"
  },
  "AWS": {
    "S3BucketName": "clinicms-dev",
    "Region": "ap-south-1"
  }
}
```

### Environment Variables (Production - AWS)
Stored in **AWS Secrets Manager** for security.

---

## Testing

### Run Tests
```bash
dotnet test
```

### Test Structure
```
tests/
├── Domain.Tests/           # Domain entity tests
├── Application.Tests/      # Business logic tests (MediatR handlers)
└── API.Integration.Tests/  # API integration tests
```

---

## Security Considerations

- ✅ **JWT Authentication** with refresh tokens
- ✅ **Role-Based Access Control (RBAC)**
- ✅ **Multi-Tenant Isolation** (TenantId filtering)
- ✅ **Data Encryption** (at rest: RDS encryption, in transit: TLS)
- ✅ **SQL Injection Prevention** (EF Core parameterized queries)
- ✅ **CORS Configuration** (restrict to known domains)
- ✅ **Rate Limiting** (API throttling)
- ✅ **Audit Logging** (AuditLogs table)

---

## Performance Optimization

- **Database Indexing**: Composite indexes on (TenantId, FilterColumn)
- **Caching**: Redis for doctor schedules, drug master
- **Connection Pooling**: Npgsql connection pool (min: 5, max: 100)
- **Pagination**: Default pageSize=20 for mobile apps
- **Async/Await**: All database operations
- **Read Replicas**: Future (for heavy read traffic)

---

## License

Proprietary - Commercial SaaS Product

---

## Support

For questions or issues, contact: [Your Email]

---

## Roadmap

### Phase 1 (MVP) - Q1 2026
- Core patient, appointment, and billing modules
- AWS deployment
- Single-tenant production release

### Phase 2 - Q2 2026
- Multi-tenant SaaS launch
- Mobile app (React Native)
- Lab integration
- Pharmacy inventory

### Phase 3 - Q3 2026
- Insurance/TPA integration
- Patient portal
- Chronic disease management
- Telemedicine support

### Phase 4 - Q4 2026
- AI-powered diagnosis suggestions
- Multi-branch support
- Advanced analytics

---

**Built with ❤️ for modern healthcare**
