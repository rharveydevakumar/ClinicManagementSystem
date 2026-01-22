# Database Initialization & Test Credentials

## 🗄️ Database Seeding via Migrations

The system uses **EF Core Migrations** to automatically seed all initial data when you create the database. All RBAC permissions, roles, and tenant information are inserted as part of the migration.

**To initialize the database with seed data:**

```bash
cd /Users/harveydevakumar/projects/ClinicManagementSystem

# Create and apply migrations
dotnet ef database update --project src/ClinicManagementSystem.Infrastructure
```

This will:
- ✅ Create all database tables
- ✅ Seed 50+ RBAC permissions
- ✅ Create system roles (SuperAdmin, Admin, Doctor, Nurse, Receptionist, Pharmacist)
- ✅ Create tenant-specific roles for the test hospital
- ✅ Create the test tenant "City Medical Center"
- ✅ Assign all permissions to roles

---

## 🏢 Seeded Test Data

### Tenant (Hospital)
- **Name**: City Medical Center
- **ID**: `10000000-0000-0000-0000-000000000001`
- **Email**: info@citymedical.com
- **Status**: Active
- **Tier**: Premium

---

## 👥 System Roles (Automatically Seeded)

### SuperAdmin Role
- **ID**: `00000000-0000-0000-0000-000000000001`
- **Access**: Global - can manage all tenants
- **Permissions**: ALL permissions

### Admin Role (System Template)
- **ID**: `00000000-0000-0000-0000-000000000002`
- **Access**: Per tenant
- **Permissions**: All except tenant management

### Doctor Role
- **ID**: `00000000-0000-0000-0000-000000000003`
- **Permissions**: Clinical operations (consultations, prescriptions, appointments)

### Nurse Role
- **ID**: `00000000-0000-0000-0000-000000000004`
- **Permissions**: Patient care support

### Receptionist Role
- **ID**: `00000000-0000-0000-0000-000000000005`
- **Permissions**: Front desk operations (appointments, billing)

### Pharmacist Role
- **ID**: `00000000-0000-0000-0000-000000000006`
- **Permissions**: Pharmacy operations

---

## 🔐 Creating Test Users

After database initialization, create users via the API using the `/auth/register` endpoint:

### Create SuperAdmin User
```bash
curl -X POST http://localhost:5025/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "superadmin@clinic.com",
    "password": "SuperAdmin@123",
    "firstName": "Super",
    "lastName": "Admin"
  }'
```

### Create Hospital Admin User
```bash
curl -X POST http://localhost:5025/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@citymedical.com",
    "password": "Admin@123",
    "firstName": "Hospital",
    "lastName": "Administrator",
    "tenantId": "10000000-0000-0000-0000-000000000001"
  }'
```

### Create Doctor User
```bash
curl -X POST http://localhost:5025/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "doctor@citymedical.com",
    "password": "Doctor@123",
    "firstName": "Dr. John",
    "lastName": "Smith",
    "tenantId": "10000000-0000-0000-0000-000000000001"
  }'
```

### Create Receptionist User
```bash
curl -X POST http://localhost:5025/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "receptionist@citymedical.com",
    "password": "Receptionist@123",
    "firstName": "Emma",
    "lastName": "Williams",
    "tenantId": "10000000-0000-0000-0000-000000000001"
  }'
```

---

## 🧪 Testing the System

### 1. Login as SuperAdmin
```bash
curl -X POST http://localhost:5025/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "superadmin@clinic.com",
    "password": "SuperAdmin@123"
  }'
```

### 2. Login as Hospital Admin
```bash
curl -X POST http://localhost:5025/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@citymedical.com",
    "password": "Admin@123"
  }'
```

### 3. Login as Doctor
```bash
curl -X POST http://localhost:5025/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "doctor@citymedical.com",
    "password": "Doctor@123"
  }'
```

---

## 📊 Seeded RBAC Permissions (50+)

All permissions are automatically seeded into the database:

### Tenant Management (SuperAdmin only)
- `tenants.view`, `tenants.create`, `tenants.update`, `tenants.delete`, `tenants.manage_subscription`

### Role Management
- `roles.view`, `roles.create`, `roles.update`, `roles.delete`

### User Management
- `users.view`, `users.create`, `users.update`, `users.delete`, `users.assign_role`

### Patient Management
- `patients.view`, `patients.view_details`, `patients.create`, `patients.update`, `patients.delete`

### Appointment Management
- `appointments.view`, `appointments.create`, `appointments.update`, `appointments.cancel`, `appointments.checkin`

### Consultation/EMR
- `consultations.view`, `consultations.create`, `consultations.update`, `consultations.view_all`

### Prescription Management
- `prescriptions.view`, `prescriptions.create`, `prescriptions.update`, `prescriptions.dispense`

### Billing & Payments
- `billing.view`, `billing.create`, `billing.update`, `billing.delete`
- `payments.receive`, `payments.refund`

### Reports & Analytics
- `reports.view_dashboard`, `reports.financial`, `reports.clinical`, `reports.export`

### Doctor Management
- `doctors.view`, `doctors.create`, `doctors.update`, `doctors.manage_schedule`

### Staff Attendance
- `attendance.view`, `attendance.mark`, `attendance.manage`

### Settings
- `settings.view`, `settings.update`

### Audit Logs
- `audit.view`

---

## 🔄 Multi-Tenant Architecture

### Data Isolation
- **SuperAdmin**: `TenantId = NULL` → Can access all tenants
- **Tenant Users**: `TenantId = 10000000-0000-0000-0000-000000000001` → Can only access their tenant's data

### Role Hierarchy
1. **System Roles** (TenantId = NULL): Template roles available globally
2. **Tenant-Specific Roles** (TenantId set): Instances created per tenant from system roles

---

## ✅ Quick Start

```bash
# 1. Start PostgreSQL (if not running)
# Verify: psql -U harveydevakumar -d clinicms -c "SELECT NOW();"

# 2. Apply database migrations (seeds initial data)
cd /Users/harveydevakumar/projects/ClinicManagementSystem
dotnet ef database update --project src/ClinicManagementSystem.Infrastructure

# 3. Start the API
dotnet run --project src/ClinicManagementSystem.API
# API runs on: http://localhost:5025

# 4. In another terminal, start the React UI
cd src/ClinicManagementSystem.UI
npm run dev
# UI runs on: http://localhost:5173

# 5. Access the system
# - UI: http://localhost:5173
# - API Docs: http://localhost:5025/swagger
```

---

## 🔍 Verify Seeded Data

```bash
# Check if tenant was created
psql -U harveydevakumar -d clinicms -c "SELECT * FROM \"Tenants\";"

# Check roles count (should have 6 system + 5 tenant-specific = 11 total)
psql -U harveydevakumar -d clinicms -c "SELECT COUNT(*), \"TenantId\" FROM \"Roles\" GROUP BY \"TenantId\";"

# Check permissions count (should be 50+)
psql -U harveydevakumar -d clinicms -c "SELECT COUNT(*) FROM \"Permissions\";"

# Check role-permission assignments (SuperAdmin should have all)
psql -U harveydevakumar -d clinicms -c "SELECT COUNT(*) FROM \"RolePermissions\" WHERE \"RoleId\" = '00000000-0000-0000-0000-000000000001';"
```

---

## 📝 Notes

- All RBAC data is stored in the **database migrations**, so it's version-controlled and reproducible
- Roles and permissions are seeded **only once** when the migration runs
- To add more tenants: Use the `/api/tenants` endpoint (SuperAdmin only)
- To add more users: Use the `/api/auth/register` endpoint
- User roles must be assigned separately via the role assignment API

---

**Database is now ready for application initialization!**
