# Clinic Management System - UI & Backend Integration Guide

## Overview
The Clinic Management System consists of:
- **Backend**: .NET 8 REST API running on `http://localhost:5025`
- **Frontend**: React application running on `http://localhost:5173` (Vite) or `http://localhost:3000`

Both are configured with CORS to communicate seamlessly.

---

## Backend Setup

### 1. Prerequisites
- **.NET 8 SDK** installed
- **PostgreSQL** database running
- **Connection String**: `Host=localhost;Database=clinicms;Username=harveydevakumar;Port=5432`

### 2. Database Configuration
Update the connection string in `src/ClinicManagementSystem.API/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=clinicms;Username=your_username;Port=5432"
}
```

### 3. Run Backend Migrations
```bash
cd src/ClinicManagementSystem.API
dotnet ef database update
```

### 4. Start Backend Server
```bash
dotnet run
```
Backend will be available at: `http://localhost:5025`

**Available Endpoints:**
- Swagger UI: `http://localhost:5025/swagger`
- Health: `GET http://localhost:5025/health`

---

## Frontend Setup

### 1. Prerequisites
- **Node.js** 18+ installed
- **npm** or **yarn** package manager

### 2. Install Dependencies
```bash
cd /Users/harveydevakumar/projects/ClinicManagementSystem-UI
npm install
# or
yarn install
```

### 3. Environment Configuration
The `.env.local` file is already configured with:
```
VITE_API_URL=http://localhost:5025/api
```

If you need to change the API URL, edit `.env.local`:
```env
VITE_API_URL=http://localhost:5025/api
VITE_APP_NAME=Clinic Management System
VITE_APP_VERSION=1.0.0
VITE_ENABLE_NOTIFICATIONS=true
VITE_ENABLE_ANALYTICS=false
```

### 4. Start React Development Server
```bash
npm run dev
# or
yarn dev
```
Frontend will be available at: `http://localhost:5173`

---

## API Client Integration

The React app uses an Axios-based API client (`src/api/client.ts`) that:

### Features
✅ Automatic JWT token injection in headers
✅ Automatic token refresh on 401 responses
✅ CORS-enabled communication
✅ Error handling with automatic logout on auth failure

### Usage Example
```typescript
import { apiClient } from '@/api/client';

// Login
const loginResponse = await apiClient.login('user@example.com', 'password');

// Create Appointment
const appointmentResponse = await apiClient.createAppointment({
  patientId: 'patient-guid',
  doctorId: 'doctor-guid',
  appointmentDate: '2025-01-20',
  slotStartTime: '09:00',
  slotEndTime: '09:30',
  appointmentType: 'Regular',
  visitType: 'FirstVisit'
});

// Get Today's Appointments
const todayAppointments = await apiClient.getTodayAppointments(doctorId);
```

---

## Testing Workflow

### 1. Test Authentication
```bash
# Backend API Test
curl -X POST http://localhost:5025/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "doctor@clinic.com",
    "password": "Password@123"
  }'
```

### 2. Test From React UI
1. Open `http://localhost:5173` in browser
2. Navigate to Login page
3. Enter credentials
4. Verify JWT token is stored in cookies
5. Navigate to different features:
   - **Appointments**: Create, view, update status, cancel
   - **Consultations**: Create consultation records
   - **Prescriptions**: Create and search prescriptions
   - **Billing**: Create invoices and record payments
   - **Attendance**: Mark check-in/check-out

### 3. Test API Directly (Postman/Thunder Client)
Base URL: `http://localhost:5025/api`

#### Headers Required
```
Authorization: Bearer <JWT_TOKEN>
Content-Type: application/json
```

#### Sample Requests

**Create Appointment:**
```
POST /appointments
Body: {
  "patientId": "00000000-0000-0000-0000-000000000000",
  "doctorId": "00000000-0000-0000-0000-000000000000",
  "appointmentDate": "2025-01-20",
  "slotStartTime": "09:00",
  "slotEndTime": "09:30",
  "appointmentType": "Regular",
  "visitType": "FirstVisit",
  "chiefComplaint": "Headache"
}
```

**Get Today's Appointments:**
```
GET /appointments/today?doctorId=00000000-0000-0000-0000-000000000000
```

**Create Consultation:**
```
POST /consultations
Body: {
  "appointmentId": "00000000-0000-0000-0000-000000000000",
  "patientId": "00000000-0000-0000-0000-000000000000",
  "doctorId": "00000000-0000-0000-0000-000000000000",
  "chiefComplaint": "Fever",
  "finalDiagnosis": "Common Cold",
  "treatmentPlan": "Rest and hydration"
}
```

**Create Prescription:**
```
POST /prescriptions
Body: {
  "consultationId": "00000000-0000-0000-0000-000000000000",
  "patientId": "00000000-0000-0000-0000-000000000000",
  "doctorId": "00000000-0000-0000-0000-000000000000",
  "medicines": [
    {
      "drugName": "Paracetamol",
      "strength": "500mg",
      "dosage": "1-1-1",
      "duration": "5 days",
      "frequency": "Thrice Daily",
      "instructions": "After meals"
    }
  ],
  "generalInstructions": "Take rest"
}
```

---

## CORS Configuration

The backend is configured in `Program.cs` to allow:
- `http://localhost:3000` (React default)
- `http://localhost:5173` (Vite dev server)

To add more origins, update `appsettings.json`:
```json
"Cors": {
  "AllowedOrigins": [
    "http://localhost:3000",
    "http://localhost:5173",
    "https://yourdomain.com"
  ]
}
```

---

## Troubleshooting

### Issue: CORS Error in Console
**Solution**: 
- Ensure backend is running on `http://localhost:5025`
- Check `.env.local` has correct `VITE_API_URL`
- Verify backend CORS policy includes your frontend URL

### Issue: 401 Unauthorized
**Solution**:
- Login first to get JWT token
- Token is automatically stored in cookies
- Token is auto-injected in API client
- If persists, clear cookies and login again

### Issue: Database Connection Failed
**Solution**:
- Verify PostgreSQL is running
- Check connection string in `appsettings.json`
- Run migrations: `dotnet ef database update`

### Issue: Port Already in Use
**Solution**:
```bash
# Kill process on port 5025 (backend)
lsof -ti:5025 | xargs kill -9

# Kill process on port 5173 (frontend)
lsof -ti:5173 | xargs kill -9
```

---

## Development Commands

### Backend
```bash
# Build
dotnet build

# Run
dotnet run

# Run migrations
dotnet ef database update

# View Swagger docs
# Navigate to http://localhost:5025/swagger
```

### Frontend
```bash
# Install dependencies
npm install

# Start dev server
npm run dev

# Build for production
npm run build

# Preview production build
npm run preview

# Lint code
npm run lint
```

---

## Project Structure

### Backend
```
src/
├── ClinicManagementSystem.API/          # REST API Layer
│   ├── Controllers/                     # 10 API Controllers
│   ├── Program.cs                       # CORS & Services Setup
│   └── appsettings.json                 # Configuration
├── ClinicManagementSystem.Application/  # CQRS Layer (50+ Handlers)
├── ClinicManagementSystem.Domain/       # Domain Models (17 Entities)
└── ClinicManagementSystem.Infrastructure/ # EF Core & Database
```

### Frontend
```
ClinicManagementSystem-UI/
├── src/
│   ├── api/
│   │   └── client.ts                    # API Client (Axios)
│   ├── components/                      # React Components
│   ├── pages/                           # Page Components
│   ├── store/                           # Zustand State Management
│   ├── types/                           # TypeScript Types
│   ├── App.tsx                          # Root Component
│   └── main.tsx                         # App Entry
├── .env.local                           # Environment Config
├── vite.config.ts                       # Vite Configuration
└── package.json                         # Dependencies
```

---

## API Endpoints Summary

### Authentication
- `POST /auth/register` - Register new user
- `POST /auth/login` - Login user
- `POST /auth/refresh-token` - Refresh JWT token

### Appointments
- `POST /appointments` - Create appointment
- `GET /appointments/{id}` - Get appointment
- `GET /appointments/today` - Get today's appointments
- `PUT /appointments/{id}/status` - Update status
- `DELETE /appointments/{id}` - Cancel appointment

### Consultations
- `POST /consultations` - Create consultation
- `GET /consultations/{id}` - Get consultation
- `PUT /consultations/{id}` - Update consultation
- `POST /consultations/{id}/attachments` - Upload attachment

### Prescriptions
- `POST /prescriptions` - Create prescription
- `GET /prescriptions/{id}` - Get prescription
- `GET /prescriptions/drugs/search` - Search drugs

### Billing
- `POST /billing/invoices` - Create invoice
- `GET /billing/invoices/patient/{id}` - Get patient invoices
- `GET /billing/balance/{id}` - Get patient balance
- `POST /billing/payments` - Record payment

### Attendance
- `POST /attendance/check-in` - Check in
- `POST /attendance/check-out` - Check out
- `GET /attendance/report` - Get attendance report
- `GET /attendance/summary` - Get attendance summary

### Dashboard
- `GET /dashboard/summary` - Get dashboard summary
- `GET /dashboard/appointments` - Get appointments analytics
- `GET /dashboard/revenue` - Get revenue analytics
- `GET /dashboard/doctors/performance` - Get doctor performance
- `GET /dashboard/patients/statistics` - Get patient statistics

---

## Next Steps

1. ✅ **Backend Ready**: All API controllers created and tested
2. ✅ **Frontend Ready**: React app configured and connected
3. 🔄 **Pending**: Database migrations and seeding
4. 🔄 **Pending**: Component implementation for all pages
5. 🔄 **Pending**: Integration testing

---

## Support

For issues or questions:
1. Check the Troubleshooting section
2. Review API endpoint documentation
3. Check backend Swagger UI: `http://localhost:5025/swagger`
4. Review React console for client-side errors
