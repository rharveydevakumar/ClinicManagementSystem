# Getting Started Guide - Clinic Management System

## What We've Built So Far

### ✅ Completed Tasks

1. **Database Schema Design**
   - Comprehensive multi-tenant PostgreSQL schema
   - 15+ tables covering all core modules
   - Optimized indexes and relationships
   - JSONB fields for flexibility
   - See: [docs/01-database-schema.md](docs/01-database-schema.md)

2. **API Contract Specifications**
   - 50+ RESTful endpoints documented
   - Mobile-app ready design
   - JWT authentication flow
   - Multi-tenant architecture
   - See: [docs/02-api-contracts.md](docs/02-api-contracts.md)

3. **AWS Deployment Architecture**
   - Production-ready infrastructure design
   - ECS Fargate + RDS + Redis + S3
   - Cost estimation and scaling plan
   - Security best practices
   - See: [docs/03-aws-deployment-architecture.md](docs/03-aws-deployment-architecture.md)

4. **.NET 8 Project Structure (Clean Architecture)**
   - 4 projects following Clean Architecture
   - All NuGet packages installed
   - Project builds successfully
   - Ready for implementation

---

## Project Status

```
Progress: Foundation Complete (20% of MVP)

✅ Architecture & Design
✅ Project Setup
⏳ Domain Implementation (Next)
⏳ Infrastructure Setup
⏳ API Development
⏳ Testing
⏳ Deployment
```

---

## Current Project Structure

```
ClinicManagementSystem/
│
├── docs/                                    ✅ Complete
│   ├── 01-database-schema.md
│   ├── 02-api-contracts.md
│   └── 03-aws-deployment-architecture.md
│
├── src/
│   ├── ClinicManagementSystem.Domain/       ⏳ Ready for entities
│   ├── ClinicManagementSystem.Application/  ⏳ Ready for DTOs, MediatR
│   ├── ClinicManagementSystem.Infrastructure/ ⏳ Ready for EF Core, Redis
│   └── ClinicManagementSystem.API/          ⏳ Ready for controllers
│
├── README.md                                ✅ Complete
├── GETTING-STARTED.md (this file)           ✅ Complete
├── .gitignore                               ✅ Complete
└── ClinicManagementSystem.sln               ✅ Complete
```

---

## Immediate Next Steps (Week 1)

### 1. Implement Domain Entities (Day 1-2)

Create the core entities in `ClinicManagementSystem.Domain`:

```csharp
// Domain/Entities/Tenant.cs
public class Tenant
{
    public Guid TenantId { get; set; }
    public string TenantCode { get; set; }
    public string ClinicName { get; set; }
    // ... (refer to database schema doc)
}

// Domain/Entities/User.cs
public class User
{
    public Guid UserId { get; set; }
    public Guid TenantId { get; set; }
    public string Email { get; set; }
    // ...
}

// Domain/Entities/Patient.cs
// Domain/Entities/Doctor.cs
// Domain/Entities/Appointment.cs
// etc.
```

**Files to create**:
- `Domain/Entities/Tenant.cs`
- `Domain/Entities/User.cs`
- `Domain/Entities/RefreshToken.cs`
- `Domain/Entities/Doctor.cs`
- `Domain/Entities/DoctorSchedule.cs`
- `Domain/Entities/Patient.cs`
- `Domain/Entities/Appointment.cs`
- `Domain/Entities/Consultation.cs`
- `Domain/Entities/Prescription.cs`
- `Domain/Entities/InvoiceHeader.cs`
- `Domain/Entities/Payment.cs`
- `Domain/Entities/StaffAttendance.cs`
- `Domain/Common/BaseEntity.cs` (for common properties)

### 2. Set Up Entity Framework Core (Day 3)

**Create DbContext**:
```csharp
// Infrastructure/Persistence/ApplicationDbContext.cs
public class ApplicationDbContext : DbContext
{
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Patient> Patients { get; set; }
    // ...

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply entity configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
```

**Entity Configurations**:
```csharp
// Infrastructure/Persistence/Configurations/TenantConfiguration.cs
public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.HasKey(t => t.TenantId);
        builder.Property(t => t.TenantCode).HasMaxLength(50).IsRequired();
        builder.HasIndex(t => t.TenantCode).IsUnique();
        // ...
    }
}
```

**Create Initial Migration**:
```bash
cd src/ClinicManagementSystem.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../ClinicManagementSystem.API
```

### 3. Configure Services in API (Day 4)

**Update appsettings.json**:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=clinicms;Username=postgres;Password=yourpassword"
  },
  "JwtSettings": {
    "Secret": "YourSuperSecretKeyHereMustBeAtLeast256BitsLong!",
    "Issuer": "https://localhost:5001",
    "Audience": "clinicms-app",
    "ExpirationMinutes": 60
  }
}
```

**Configure Program.cs**:
```csharp
// API/Program.cs
var builder = WebApplication.CreateBuilder(args);

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtSettings = builder.Configuration.GetSection("JwtSettings");
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Secret"]))
        };
    });

// Add MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Application.AssemblyReference).Assembly));

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(Application.AssemblyReference).Assembly);

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

### 4. Create First API Endpoint (Day 5)

**Health Check Endpoint**:
```csharp
// API/Controllers/HealthController.cs
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public HealthController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var canConnect = await _context.Database.CanConnectAsync();

        return Ok(new
        {
            status = "Healthy",
            version = "1.0.0",
            timestamp = DateTime.UtcNow,
            database = canConnect ? "Connected" : "Disconnected"
        });
    }
}
```

**Test it**:
```bash
cd src/ClinicManagementSystem.API
dotnet run

# In another terminal:
curl https://localhost:5001/api/health
```

---

## Development Workflow

### Daily Workflow
1. Start PostgreSQL (if using local DB)
2. Pull latest code: `git pull`
3. Restore packages: `dotnet restore`
4. Build: `dotnet build`
5. Run migrations (if new): `dotnet ef database update --project Infrastructure --startup-project API`
6. Run API: `cd src/ClinicManagementSystem.API && dotnet run`
7. Test APIs: Use Swagger UI at `https://localhost:5001/swagger`

### Git Workflow
```bash
# Create feature branch
git checkout -b feature/patient-management

# Make changes, commit frequently
git add .
git commit -m "feat: Add patient entity and repository"

# Push to remote
git push origin feature/patient-management

# Create pull request for review
```

---

## Setting Up Local Development Environment

### 1. Install PostgreSQL

**macOS** (using Homebrew):
```bash
brew install postgresql@16
brew services start postgresql@16
createdb clinicms
```

**Windows**:
Download from: https://www.postgresql.org/download/windows/

**Create Database**:
```sql
CREATE DATABASE clinicms;
CREATE USER clinicms_user WITH PASSWORD 'your_password';
GRANT ALL PRIVILEGES ON DATABASE clinicms TO clinicms_user;
```

### 2. Install Redis (Optional for now)

**macOS**:
```bash
brew install redis
brew services start redis
```

**Windows**:
Use Docker: `docker run -d -p 6379:6379 redis`

### 3. Set Up IDE

**Visual Studio Code**:
- Install C# Dev Kit extension
- Install REST Client extension (for testing APIs)

**Visual Studio 2022**:
- Open `ClinicManagementSystem.sln`
- Set `ClinicManagementSystem.API` as startup project

**JetBrains Rider**:
- Open solution
- Configure run configuration for API project

---

## Useful Commands

### .NET CLI
```bash
# Build solution
dotnet build

# Run API
dotnet run --project src/ClinicManagementSystem.API

# Run tests (when created)
dotnet test

# Add migration
dotnet ef migrations add MigrationName --project src/ClinicManagementSystem.Infrastructure --startup-project src/ClinicManagementSystem.API

# Update database
dotnet ef database update --project src/ClinicManagementSystem.Infrastructure --startup-project src/ClinicManagementSystem.API

# Add package
dotnet add src/ClinicManagementSystem.API package PackageName
```

### Docker (Future)
```bash
# Build image
docker build -t clinicms-api .

# Run container
docker run -p 8080:8080 clinicms-api

# Docker Compose (for local dev with Postgres + Redis)
docker-compose up
```

---

## Testing APIs

### Using Swagger UI
1. Run the API: `dotnet run`
2. Open browser: `https://localhost:5001/swagger`
3. Test endpoints directly from the UI

### Using cURL
```bash
# Health check
curl https://localhost:5001/api/health

# Login (after implementing auth)
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"password","tenantCode":"clinic-001"}'

# Get patients (with JWT token)
curl https://localhost:5001/api/patients \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "X-Tenant-Id: TENANT_UUID"
```

### Using Postman
Import the API contracts from `docs/02-api-contracts.md` into Postman and create a collection.

---

## Common Issues & Solutions

### Issue: Cannot connect to PostgreSQL
**Solution**:
- Check if PostgreSQL is running: `brew services list` (macOS) or check Services (Windows)
- Verify connection string in `appsettings.json`
- Test connection: `psql -h localhost -U postgres -d clinicms`

### Issue: Migration fails
**Solution**:
- Ensure Entity Framework tools are installed: `dotnet tool install --global dotnet-ef`
- Check DbContext is correctly configured
- Verify connection string

### Issue: JWT authentication not working
**Solution**:
- Ensure JWT secret is at least 256 bits (32 characters)
- Check token expiration
- Verify Authorization header format: `Bearer {token}`

---

## Resources

- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [MediatR](https://github.com/jbogard/MediatR)
- [AutoMapper](https://docs.automapper.org/)
- [FluentValidation](https://docs.fluentvalidation.net/)

---

## Questions?

If you're stuck or have questions about:
- Architecture decisions → Check [README.md](README.md)
- Database structure → Check [docs/01-database-schema.md](docs/01-database-schema.md)
- API design → Check [docs/02-api-contracts.md](docs/02-api-contracts.md)
- Deployment → Check [docs/03-aws-deployment-architecture.md](docs/03-aws-deployment-architecture.md)

---

**Next Meeting Agenda**:
1. Review domain entities implementation
2. Discuss multi-tenant middleware approach
3. Plan authentication flow
4. Set up CI/CD pipeline

**Let's build something amazing! 🚀**
