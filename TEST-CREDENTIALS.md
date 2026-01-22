# Clinic Management System - Test User Credentials

## SuperAdmin User (System Administrator)
- **Email:** superadmin@clinicms.local
- **Password:** SuperAdmin@2026!Secure
- **Role:** SuperAdmin (Full system access)
- **Permissions:** All 50+ permissions across all modules
- **Tenant:** System-wide (NULL tenant)
- **Capabilities:**
  - Create new clinics/hospitals (tenants)
  - Manage tenant admins
  - View all system data
  - Configure RBAC
  - Manage subscriptions
  - Access all reports

## Hospital Admin User (City Medical Center)
- **Email:** admin@citymedical.local
- **Password:** AdminCity@2026!Secure
- **Role:** Admin (Hospital-level)
- **Permissions:** All hospital admin permissions
- **Tenant:** City Medical Center (10000000-0000-0000-0000-000000000001)
- **Capabilities:**
  - Manage hospital users (doctors, nurses, staff)
  - Configure hospital settings
  - View hospital-specific data
  - Manage hospital staff schedules
  - Access hospital analytics

## Doctor User (City Medical Center)
- **Email:** doctor@citymedical.local
- **Password:** DoctorCity@2026!Secure
- **Role:** Doctor (Clinical role)
- **Permissions:** Clinical operation permissions
- **Tenant:** City Medical Center
- **Capabilities:**
  - View assigned patients
  - Create consultations
  - Write prescriptions
  - View appointments
  - Create referrals

## Receptionist User (City Medical Center)
- **Email:** receptionist@citymedical.local
- **Password:** ReceptionCity@2026!Secure
- **Role:** Receptionist (Front-desk role)
- **Permissions:** Patient registration and appointment scheduling
- **Tenant:** City Medical Center
- **Capabilities:**
  - Register new patients
  - Manage appointments
  - Collect basic information
  - Schedule consultations
  - View patient list

---

## How to Use These Credentials

### 1. Via Web UI (Recommended)
```
1. Open http://localhost:5173 in your browser
2. Click "Login"
3. Enter email and password
4. Click "Sign In"
```

### 2. Via API (cURL)
```bash
curl -X POST http://localhost:5025/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "superadmin@clinicms.local",
    "password": "SuperAdmin@2026!Secure"
  }'
```

### 3. Via Postman
```
Method: POST
URL: http://localhost:5025/api/auth/login
Body (raw JSON):
{
  "email": "superadmin@clinicms.local",
  "password": "SuperAdmin@2026!Secure"
}
```

---

## Creating Additional Users

Use the `/api/auth/register` endpoint to create more users:

```bash
curl -X POST http://localhost:5025/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "newuser@example.com",
    "password": "Password@2026!Secure",
    "confirmPassword": "Password@2026!Secure",
    "firstName": "John",
    "lastName": "Doe",
    "phone": "+1-555-1234",
    "clinicName": "Your Clinic Name",
    "subscriptionPlan": "Professional"
  }'
```

---

## Quick Start Commands

### Start Everything with One Command
```bash
cd /Users/harveydevakumar/projects/ClinicManagementSystem
./start-all.sh Development
```

### Create Test Users (API must be running)
```bash
./create-users.sh Development
```

### Access Points
- **UI:** http://localhost:5173
- **API:** http://localhost:5025/api
- **Swagger Docs:** http://localhost:5025/swagger

---

## Role Hierarchy

### System Roles (TenantId = NULL)
1. **SuperAdmin** - Full system access
2. **Admin** - System administration
3. **Doctor** - System-level doctor role
4. **Nurse** - System-level nurse role
5. **Receptionist** - System-level reception role
6. **Pharmacist** - System-level pharmacist role

### Tenant-Specific Roles (TenantId = City Medical Center)
1. **Admin** - Hospital admin
2. **Doctor** - Hospital doctor
3. **Nurse** - Hospital nurse
4. **Receptionist** - Hospital receptionist
5. **Pharmacist** - Hospital pharmacist

---

## Security Notes

- ⚠️ **Development Only:** These credentials are for development/testing
- 🔐 **Change passwords** before deploying to production
- 🔑 **Tokens expire** after 60 minutes (configurable in `.env.config`)
- 🚫 **Never commit** real passwords to git
- 🛡️ **Use HTTPS** in production

---

## Environment-Specific Credentials

All credentials are the same across environments. However, you can modify them per environment by updating the `.env.config` file or by running:

```bash
./create-users.sh Staging http://api-staging.clinicms.example.com/api
./create-users.sh Production http://api.clinicms.example.com/api
```

---

## Troubleshooting

### "API not responding"
```bash
# Check if API is running
ps aux | grep dotnet

# View API logs
tail -f /tmp/clinicms-api.log
```

### "User already exists"
The user might already be created. Try logging in with those credentials instead.

### "Invalid credentials"
Check that you're using the exact email and password from above (case-sensitive).

### "Permission denied"
Ensure the user has the correct role for the action they're trying to perform.

---

Last Updated: 2026-01-14
