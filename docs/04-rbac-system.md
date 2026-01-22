# Role-Based Access Control (RBAC) System

## Overview

The Clinic Management System implements a **multi-tenant, permission-based RBAC system** designed for SaaS security and flexibility.

## Architecture

### 1. **SuperAdmin Role** (Global)
- **TenantId**: `NULL` (can access ALL tenants)
- **IsSuperAdmin**: `true`
- **Permissions**: ALL permissions in the system
- **Use Cases**:
  - Manage all tenant accounts
  - Create/suspend tenants
  - Manage global settings
  - View all system analytics
  - Technical support and troubleshooting

### 2. **Tenant Roles** (Per-Clinic)
Each tenant gets their own isolated set of roles:

#### System Roles (Pre-defined, Cannot Delete)
| Role | Description | Key Permissions |
|------|-------------|-----------------|
| **Admin** | Clinic administrator | Full access to their tenant (except tenant management) |
| **Doctor** | Medical practitioners | Clinical operations, consultations, prescriptions |
| **Nurse** | Nursing staff | Patient care, vitals, assist doctors |
| **Receptionist** | Front desk | Patient registration, appointments, billing |
| **Pharmacist** | Pharmacy staff | Medicine dispensing, prescription management |
| **Lab Technician** | Lab operations | Test management, results |

#### Custom Roles (Tenant Admin Can Create)
- Admins can create unlimited custom roles
- Assign granular permissions based on clinic needs
- Examples: "Senior Nurse", "Billing Manager", "Clinical Coordinator"

## Permission Model

### Permissions Structure
```csharp
public class Permission
{
    string Module;          // "Patients", "Appointments", etc.
    string PermissionKey;   // "patients.create", "appointments.view"
    string Category;        // "Create", "Read", "Update", "Delete", "Manage"
    string DisplayName;     // User-friendly name for UI
}
```

### Permission Modules (60+ Permissions)

#### 1. Tenant Management (SuperAdmin Only)
- `tenants.view` - View all tenants
- `tenants.create` - Create new tenants
- `tenants.update` - Update tenant info
- `tenants.delete` - Delete tenants
- `tenants.manage_subscription` - Manage subscriptions

#### 2. Role Management (Admin)
- `roles.view` - View roles
- `roles.create` - Create custom roles
- `roles.update` - Update role permissions
- `roles.delete` - Delete custom roles

#### 3. User Management
- `users.view` - View users
- `users.create` - Create users
- `users.update` - Update users
- `users.delete` - Delete users
- `users.assign_role` - Assign roles to users

#### 4. Patient Management
- `patients.view` - View patient list
- `patients.view_details` - View full patient details
- `patients.create` - Register new patients
- `patients.update` - Update patient info
- `patients.delete` - Delete patient records

#### 5. Appointment Management
- `appointments.view` - View appointments
- `appointments.create` - Book appointments
- `appointments.update` - Modify appointments
- `appointments.cancel` - Cancel appointments
- `appointments.checkin` - Check-in patients

#### 6. Consultation/EMR
- `consultations.view` - View consultations
- `consultations.create` - Create consultation records
- `consultations.update` - Update consultations
- `consultations.view_all` - View all (not just own)

#### 7. Prescriptions
- `prescriptions.view` - View prescriptions
- `prescriptions.create` - Create prescriptions
- `prescriptions.update` - Update prescriptions
- `prescriptions.dispense` - Dispense medicines

#### 8. Billing & Payments
- `billing.view` - View invoices
- `billing.create` - Create invoices
- `billing.update` - Update invoices
- `billing.delete` - Delete invoices
- `payments.receive` - Record payments
- `payments.refund` - Process refunds

#### 9. Reports & Analytics
- `reports.view_dashboard` - View dashboard
- `reports.financial` - Financial reports
- `reports.clinical` - Clinical reports
- `reports.export` - Export to PDF/Excel

#### 10. Doctor Management
- `doctors.view` - View doctors
- `doctors.create` - Add doctors
- `doctors.update` - Update doctor info
- `doctors.manage_schedule` - Manage schedules

#### 11. Staff Attendance
- `attendance.view` - View attendance
- `attendance.mark` - Mark attendance
- `attendance.manage` - Manage attendance records

#### 12. Settings
- `settings.view` - View settings
- `settings.update` - Update settings

#### 13. Audit Logs
- `audit.view` - View audit logs

## Database Schema

### Tables
```sql
-- Roles table
CREATE TABLE Roles (
    RoleId UUID PRIMARY KEY,
    TenantId UUID NULL,  -- NULL for SuperAdmin
    RoleName VARCHAR(100) NOT NULL,
    Description VARCHAR(500),
    IsSuperAdmin BOOLEAN DEFAULT FALSE,
    IsSystemRole BOOLEAN DEFAULT FALSE,
    IsActive BOOLEAN DEFAULT TRUE,
    UNIQUE(TenantId, RoleName)
);

-- Permissions table
CREATE TABLE Permissions (
    PermissionId UUID PRIMARY KEY,
    Module VARCHAR(100) NOT NULL,
    PermissionKey VARCHAR(200) NOT NULL UNIQUE,
    DisplayName VARCHAR(200) NOT NULL,
    Description VARCHAR(500),
    Category VARCHAR(50) NOT NULL,
    IsActive BOOLEAN DEFAULT TRUE
);

-- Role-Permission mapping
CREATE TABLE RolePermissions (
    RoleId UUID FOREIGN KEY REFERENCES Roles(RoleId),
    PermissionId UUID FOREIGN KEY REFERENCES Permissions(PermissionId),
    AssignedAt TIMESTAMP DEFAULT NOW(),
    PRIMARY KEY (RoleId, PermissionId)
);

-- Users table (updated)
CREATE TABLE Users (
    UserId UUID PRIMARY KEY,
    TenantId UUID NOT NULL,
    RoleId UUID NOT NULL FOREIGN KEY REFERENCES Roles(RoleId),
    Email VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(500) NOT NULL,
    -- ... other fields
);
```

## Security Features

### Multi-Tenant Isolation
1. **Row-Level Security**: SuperAdmin roles have `TenantId = NULL`
2. **Tenant-Scoped Roles**: All other roles have `TenantId` set
3. **Automatic Filtering**: Middleware ensures users only access their tenant data

### Permission Checks
```csharp
// In API controllers
[Authorize(Policy = "RequirePermission:patients.create")]
public async Task<IActionResult> CreatePatient(...)

// In business logic
if (!await _authService.HasPermissionAsync("billing.delete"))
    throw new UnauthorizedException();
```

### Role Hierarchy
```
SuperAdmin (Global)
  ├─ Tenant A
  │   ├─ Admin
  │   ├─ Doctor
  │   ├─ Nurse
  │   └─ Custom Roles (created by Admin)
  │
  └─ Tenant B
      ├─ Admin
      ├─ Doctor
      └─ Custom Roles
```

## Workflows

### 1. New Tenant Registration
```
1. User registers (POST /api/auth/register)
2. System creates Tenant record
3. System creates tenant-specific roles (Admin, Doctor, Nurse, etc.)
4. System copies permissions from template roles
5. First user gets "Admin" role for that tenant
6. Admin can now create custom roles and assign permissions
```

### 2. Creating Custom Roles (Tenant Admin)
```
1. Admin navigates to "Roles Management"
2. Clicks "Create Role"
3. Enters role name: "Senior Nurse"
4. Selects permissions:
   ✓ patients.view
   ✓ patients.view_details
   ✓ patients.update
   ✓ consultations.view
   ✓ prescriptions.view
5. Saves role
6. Can now assign "Senior Nurse" role to users
```

### 3. SuperAdmin Managing Tenants
```
1. SuperAdmin logs in
2. Views all tenants across system
3. Can suspend/activate tenant accounts
4. Can view tenant usage statistics
5. Can modify tenant subscriptions
6. Cannot access tenant's clinical data (HIPAA compliance)
```

## Pre-defined Role IDs (for seeding)

```csharp
public static class SystemRoles
{
    public static readonly Guid SuperAdmin     = "00000000-0000-0000-0000-000000000001";
    public static readonly Guid TenantAdmin    = "00000000-0000-0000-0000-000000000002";
    public static readonly Guid Doctor         = "00000000-0000-0000-0000-000000000003";
    public static readonly Guid Nurse          = "00000000-0000-0000-0000-000000000004";
    public static readonly Guid Receptionist   = "00000000-0000-0000-0000-000000000005";
    public static readonly Guid Pharmacist     = "00000000-0000-0000-0000-000000000006";
    public static readonly Guid LabTechnician  = "00000000-0000-0000-0000-000000000007";
}
```

## Implementation Notes

### Data Seeding
- Permissions are seeded once during initial migration
- Template roles are created with `TenantId = NULL`
- Actual tenant roles are created when tenant registers
- RolePermission mappings are copied from templates

### Future Enhancements
1. **Permission Groups** - Bundle related permissions
2. **Time-based Access** - Permissions valid only during certain hours
3. **Data-level Permissions** - Row-level access control
4. **Delegation** - Temporary permission grants
5. **Approval Workflows** - Require approval for sensitive actions
